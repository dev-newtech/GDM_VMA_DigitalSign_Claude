using Ngdm.App.Batch.Common;
using Ngdm.App.Batch.XmlEntities;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Configuration;
using System.Net;
using System.IO.Compression;
using Ngdm.App.Tools;
using log4net;
using System.Text.RegularExpressions;
using Ngdm.App.ViewModels;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Talents;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using System.Xml;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.Services;

namespace Ngdm.App.Batch.DiffusionTv
{
    public class DiffusionTvMain : BatchBase, IBatchAsync
    {
        private ServiceOeuvre _serviceOeuvre = null;
        private ServiceAffaire _serviceAffaire = null;
        private ServiceTalent _serviceTalent = null;
        private ServiceCompteurs _serviceCompteurs = null;
        private ServiceComptages _serviceComptages = null;
        private ServiceOperateur _serviceOperateur = null;
        private ServiceCommun _serviceCommun = null;

        // Dates Plurimédia lues au format français, quelle que soit la culture du compte qui lance le batch
        private static readonly CultureInfo _cultureFr = new CultureInfo("fr-FR");

        // Erreurs rencontrées pendant le traitement : envoyées uniquement à l'adresse de la clé EmailErreursDiffusionTV
        private readonly List<string> _erreurs = new List<string>();

        // Lignes à écrire dans la table DIFFUSION_TV (diffusions qui concernent la société du batch + erreurs)
        private readonly List<LigneDiffusionTv> _lignesTable = new List<LigneDiffusionTv>();
        // Diffusion en cours de traitement (infos Plurimédia communes à toutes les lignes de cette diffusion)
        private LigneDiffusionTv _diffusionCourante = null;
        // Au moins un fichier XML lu : on peut remplacer les lignes déjà enregistrées pour cette date
        private bool _fichiersLus = false;
        // Relance depuis GDM Web (Compteurs > Diff. TV) : zip déjà traité, aucune écriture en base sauf DIFFUSION_TV_TEMP,
        // pas de compteur créé ni incrémenté, pas de mise à jour de l'œuvre, pas de mail
        private readonly bool _relance = false;
        // Relance limitée à une chaîne (code CHAINE.CHAI_CODE) ; null ou vide = toutes les chaînes
        private readonly string _chaineFiltre = null;
        // Intégration de l'historique (bouton « Relancer le batch » de la liste Diff. TV) : comme la relance
        // (zip du dossier Traités, aucun comptage / compteur / œuvre modifiés, pas de mail) mais résultat dans DIFFUSION_TV
        private readonly bool _integration = false;
        // Intégration depuis la page Relance diff. TV : résultat dans DIFFUSION_TV_TEMP (dossier IntegrationTemp)
        private readonly bool _integrationTemp = false;
        // Dossier des zips lus par « Intégrer tout » de la page Relance diff. TV (à côté de Traités)
        public const string DossierTraitesTemp = "Traités temp";


        public DiffusionTvMain(string sociCode, bool relance = false, string chaineFiltre = null, bool integration = false, bool integrationTemp = false)
            : base(sociCode, integration ? "IntegrationDiffusionTV" : relance ? "RelanceDiffusionTV" : "DiffusionCHaineTV")
        {
            _integration = integration;
            _integrationTemp = integration && integrationTemp;
            relance = relance || integration;
            _relance = relance;
            _chaineFiltre = relance && !string.IsNullOrWhiteSpace(chaineFiltre) ? chaineFiltre.Trim() : null;
            _serviceOeuvre = new ServiceOeuvre(BatchUser);
            _serviceAffaire = new ServiceAffaire(BatchUser);
            _serviceTalent = new ServiceTalent(BatchUser);
            _serviceCompteurs = new ServiceCompteurs(BatchUser);
            _serviceComptages = new ServiceComptages(BatchUser);
            _serviceOperateur = new ServiceOperateur(BatchUser);
            _serviceCommun = new ServiceCommun(BatchUser);
        }
        protected override string MailingList
        {
            get
            {
                return ConfigurationManager.AppSettings["GroupMail_DiffusionTV"];
            }
        }

        public async Task ProcessAsync(DateTime execDate)
        {


            /* SDA 17/07/2017   Création des répertoires Traité / EnCours /Diffusion s'ils n'existent pas */

            string rootCheminDifTV = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            string folderEnCours = Path.Combine(rootCheminDifTV, "EnCours");
            // Intégration dans la table temporaire (page Relance diff. TV) : zips du dossier « Traités temp »
            string folderTraite = Path.Combine(rootCheminDifTV, _integrationTemp ? DossierTraitesTemp : "Traités");
            string folderDiffusion = Path.Combine(rootCheminDifTV, @"Diffusions");
            // Relance : les fichiers générés (XML décompressés, liste HTML, rapport d'erreurs) vont dans Relances
            // Intégration de l'historique : dossier Integration
            string folderRelances = Path.Combine(rootCheminDifTV, _integration ? (_integrationTemp ? "IntegrationTemp" : "Integration") : "Relances");
            if (_relance)
            {
                folderDiffusion = folderRelances;
            }

            StringBuilder bodyMail = new StringBuilder($"<html> <head> </head> <body> <br> Diffusions TV du  {execDate.ToShortDateString()}  <br> ");

            LoggerTech.Info("************************************************************************");
            LoggerTech.InfoFormat("Starting Diffusion TV Process (execDate : {0}, sociCode : {1}){2}", execDate.ToShortDateString(), BatchUser.UserSocieteLoginCode,
                _integration ? $" : INTEGRATION (zip du dossier Traités, résultat dans {(_integrationTemp ? "DIFFUSION_TV_TEMP" : "DIFFUSION_TV")}, aucun comptage)"
                    + (_chaineFiltre != null ? $", chaîne {_chaineFiltre} seulement" : ", toutes les chaînes") :
                _relance ? " : RELANCE (zip du dossier Traités, résultat dans DIFFUSION_TV_TEMP uniquement)"
                    + (_chaineFiltre != null ? $", chaîne {_chaineFiltre} seulement" : ", toutes les chaînes") : "");

            if (!Directory.Exists(folderEnCours))
            {
                Directory.CreateDirectory(folderEnCours);
            }

            if (!Directory.Exists(folderTraite))
            {
                Directory.CreateDirectory(folderTraite);
            }

            if (!Directory.Exists(folderDiffusion))
            {
                Directory.CreateDirectory(folderDiffusion);
            }

            string ftpUserName = ConfigTools.GetSetting("FtpUser");
            string ftpPassword = ConfigTools.GetSetting("FtpPwd");
            string ftpServer = ConfigTools.GetSetting("FtpServer");


            string fileName = $"{execDate.ToString("yyyyMMdd")}.ZIP";

            string remoteFilePath = $"ftp://{ftpServer}/{fileName}";
            string localZipFilePath = "";
            try
            {
                if (_relance)
                {
                    // Pas de téléchargement : copie du zip déjà traité (Traités\GDMWeb_aaaammjj.ZIP) dans EnCours,
                    // décompression dans Relances
                    string zipTraite = Path.Combine(folderTraite, $"GDMWeb_{fileName}");
                    if (!File.Exists(zipTraite))
                    {
                        LoggerTech.ErrorFormat("Relance impossible : {0} introuvable", zipTraite);
                        AjouterErreur(Path.GetFileName(zipTraite), null, null, null, $"Relance impossible : fichier {zipTraite} introuvable dans le dossier {Path.GetFileName(folderTraite)}.");
                        return;
                    }
                    if (!Directory.Exists(folderRelances))
                    {
                        Directory.CreateDirectory(folderRelances);
                    }
                    localZipFilePath = Path.Combine(_integration ? folderRelances : folderEnCours, $"GDMWeb_{fileName}");
                    File.Copy(zipTraite, localZipFilePath, true);
                    LoggerTech.InfoFormat("Relance : {0} copié dans {1}", zipTraite, Path.GetDirectoryName(localZipFilePath));
                    Relance($"Zip repris : {zipTraite}");
                    folderEnCours = FileSytemTools.DecompressFolder(localZipFilePath, folderRelances);
                }
                else
                {
                    LoggerTech.InfoFormat("Start Downloading {0} File From FTP", fileName);
                    localZipFilePath = FtpTools.DownloadFileFromFtp(ftpServer, ftpUserName, ftpPassword,
                        "", fileName, folderEnCours);
                    LoggerTech.InfoFormat("Download {0} File successfull", fileName);

                    folderEnCours = FileSytemTools.DecompressFolder(localZipFilePath, folderEnCours);
                }


                List<string> lstFiles = FileSytemTools.GetDirectoryFiles(folderEnCours, "*.xml");
                if (lstFiles.Count() == 0)
                {
                    LoggerTech.InfoFormat("{0} doesn't contain any .XML File ", fileName);
                    AjouterErreur(fileName, null, null, null, "Le fichier ZIP ne contient aucun fichier XML.");
                    return;
                }
                LoggerTech.InfoFormat("{0} contains {1} .XML files to process ", fileName, lstFiles.Count());
                Relance($"{lstFiles.Count()} fichier(s) XML à traiter dans {folderEnCours}");
                _fichiersLus = true;
                XmlSerializer serializer = new XmlSerializer(typeof(GRILLETV));


                foreach (string file in lstFiles)
                {
                    string nomFichier = Path.GetFileName(file);
                    LoggerTech.InfoFormat("Traitement du fichier {0} en cours ", nomFichier);
                    //'Verifier si les fichiers nous concerne sinon les supprimer 
                    if (nomFichier == "BFM TV.XML" || nomFichier == "La Chaîne parlementaire.XML"
                        || nomFichier == "Europe 2 TV.XML" || nomFichier == "i Télé.XML")
                    {
                        File.Delete(file);
                        continue;
                    }
                    // A FileStream is needed to read the XML document.
                    using (FileStream fs = new FileStream(file, FileMode.Open))
                    {
                        try
                        {
                            using (XmlReader readerXmlFile = XmlReader.Create(fs))
                            {
                                GRILLETV rootItem = (GRILLETV)serializer.Deserialize(readerXmlFile);
                                string nomChaine = rootItem.CHAINE?.NOMCHAINE;
                                // Code de la chaîne lu une seule fois par fichier.
                                // Chaîne absente de la table CHAINE : on ne compte rien (sinon comptages sans code chaîne, en doublon à chaque relance)
                                string chaineCode = string.IsNullOrEmpty(nomChaine) ? null : _serviceCompteurs.GetCodeChaine(nomChaine);
                                if (_chaineFiltre != null && !string.Equals(chaineCode, _chaineFiltre, StringComparison.OrdinalIgnoreCase))
                                {
                                    // Relance limitée à une autre chaîne : fichier ignoré
                                    LoggerTech.InfoFormat("Relance limitée à la chaîne {0} : fichier {1} ({2}) ignoré", _chaineFiltre, nomFichier, nomChaine);
                                }
                                else if (string.IsNullOrEmpty(chaineCode))
                                {
                                    LoggerTech.ErrorFormat("Chaîne « {0} » introuvable dans la table CHAINE (fichier {1}) : fichier non traité", nomChaine, nomFichier);
                                    AjouterErreur(nomFichier, nomChaine, null, null,
                                        "Chaîne introuvable dans la table CHAINE : aucune diffusion de ce fichier n'a été comptée. Ajouter la chaîne puis relancer le batch pour cette date.");
                                }
                                else
                                {
                                    LoggerTech.InfoFormat("traitement de prorgamme de la chaine {0} est en cours... ", nomChaine);
                                    foreach (JOURNEE journee in rootItem.JOURNEE ?? new List<JOURNEE>())
                                    {
                                        foreach (DIFFUSION diffusion in journee.DIFFUSION ?? new List<DIFFUSION>())
                                        {
                                            // Une diffusion en erreur ne doit pas faire perdre les suivantes de la chaîne
                                            try
                                            {
                                                string htmlDiffusion = AddDiffusion(diffusion, nomChaine, chaineCode, journee.DATE);
                                                if (string.IsNullOrEmpty(htmlDiffusion) == false
                                                    && string.IsNullOrWhiteSpace(htmlDiffusion) == false)
                                                {
                                                    bodyMail.AppendLine(htmlDiffusion);
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                LoggerTech.ErrorFormat("Erreur sur la diffusion « {0} » du {1} ({2}) : {3}", diffusion?.TITRE, diffusion?.DATEHEURE, nomChaine, ex);
                                                AjouterErreur(nomFichier, nomChaine, diffusion?.TITRE, diffusion?.DATEHEURE, ex.Message);
                                            }
                                        }
                                    }
                                    LoggerTech.InfoFormat("traitement de prorgamme de la chaine {0} terminé.", nomChaine);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LoggerTech.ErrorFormat("Erreur dans le fichier {0} : {1}", file, ex);
                            AjouterErreur(nomFichier, null, null, null, "Fichier illisible : " + ex.Message);
                            continue;
                        }
                    }
                    //  supprimer le fichier XML apres traitement
                    File.Delete(file);
                }
                // deplacer le fichier zip une fois qu'il est traité (relance : il y est déjà, on supprime seulement la copie)
                if (!_relance)
                {
                    File.Copy(localZipFilePath, Path.Combine(folderTraite, $"GDMWeb_{fileName}"), true);
                }
                File.Delete(localZipFilePath);

                StringBuilder mailContent = new StringBuilder("Bonjour,<br><br>Voici la liste des diffusions TV annoncées : <br> ");

                if (String.IsNullOrEmpty(bodyMail.ToString()))
                {
                    LoggerTech.Info("Aucune diffusion n'est traitée ou tous ces fichiers ont été déjà traités");
                }
                else
                {
                    bodyMail.AppendLine($"</body></html>");
                    mailContent.AppendLine($"{bodyMail}<P>Cordialement,<br><br> Infos Artmedia");

                    string htmlFile = Path.Combine(folderDiffusion, $"GDMWeb_ListDiffusions_{execDate.ToString("dd_MM_yyyy")}.html");
                    using (FileStream fs = new FileStream(htmlFile, FileMode.Create))
                    {
                        using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                        {
                            w.WriteLine(bodyMail);
                        }
                    }
                }

                string subject = $"Diffusions TV du {execDate.ToShortDateString()}";
                string mailingList = _relance ? null : ConfigTools.GetSetting("SmtpDebugEmailto");
                if (!_relance && string.IsNullOrEmpty(mailingList))
                {
                    mailingList = _serviceOperateur.GetMailingOperateurGroup(MailingList);
                }
                if (_relance)
                {
                    LoggerTech.Info("Relance : pas d'envoi de mail");
                }
                else if (string.IsNullOrEmpty(mailingList))
                {
                    LoggerTech.Info($"Aucune adresse email n'est configurée dans le groupe {MailingList}. Le notification par messagerie est donc impossible.");
                }
                else
                {

                    try
                    {
                        string copieEmail = ConfigurationManager.AppSettings["SmtpBccEmails"];
                        LoggerTech.InfoFormat("Begin SendEmailAsync To: \"{0}\", Cc :\"{1}\"", mailingList, copieEmail.GetStringValue());
                        await MailKitTools.SendEmailAsync(mailingList, mailContent.ToString(), subject, copieEmail);
                        LoggerTech.Info("SendEmailAsync Successfull");
                    }
                    catch (Exception ex)
                    {
                        LoggerTech.Error("SendEmailAsync failed");
                        LoggerTech.Error(ex);
                    }
                }

                LoggerTech.Info("Traitement terminé");
            }
            catch (Exception ex)
            {
                LoggerTech.Error(ex);
                AjouterErreur(fileName, null, null, null, "Traitement interrompu : " + ex.Message);
            }
            finally
            {
                EnregistrerDiffusionsEnBase(execDate);
                string rapportErreurs = PreparerRapportErreurs(execDate, folderDiffusion);
                if (rapportErreurs != null && !_relance)
                {
                    string emailErreurs = ConfigTools.GetSetting("EmailErreursDiffusionTV");
                    if (string.IsNullOrWhiteSpace(emailErreurs))
                    {
                        LoggerTech.Info("Clé EmailErreursDiffusionTV vide : rapport d'erreurs non envoyé");
                    }
                    else
                    {
                        try
                        {
                            await MailKitTools.SendEmailAsync(emailErreurs.Trim().Trim(';'), rapportErreurs, $"Diffusions TV du {execDate.ToShortDateString()} : {_erreurs.Count} erreur(s)");
                            LoggerTech.Info("Rapport d'erreurs envoyé");
                        }
                        catch (Exception ex)
                        {
                            LoggerTech.Error("Envoi du rapport d'erreurs impossible");
                            LoggerTech.Error(ex);
                        }
                    }
                }
            }
        }

        private void AjouterErreur(string fichier, string chaine, string titre, string dateDiffusion, string message)
        {
            Relance("ERREUR " + (string.IsNullOrEmpty(fichier) ? "" : $"[{fichier}] ") + message);
            DateTime dateDiff;
            _lignesTable.Add(new LigneDiffusionTv
            {
                Chaine = chaine,
                DateDiffusion = DateTime.TryParse(dateDiffusion, _cultureFr, DateTimeStyles.None, out dateDiff) ? dateDiff : (DateTime?)null,
                Titre = titre,
                Statut = "ERREUR",
                Message = string.IsNullOrEmpty(fichier) ? message : $"[{fichier}] {message}"
            });
            _erreurs.Add("<tr>"
                + $"<td>{WebUtility.HtmlEncode(fichier ?? "")}</td>"
                + $"<td>{WebUtility.HtmlEncode(chaine ?? "")}</td>"
                + $"<td>{WebUtility.HtmlEncode(titre ?? "")}</td>"
                + $"<td>{WebUtility.HtmlEncode(dateDiffusion ?? "")}</td>"
                + $"<td>{WebUtility.HtmlEncode(message ?? "")}</td>"
                + "</tr>");
        }

        /// <summary>
        /// Rapport des erreurs : fichier HTML dans le dossier Diffusions + mail à la seule adresse de la clé EmailErreursDiffusionTV (App.config du batch).
        /// </summary>
        private string PreparerRapportErreurs(DateTime execDate, string folderDiffusion)
        {
            if (_erreurs.Count == 0)
            {
                return null;
            }
            StringBuilder html = new StringBuilder();
            html.AppendLine("<html><head><meta charset=\"utf-8\"></head><body>");
            html.AppendLine($"Bonjour,<br><br>Le batch Diffusions TV du {execDate.ToString("dd/MM/yyyy")} ({BatchUser.UserSocieteLoginCode}) a rencontré {_erreurs.Count} erreur(s) :<br><br>");
            html.AppendLine("<table border='1' cellspacing='0' cellpadding='4'>");
            html.AppendLine("<tr><th>Fichier</th><th>Chaîne</th><th>Titre</th><th>Date diffusion</th><th>Erreur</th></tr>");
            foreach (string ligne in _erreurs)
            {
                html.AppendLine(ligne);
            }
            html.AppendLine("</table><br>Le détail technique est dans le log du batch.</body></html>");

            try
            {
                if (!string.IsNullOrEmpty(folderDiffusion) && Directory.Exists(folderDiffusion))
                {
                    string fichierErreurs = Path.Combine(folderDiffusion, $"GDMWeb_ErreursDiffusions_{execDate.ToString("dd_MM_yyyy")}.html");
                    File.WriteAllText(fichierErreurs, html.ToString(), Encoding.UTF8);
                    LoggerTech.InfoFormat("Rapport d'erreurs écrit : {0}", fichierErreurs);
                }
            }
            catch (Exception ex)
            {
                LoggerTech.Error("Écriture du rapport d'erreurs impossible");
                LoggerTech.Error(ex);
            }
            return html.ToString();
        }

        /// <summary>
        /// Ligne de la table DIFFUSION_TV : seulement si l'œuvre a au moins une affaire de la société du batch.
        /// </summary>
        private void TracerDiffusion(string mode, string statut, decimal? oeuvId, string oeuvTitre, decimal? cptrId, List<VMAffaire> affaires, string commentaire = null)
        {
            if (_diffusionCourante == null)
            {
                return;
            }
            string sociCode = BatchUser.UserSocieteLoginCode;
            List<VMAffaire> affairesSociete = (affaires ?? new List<VMAffaire>()).Where(a => a.SOCI_CODE == sociCode).ToList();
            if (affairesSociete.Count == 0)
            {
                return;
            }
            LigneDiffusionTv ligne = _diffusionCourante.Copier();
            ligne.Mode = mode;
            ligne.Statut = statut;
            ligne.OeuvId = oeuvId;
            ligne.OeuvTitre = oeuvTitre;
            ligne.CptrId = cptrId == 0 ? null : cptrId;
            // Colonne Commentaire des listes Diff. TV (DITV_MESSAGE)
            List<string> messages = new List<string>();
            if (_relance && cptrId == 0)
            {
                messages.Add("Relance : compteur inexistant, il serait créé par le batch");
            }
            if (!string.IsNullOrWhiteSpace(commentaire))
            {
                messages.Add(commentaire);
            }
            ligne.Message = messages.Count > 0 ? string.Join(" ; ", messages) : null;
            ligne.Affaires = string.Join(" ; ", affairesSociete.Select(a => $"{a.AFFA_ID} {a.AFFA_TALE_NOM}"));
            _lignesTable.Add(ligne);
        }

        /// <summary>
        /// Écrit les lignes dans DIFFUSION_TV. Si des fichiers ont été lus, les lignes déjà enregistrées pour cette date
        /// et cette société sont remplacées (relance sans doublon). Une erreur ici ne bloque jamais le reste du batch.
        /// </summary>
        private void EnregistrerDiffusionsEnBase(DateTime execDate)
        {
            if (_lignesTable.Count == 0 && !_fichiersLus)
            {
                return;
            }
            string sociCode = BatchUser.UserSocieteLoginCode;
            List<LigneDiffusionTv> lignes = _lignesTable.ToList();
            // Relance : table temporaire, même structure que DIFFUSION_TV
            string table = _relance && (!_integration || _integrationTemp) ? "DIFFUSION_TV_TEMP" : "DIFFUSION_TV";
            try
            {
                using (Ngdm.App.Entities.EFDbContext context = new Ngdm.App.Entities.EFDbContext())
                using (var transaction = context.Database.BeginTransaction())
                {
                    if (_fichiersLus)
                    {
                        // Relance limitée à une chaîne : seules les lignes de cette chaîne sont remplacées
                        context.Database.ExecuteSqlCommand(
                            "DELETE FROM " + table + " WHERE SOCI_CODE = @soci AND DITV_DATE_TRAIT = @date"
                                + (_chaineFiltre != null ? " AND CHAI_CODE = @chai" : ""),
                            _chaineFiltre != null
                                ? new object[] { new SqlParameter("@soci", sociCode), new SqlParameter("@date", execDate.Date), new SqlParameter("@chai", _chaineFiltre) }
                                : new object[] { new SqlParameter("@soci", sociCode), new SqlParameter("@date", execDate.Date) });
                    }
                    foreach (LigneDiffusionTv l in lignes)
                    {
                        context.Database.ExecuteSqlCommand(
                            "INSERT INTO " + table + " (DITV_DATE_TRAIT, SOCI_CODE, CHAI_CODE, DITV_CHAINE, DITV_DATE_DIFF, DITV_TITRE, DITV_TYPE_PROG, "
                            + "DITV_SAISON, DITV_EPISODE, DITV_CLEEMI, OEUV_ID, DITV_OEUV_TITRE, CPTR_ID, DITV_MODE, DITV_STATUT, DITV_MESSAGE, DITV_AFFAIRES, DITV_DATE_CREA) "
                            + "VALUES (@date, @soci, @chaiCode, @chaine, @dateDiff, @titre, @typeProg, @saison, @episode, @cleemi, @oeuvId, @oeuvTitre, @cptrId, "
                            + "@mode, @statut, @message, @affaires, GETDATE())",
                            new SqlParameter("@date", execDate.Date),
                            new SqlParameter("@soci", sociCode),
                            ParamTexte("@chaiCode", l.ChaineCode, 5),
                            ParamTexte("@chaine", l.Chaine, 100),
                            new SqlParameter("@dateDiff", (object)l.DateDiffusion ?? DBNull.Value),
                            ParamTexte("@titre", l.Titre, 255),
                            ParamTexte("@typeProg", l.TypeProg, 100),
                            ParamTexte("@saison", l.Saison, 20),
                            ParamTexte("@episode", l.Episode, 20),
                            ParamTexte("@cleemi", l.CleEmi, 50),
                            new SqlParameter("@oeuvId", (object)l.OeuvId ?? DBNull.Value),
                            ParamTexte("@oeuvTitre", l.OeuvTitre, 100),
                            new SqlParameter("@cptrId", (object)l.CptrId ?? DBNull.Value),
                            ParamTexte("@mode", l.Mode, 10),
                            ParamTexte("@statut", l.Statut, 15),
                            ParamTexte("@message", l.Message, 1000),
                            ParamTexte("@affaires", l.Affaires, 2000));
                    }
                    transaction.Commit();
                }
                LoggerTech.InfoFormat("{0} ligne(s) enregistrée(s) dans {1}", lignes.Count, table);
                Relance($"{lignes.Count} ligne(s) enregistrée(s) dans {table} ({lignes.Count(l => l.Statut == "ERREUR")} en erreur).");
            }
            catch (Exception ex)
            {
                LoggerTech.Error($"Écriture dans la table {table} impossible");
                LoggerTech.Error(ex);
                AjouterErreur(null, null, null, null, $"Écriture dans la table {table} impossible : " + ex.Message);
            }
        }

        private static SqlParameter ParamTexte(string nom, string valeur, int longueurMax)
        {
            if (string.IsNullOrEmpty(valeur))
            {
                return new SqlParameter(nom, DBNull.Value);
            }
            return new SqlParameter(nom, valeur.Length > longueurMax ? valeur.Substring(0, longueurMax) : valeur);
        }

        private class LigneDiffusionTv
        {
            public string ChaineCode { get; set; }
            public string Chaine { get; set; }
            public DateTime? DateDiffusion { get; set; }
            public string Titre { get; set; }
            public string TypeProg { get; set; }
            public string Saison { get; set; }
            public string Episode { get; set; }
            public string CleEmi { get; set; }
            public decimal? OeuvId { get; set; }
            public string OeuvTitre { get; set; }
            public decimal? CptrId { get; set; }
            public string Mode { get; set; }
            public string Statut { get; set; }
            public string Message { get; set; }
            public string Affaires { get; set; }

            public LigneDiffusionTv Copier()
            {
                return (LigneDiffusionTv)MemberwiseClone();
            }
        }

        /// <summary>Relance : écrit aussi le message à l'écran (sortie affichée par GDM Web si le batch s'arrête tout de suite).</summary>
        private void Relance(string message)
        {
            if (_relance)
            {
                Console.WriteLine(message);
            }
        }

        /// <summary>
        /// Crée le compteur de l'œuvre puis relit les compteurs. Relance : rien n'est créé, compteur fictif (CPTR_ID = 0).
        /// </summary>
        private List<VMCompteur> AjouterCompteur(decimal oeuvId, string oeuvTitre, string cateOeuvCode, DateTime dateValue, string stSaison, string stTypeProg)
        {
            if (_relance)
            {
                return new List<VMCompteur> { new VMCompteur { CPTR_ID = 0 } };
            }
            _serviceCompteurs.AjoutCompteur(oeuvId, oeuvTitre, cateOeuvCode, dateValue);
            return _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(oeuvId, stSaison, stTypeProg);
        }

        /// <summary>Passage déjà compté ? (compteur fictif de la relance : jamais)</summary>
        private bool EstDejaCompte(decimal idCompteur, string stDateheureDifFr, string chaineCode)
        {
            if (_relance && idCompteur == 0)
            {
                return false;
            }
            return _serviceComptages.IsCompteurTraiter(idCompteur, stDateheureDifFr, chaineCode);
        }

        /// <summary>Ajoute le comptage (incrémente le compteur). Relance : rien n'est écrit.</summary>
        private void AjouterComptage(decimal idCompteur, DateTime dateValue, string chaineCode, string commentaire)
        {
            if (_relance)
            {
                return;
            }
            _serviceComptages.AjoutCmp(idCompteur, dateValue, chaineCode, commentaire);
        }

        /// <summary>Met l'id Plurimédia dans l'œuvre. Relance : rien n'est écrit.</summary>
        private void MajIdPlurimedia(decimal oeuvId, string idPlurimedia)
        {
            if (_relance)
            {
                return;
            }
            _serviceOeuvre.UpdateIdPlurimedia(oeuvId, idPlurimedia);
        }

        private string AddDiffusion(DIFFUSION diffusion, string stChaine, string chaineCode, string stjournee)
        {
            //string stChaine = "";
            //string stjournee = "";
            string stTypeProg = "";
            string stDateheureDif = "";
            string stTitre = "";
            StringBuilder content = new StringBuilder();
            string stTypeActeur = ""; //acteur ou realisateur
            string stNomTalent = "";
            string stPrenomTalent = "";
            string stRealisateur = "";
            string realisateur = "";
            StringBuilder stActeur = new StringBuilder();
            string stEpisode = "";
            string stSaison = "";
            string stCommentaire = "";
            StringBuilder bodyMail = new StringBuilder();

            string NomSociete = "";
            bool episodeExist = false;
            bool saisonExist = false;

            int nbrTitreExist = 0;
            bool isTalentOeuvre = false;
            StringBuilder stAllActeurs = new StringBuilder(); ;
            string sTypeOeuvre = "";
            string idPlurimedia = "";
            string stDateheureDifFr = "";
            //stChaine
            //stChaine = diffusion.gri
            //    CHAINE.NOMCHAINE;


            //stjournee = grilleTv.JOURNEE.DATE;
            DateTime dateValue;
            DateTime.TryParse(stjournee, _cultureFr, DateTimeStyles.None, out dateValue);
            stjournee = dateValue.ToString(CST_Core.NEO_SHORT_DATE_BATCH_FORMAT);

            //foreach (DIFFUSION diffusion in grilleTv.JOURNEE.DIFFUSION)
            //{
            stActeur = new StringBuilder();
            stSaison = "";
            stEpisode = "";
            stCommentaire = "";
            stDateheureDif = diffusion.DATEHEURE;

            DateTime.TryParse(stDateheureDif, _cultureFr, DateTimeStyles.None, out dateValue);
            stDateheureDifFr = dateValue.ToString("dd/MM/yyyy HH:mm:ss");

            // Apostrophe typographique du fichier (L’Infiltrée) remplacée par l'apostrophe droite utilisée dans GDM
            stTitre = (diffusion.TITRE ?? "").ApostropheDroite();
            LoggerTech.InfoFormat("traitement de la diffusion {0} est en cours... ", stTitre);
            if (diffusion.EMISSION == null)
            {
                // Sans balise EMISSION : ni code Plurimédia ni format, rien à rechercher
                LoggerTech.InfoFormat("diffusion {0} sans balise EMISSION : ignorée", stTitre);
                return "";
            }
            stTypeProg = diffusion.EMISSION.FORMAT?.LIBELLE ?? "";
            if (stTypeProg == "Série" || stTypeProg == "Feuilleton")
            {
                if (diffusion.EMISSION.SERIE?.SAISON != null)
                {
                    stSaison = diffusion.EMISSION.SERIE.SAISON.NUMERO;
                }
                if (diffusion.EMISSION.SERIE?.EPISODE != null)
                {
                    stEpisode = diffusion.EMISSION.SERIE.EPISODE.NUMERO;
                }


                if (!String.IsNullOrEmpty(stSaison))
                {
                    stCommentaire += "S" + stSaison;
                }
                if (!String.IsNullOrEmpty(stEpisode))
                {
                    stCommentaire += " Ep" + stEpisode;
                }

            }


            //Chercher par code plurimédia si ca existe incrementer puis passer au suivant
            idPlurimedia = diffusion.EMISSION.CLEEMI;
            _diffusionCourante = new LigneDiffusionTv
            {
                ChaineCode = chaineCode,
                Chaine = stChaine,
                DateDiffusion = dateValue == DateTime.MinValue ? (DateTime?)null : dateValue,
                Titre = stTitre,
                TypeProg = stTypeProg,
                Saison = stSaison,
                Episode = stEpisode,
                CleEmi = idPlurimedia
            };
            List<VMOeuvre> oeuvreList = _serviceOeuvre.GetOuvreByIdPlurimedia(idPlurimedia);
            if (oeuvreList != null && oeuvreList.Any() == true)
            {
                string htmlIncComp = IncrementeCompteurOeuvreSur(oeuvreList, stDateheureDifFr, stChaine, chaineCode, stTypeProg, stSaison, stEpisode);
                // SST  : 03/08/2018
                // Eviter d'avoi rdes lignes vides dans le HTML
                if (string.IsNullOrEmpty(htmlIncComp) == false
                    && string.IsNullOrWhiteSpace(htmlIncComp) == false)
                {
                    bodyMail.AppendLine(htmlIncComp);
                }
                LoggerTech.InfoFormat("traitement de la diffusion {0} terminé..", stTitre);
                return bodyMail.ToString();
            }


            //Pas d'Id plurimédia
            if ((stTypeProg.ToLower().StartsWith("film")) || (stTypeProg.ToLower().StartsWith("document"))
             || (stTypeProg.ToLower().StartsWith("série")) || (stTypeProg.ToLower().StartsWith("feuilleton"))
             || (stTypeProg.ToLower().StartsWith("animé")) || (stTypeProg.ToLower().StartsWith("métrage"))
             || (stTypeProg.ToLower().StartsWith("théatre")))
            {

                stActeur = new StringBuilder();
                string acteurs = "";
                // Pour expliquer une diffusion à valider ou non retenue (colonne Commentaire)
                List<string[]> personnesXml = new List<string[]>();
                int lignesAvant = _lignesTable.Count;
                bool dejaTraitee = false;
                string causeNonRetenue = null;
                List<VMOeuvre> oeuvresCandidates = null;
                stTypeActeur = "";
                stNomTalent = "";
                stPrenomTalent = "";
                stAllActeurs = new StringBuilder();
                isTalentOeuvre = false;
                nbrTitreExist = 0;

                sTypeOeuvre = stTypeProg;
                nbrTitreExist = _serviceOeuvre.TitreIsExist(stTitre, stTypeProg);
                stRealisateur = "";
                foreach (LESPERSONNES personne in diffusion.EMISSION.LESPERSONNES ?? new List<LESPERSONNES>())
                {
                    if (personne?.PERSONNE == null || string.IsNullOrEmpty(personne.PERSONNE.NOM))
                    {
                        continue;
                    }
                    personnesXml.Add(new[] { personne.PERSONNE.NOM, personne.PERSONNE.PRENOM ?? "" });
                    stTypeActeur = personne.FONCTION?.LIBELLE ?? "";
                    if (stTypeActeur.ToLower() == "Réalisateur".ToLower())
                    {
                        stRealisateur += personne.PERSONNE.NOM;

                        if (!String.IsNullOrEmpty(personne.PERSONNE.PRENOM))
                        {
                            stRealisateur += " " + personne.PERSONNE.PRENOM;
                            stRealisateur += ", " + personne.PERSONNE.PRENOM + " " + personne.PERSONNE.NOM;
                        }

                        stRealisateur += ", ";
                    }

                    //comparer les talents s'il sont déjà attachés a l'oeuvre
                    if (nbrTitreExist > 0)
                    {
                        if (!isTalentOeuvre)
                        {
                            stNomTalent = personne.PERSONNE.NOM;
                            if (!String.IsNullOrEmpty(personne.PERSONNE.PRENOM))
                            {
                                stPrenomTalent = personne.PERSONNE.PRENOM;
                            }
                            isTalentOeuvre = _serviceOeuvre.IsOeuvreByTitreAndTalentExist(stTitre, stNomTalent, stPrenomTalent);
                            if (!isTalentOeuvre && !String.IsNullOrEmpty(personne.PERSONNE.PRENOM))
                            {
                                stNomTalent = personne.PERSONNE.PRENOM;
                                stPrenomTalent = personne.PERSONNE.NOM;
                                isTalentOeuvre = _serviceOeuvre.IsOeuvreByTitreAndTalentExist(stTitre, stNomTalent, stPrenomTalent);
                            }
                        }

                    }

                    stAllActeurs.Append($"'{(personne.PERSONNE.NOM).FormatSql()}");

                    if (!String.IsNullOrEmpty(personne.PERSONNE.PRENOM))
                    {
                        stAllActeurs.Append($" {personne.PERSONNE.PRENOM.FormatSql()}");

                        stAllActeurs.Append($"', '{personne.PERSONNE.PRENOM.FormatSql()} {(personne.PERSONNE.NOM).FormatSql()}");

                    }
                    stAllActeurs.Append($"', ");
                }


                if ((stAllActeurs.Length) > 2 && nbrTitreExist > 0)
                {
                    string allActeur = stAllActeurs.ToString().Substring(0, stAllActeurs.Length - 2);

                    allActeur = allActeur.ElimineAccents();
                    if (stRealisateur.Length > 2)
                    {
                        realisateur = stRealisateur.ToString().Substring(0, stRealisateur.Length - 2);
                        realisateur = realisateur.ElimineAccents();
                    }
                    // Verifier si cette oauvre existe dans la base Artmedia


                    string titrePossible = "";

                    if (stTitre.ToIntValue() == 0)
                    {
                        titrePossible = stTitre.VerifTitreContentChiffre();
                    }
                    if (stTitre.IndexOf("-") > 0)
                    {
                        titrePossible = stTitre.Replace("-", " ");
                    }
                    if (stTitre.IndexOf(" et ") > 0)
                    {
                        titrePossible = stTitre.Replace(" et ", " & ");
                    }
                    if (stTitre.IndexOf(",") > 0)
                    {
                        titrePossible = stTitre.Replace(",", " ");
                    }

                    string catOeuvre = _serviceOeuvre.GetCategorieOeuvre(stTypeProg);

                    List<VMOeuvre> recListeOeuv = _serviceOeuvre.GetOeuvreByTitreAndRealSur(stTitre, titrePossible, catOeuvre, realisateur, stTypeProg, stSaison);
                    if (recListeOeuv.Any() == false || recListeOeuv == null)
                    {
                        recListeOeuv = _serviceOeuvre.GetOeuvreByTitreAndReal(stTitre, titrePossible, catOeuvre, realisateur, stTypeProg, stSaison);
                    }

                    //vérifier si l'oeuvre est bien a Artmédia ou VMA
                    if (recListeOeuv.Any() && recListeOeuv != null)
                    {

                        //Verifier si on a un contrat avec les acteurs et la réalisateur sur cette oeuvre
                        List<VMAffaire> recListeAff = _serviceAffaire.GetListeAffairesByOeuvre(recListeOeuv.First().OEUV_ID);
                        if (recListeAff.Any() == true || recListeAff != null)
                        {
                            foreach (VMAffaire affa in recListeAff)
                            {
                                if (affa.OEUV_TITR.VerifTitre(stTitre, stTypeProg))
                                {
                                    if (!stActeur.ToString().Contains(affa.AFFA_TALE_NOM))
                                    {
                                        stActeur.Append($"'{affa.AFFA_TALE_NOM.FormatSql()}', ");
                                    }
                                    acteurs = stActeur.ToString().Substring(0, stActeur.Length - 2);
                                }

                            }

                        }

                        List<VMOeuvre> recListeOeuvSur = _serviceOeuvre.GetOeuvreByTitreAndRealAndAuteur(stTitre, titrePossible, acteurs, catOeuvre, isTalentOeuvre, realisateur, allActeur.ToString(), stTypeProg, stSaison);
                        if (recListeOeuvSur.Any() == true && recListeOeuvSur != null)
                        {
                            // Si aucune ligne n'est tracée ci-dessous, c'est que la saison ou l'épisode ne correspond pas
                            oeuvresCandidates = recListeOeuvSur;
                            causeNonRetenue = $"la saison ou l'épisode du fichier ({stCommentaire.Trim()}) ne correspond pas au titre de l'œuvre GDM « {recListeOeuvSur.First().OEUV_TITR} »";
                            foreach (VMOeuvre oeuv in recListeOeuvSur)
                            {
                                string[] monTab;
                                string myTitre;

                                myTitre = oeuv.OEUV_TITR;
                                myTitre = myTitre.Replace("épisodes", "EP");
                                //si série
                                if (stTypeProg == "Série" || stTypeProg == "Feuilleton")
                                {
                                    string[] seprators = new String[] { "Ep" };

                                    monTab = myTitre.Split(seprators, StringSplitOptions.RemoveEmptyEntries);

                                    if (String.IsNullOrEmpty(stEpisode))
                                    {
                                        episodeExist = false;
                                    }
                                    else if (monTab.Length > 0)
                                    {
                                        episodeExist = VerifEpisodeIsExiste(monTab[0], stEpisode);
                                        // Titres regroupant plusieurs épisodes (« César Wagner - Ep. 1, 2 & 3 », « Ep 1 à 3 », « Ep 1-3 »)
                                        if (!episodeExist)
                                        {
                                            episodeExist = EpisodeDansTitre(oeuv.OEUV_TITR, stEpisode);
                                        }
                                    }

                                    if ((String.IsNullOrEmpty(stSaison) || stSaison == "1") && monTab[0].ToLower() != "saison" && monTab[0].ToLower() != "série")
                                    {
                                        saisonExist = true;
                                    }
                                    else
                                    {
                                        saisonExist = VerifSaisonIsExiste(monTab[0], stSaison);
                                    }

                                    //if (monTab.GetUpperBound(1) > 0)
                                    if (monTab.Length > 0)
                                    {
                                        if (monTab[0].Length < 3 && monTab[0] != stSaison)
                                        {
                                            saisonExist = false;
                                        }
                                    }

                                    if (saisonExist && episodeExist)
                                    {
                                        List<VMAffaire> recListeAffaire = _serviceAffaire.GetListeAffairesByOeuvre(recListeOeuvSur.First().OEUV_ID);
                                        if (recListeAffaire != null)
                                        {
                                            List<VMCompteur> recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(oeuv.OEUV_ID, stSaison, stTypeProg);

                                            if (recListe == null || recListe.Any() == false)
                                            {
                                                //pour le 1er passage on rajoute un nouveau compteur
                                                recListe = AjouterCompteur(oeuv.OEUV_ID, oeuv.OEUV_TITR, oeuv.CATE_OEUV_CODE, dateValue, stSaison, stTypeProg);
                                            }
                                            decimal idCompteur = recListe.First().CPTR_ID;

                                            //verifier si le fichier est déja traiter ou pas
                                            bool dejaCompte = EstDejaCompte(idCompteur, stDateheureDifFr, chaineCode);
                                            if (!dejaCompte)
                                            {
                                                AjouterComptage(idCompteur, dateValue, chaineCode, stCommentaire);
                                            }

                                            if (recListe.Any() == true && recListe != null)
                                            {
                                                bodyMail.AppendLine("<font color='blue'>");
                                                bodyMail.Append($"{stTitre} {oeuv.OEUV_ID}");
                                                bodyMail.Append($" {oeuv.CATE_OEUV_CODE} ");
                                                bodyMail.Append($" {stCommentaire} {stDateheureDifFr}");
                                                bodyMail.Append($" sur {stChaine}.</font><br>");

                                                // mettre a jour la table Oeuvre (introduire l'id plurimedia dans un nouveau champ)
                                                MajIdPlurimedia(oeuv.OEUV_ID, idPlurimedia);
                                                //Ajout des liste des affaires attachés a cette Oeuvres

                                                recListeAff = _serviceAffaire.GetListeAffairesByOeuvre(oeuv.OEUV_ID);
                                                TracerDiffusion("TITRE", dejaCompte ? "DEJA_COMPTE" : "COMPTE", oeuv.OEUV_ID, oeuv.OEUV_TITR, idCompteur, recListeAff);
                                                foreach (VMAffaire affa in recListeAff)
                                                {
                                                    if (affa.SOCI_CODE == "001")
                                                    {
                                                        NomSociete = "ARTMEDIA";
                                                    }
                                                    else
                                                    {
                                                        NomSociete = "VMA";
                                                    }

                                                    bodyMail.AppendLine($"<font color='green'>{affa.AFFA_ID} {affa.AFFA_TALE_NOM} {NomSociete}.</font><br>");
                                                }

                                            }
                                        }
                                        else
                                        {
                                            //on récupère les données de tous les comptes du compteur choisi par l'utilisateur
                                            List<VMCompteur> recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(oeuv.OEUV_ID, stSaison, stTypeProg);
                                            if (recListe.Count() == 0)
                                            {
                                                //res = AjoutCompteur(recListeOeuvSur("OEUV_ID"), recListeOeuvSur("OEUV_TITR"), recListeOeuvSur("CATE_OEUV_CODE"), Mid(stDateheureDifFr, 1, 10));
                                                recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(oeuv.OEUV_ID, stSaison, stTypeProg);


                                            }
                                            decimal IdCompteur = recListe.First().CPTR_ID;
                                            //!_serviceCompteurs.isTraiter(IdCompteur, stDateheureDifFr, cCompte.getCodeChaine(stChaine)
                                            bool dejaCompte = EstDejaCompte(IdCompteur, stDateheureDifFr, chaineCode);
                                            if (!dejaCompte)
                                            {
                                                AjouterComptage(IdCompteur, dateValue, chaineCode, commentaire: "");
                                            }
                                            if (recListe.Count() > 0 && recListe != null)
                                            {
                                                bodyMail.AppendLine($"&nbsp;&nbsp;<font color='blue'>{stTitre} {oeuv.OEUV_ID} {oeuv.CATE_OEUV_CODE} {stCommentaire} {stDateheureDifFr} sur {stChaine}.</font><br>");
                                            }
                                            //NBA fiche 1820 le 14/05/2014 mettre a jour la table Oeuvre (introduire l'id plurimedia dans un nouveau champ)
                                            MajIdPlurimedia(oeuv.OEUV_ID, idPlurimedia);
                                            recListeAff = _serviceAffaire.GetListeAffairesByOeuvre(oeuv.OEUV_ID);
                                            TracerDiffusion("TITRE", dejaCompte ? "DEJA_COMPTE" : "COMPTE", oeuv.OEUV_ID, oeuv.OEUV_TITR, IdCompteur, recListeAff);
                                            if (recListeAff.Any() == true && recListeAff != null)
                                            {
                                                foreach (VMAffaire affa in recListeAff)
                                                {
                                                    if (affa.SOCI_CODE == "001")
                                                    {
                                                        NomSociete = "ARTMEDIA";
                                                    }
                                                    else
                                                    {
                                                        NomSociete = "VMA";
                                                    }

                                                    bodyMail.AppendLine($"&nbsp;&nbsp;<font color='green'>{affa.AFFA_ID} {affa.AFFA_TALE_NOM} {NomSociete}.</font><br>");
                                                }

                                            }

                                        }
                                    }

                                }

                                else
                                {
                                    //YTR : 05/09/2018
                                    //si stTypeProg != "Série" && stTypeProg != "Feuilleton"
                                    List<VMCompteur> recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(oeuv.OEUV_ID, stSaison, stTypeProg);

                                    if (recListe == null || recListe.Any() == false)
                                    {
                                        //pour le 1er passage on rajoute un nouveau compteur
                                        recListe = AjouterCompteur(oeuv.OEUV_ID, oeuv.OEUV_TITR, oeuv.CATE_OEUV_CODE, dateValue, stSaison, stTypeProg);
                                    }
                                    decimal idCompteur = recListe.First().CPTR_ID;

                                    //verifier si le fichier est déja traiter ou pas
                                    bool dejaCompte = EstDejaCompte(idCompteur, stDateheureDifFr, chaineCode);
                                    if (!dejaCompte)
                                    {
                                        AjouterComptage(idCompteur, dateValue, chaineCode, stCommentaire);
                                    }

                                    if (recListe.Any() == true && recListe != null)
                                    {
                                        bodyMail.AppendLine("<font color='blue'>");
                                        bodyMail.Append($"{stTitre} {oeuv.OEUV_ID}");
                                        bodyMail.Append($" {oeuv.CATE_OEUV_CODE} ");
                                        bodyMail.Append($" {stCommentaire} {stDateheureDifFr}");
                                        bodyMail.Append($" sur {stChaine}.</font><br>");

                                        // mettre a jour la table Oeuvre (introduire l'id plurimedia dans un nouveau champ)
                                        MajIdPlurimedia(oeuv.OEUV_ID, idPlurimedia);
                                        //Ajout des liste des affaires attachés a cette Oeuvres

                                        recListeAff = _serviceAffaire.GetListeAffairesByOeuvre(oeuv.OEUV_ID);
                                        TracerDiffusion("TITRE", dejaCompte ? "DEJA_COMPTE" : "COMPTE", oeuv.OEUV_ID, oeuv.OEUV_TITR, idCompteur, recListeAff);
                                        foreach (VMAffaire affa in recListeAff)
                                        {
                                            if (affa.SOCI_CODE == "001")
                                            {
                                                NomSociete = "ARTMEDIA";
                                            }
                                            else
                                            {
                                                NomSociete = "VMA";
                                            }
                                            bodyMail.AppendLine($"<font color='green'>{affa.AFFA_ID} {affa.AFFA_TALE_NOM} {NomSociete}.</font><br>");
                                        }

                                    }
                                }
                            }
                        }

                        else
                        {
                            List<VMCompteur> recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(recListeOeuv.FirstOrDefault().OEUV_ID, stSaison, stTypeProg);
                            if (recListe.Any() == true && recListe != null)
                            {
                                decimal IdCompteur = recListe.First().CPTR_ID;
                                if (!_serviceComptages.IsCompteurTraiter(IdCompteur, stDateheureDifFr, chaineCode))//cCompte.isTraiter(IdCompteur, stDateheureDifFr, cCompte.getCodeChaine(stChaine))
                                {
                                    VMOeuvre oeuvreAValider = recListeOeuv.First();
                                    bool plausible;
                                    string causeAValider = ExpliquerAValider(oeuvreAValider.OEUV_ID, stTypeProg, stRealisateur, personnesXml, out plausible);
                                    if (!plausible)
                                    {
                                        // Aucune affaire ouverte avec clause pourcentage, ou catégorie différente sans aucun talent commun :
                                        // ce n'est pas l'œuvre de la diffusion, ligne « Non retenue » (cause recalculée par TracerNonRetenue)
                                        LoggerTech.InfoFormat("Diffusion {0} : œuvre {1} écartée ({2})", stTitre, oeuvreAValider.OEUV_ID, causeAValider);
                                        oeuvresCandidates = recListeOeuv;
                                        causeNonRetenue = null;
                                    }
                                    else
                                    {
                                    LoggerTech.InfoFormat("Diffusion {0} à valider manuellement (œuvre {1}) : {2}", stTitre, oeuvreAValider.OEUV_ID, causeAValider);
                                    bodyMail.AppendLine($"<font color='red'>{stTitre} {recListe.First().OEUV_ID} {recListeOeuv.FirstOrDefault().CATE_OEUV_CODE} {stCommentaire} {stDateheureDifFr} sur {stChaine}. Traitement à valider manuellement parce que {WebUtility.HtmlEncode(causeAValider)}.</font><br>");
                                    TracerDiffusion("TITRE", "A_VALIDER", oeuvreAValider.OEUV_ID, oeuvreAValider.OEUV_TITR, IdCompteur,
                                        _serviceAffaire.GetListeAffairesByOeuvre(oeuvreAValider.OEUV_ID),
                                        "À valider manuellement parce que " + causeAValider);
                                    }
                                }
                                else
                                {
                                    dejaTraitee = true;
                                }
                            }
                            else
                            {
                                oeuvresCandidates = recListeOeuv;
                                bool plausibleSansCompteur;
                                string causeSansCompteur = ExpliquerAValider(recListeOeuv.First().OEUV_ID, stTypeProg, stRealisateur, personnesXml, out plausibleSansCompteur);
                                // Œuvre pas plausible : cause recalculée par TracerNonRetenue (sur l'œuvre la plus probable)
                                causeNonRetenue = plausibleSansCompteur ? "aucun compteur n'existe pour l'œuvre et " + causeSansCompteur : null;
                            }

                        }
                    }
                }

                // Titre connu dans GDM mais diffusion écartée sans rien compter : une ligne « Non retenue » avec la cause
                if (nbrTitreExist > 0 && !dejaTraitee && _lignesTable.Count == lignesAvant)
                {
                    // Les lignes « Non retenue » ne vont que dans DIFFUSION_TV / DIFFUSION_TV_TEMP, pas dans le fichier HTML
                    TracerNonRetenue(stTitre, stTypeProg, stRealisateur, personnesXml, oeuvresCandidates, causeNonRetenue,
                        stCommentaire, stDateheureDifFr, stChaine);
                }
            }

            content.AppendLine(bodyMail.ToString());
            LoggerTech.InfoFormat("traitement de la diffusion {0} terminé..", stTitre);
            return content.ToString();
        }

        /// <summary>
        /// Intégration de l'historique dans DIFFUSION_TV
        /// (Ngdm.App.Batch.exe IntegrationDiffusionTV &lt;société&gt; [Recommencer] [Temp] [Chaine=&lt;code&gt;]) :
        /// tous les zips du dossier Traités, du plus récent au plus ancien, traités comme une relance (aucun comptage,
        /// compteur ni œuvre modifiés, pas de mail) mais écrits dans DIFFUSION_TV. Les dates terminées sont notées dans
        /// Integration\Integration_&lt;société&gt;.txt : après un arrêt, le batch reprend à la date interrompue.
        /// Temp (page Relance diff. TV) : résultat dans DIFFUSION_TV_TEMP, dossier et suivi dans IntegrationTemp.
        /// Chaine : une seule chaîne (suivi propre à la chaîne, seules ses lignes sont remplacées).
        /// Code retour 2 : tout est déjà intégré.
        /// </summary>
        public static void IntegrerHistorique(string sociCode, bool recommencer, bool temp = false, string chaine = null)
        {
            chaine = string.IsNullOrWhiteSpace(chaine) ? null : chaine.Trim();
            DiffusionTvMain lecteur = new DiffusionTvMain(sociCode, chaineFiltre: chaine, integration: true, integrationTemp: temp);
            string rootCheminDifTV = lecteur._serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            string folderTraite = Path.Combine(rootCheminDifTV, temp ? DossierTraitesTemp : "Traités");
            string folderIntegration = Path.Combine(rootCheminDifTV, temp ? "IntegrationTemp" : "Integration");
            if (!Directory.Exists(folderIntegration))
            {
                Directory.CreateDirectory(folderIntegration);
            }
            string nomChaineFichier = chaine == null ? "" : "_" + Regex.Replace(chaine, @"[^A-Za-z0-9_-]", "_");
            string fichierSuivi = Path.Combine(folderIntegration, $"Integration_{sociCode}{nomChaineFichier}.txt");
            Console.WriteLine((temp ? "Intégration dans la table temporaire" : "Intégration dans la liste officielle")
                + (chaine != null ? $", chaîne {chaine} seulement." : ", toutes les chaînes."));
            if (recommencer && File.Exists(fichierSuivi))
            {
                File.Delete(fichierSuivi);
                Console.WriteLine("Suivi effacé : l'intégration recommence depuis le zip le plus récent.");
            }
            HashSet<string> faites = new HashSet<string>(File.Exists(fichierSuivi)
                ? File.ReadAllLines(fichierSuivi).Select(l => l.Trim()).Where(l => l.Length > 0)
                : Enumerable.Empty<string>());

            List<DateTime> dates = new List<DateTime>();
            if (Directory.Exists(folderTraite))
            {
                foreach (string zip in Directory.GetFiles(folderTraite, "GDMWeb_*.ZIP"))
                {
                    Match m = Regex.Match(Path.GetFileName(zip), @"^GDMWeb_(\d{8})\.ZIP$", RegexOptions.IgnoreCase);
                    DateTime date;
                    if (m.Success && DateTime.TryParseExact(m.Groups[1].Value, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    {
                        dates.Add(date);
                    }
                }
            }
            List<DateTime> aFaire = dates.Distinct().Where(d => !faites.Contains(d.ToString("yyyyMMdd"))).OrderByDescending(d => d).ToList();
            string bilan = $"{dates.Count} zip(s) dans {folderTraite}, {faites.Count} date(s) déjà intégrée(s), {aFaire.Count} à intégrer.";
            Console.WriteLine(bilan);
            lecteur.LoggerTech.Info("Intégration de l'historique : " + bilan);
            if (aFaire.Count == 0)
            {
                Console.WriteLine("Tout est déjà intégré.");
                Environment.ExitCode = 2;
                return;
            }
            int n = 0;
            foreach (DateTime date in aFaire)
            {
                n++;
                Console.WriteLine($"[{n}/{aFaire.Count}] Intégration du {date:dd/MM/yyyy}");
                // Nouvelle instance par date : listes et erreurs propres à la date
                new DiffusionTvMain(sociCode, chaineFiltre: chaine, integration: true, integrationTemp: temp).ProcessAsync(date).Wait();

                File.AppendAllText(fichierSuivi, date.ToString("yyyyMMdd") + Environment.NewLine);
            }
            Console.WriteLine("Intégration terminée.");
        }

        /// <summary>Affaire d'une œuvre, lue pour expliquer pourquoi une diffusion n'est pas comptée automatiquement.</summary>
        public class AffaireDiagnostic
        {
            public decimal OEUV_ID { get; set; }
            public string OEUV_TITR { get; set; }
            public string CATE_OEUV_CODE { get; set; }
            public string OEUV_REAL { get; set; }
            public string OEUV_PILO { get; set; }
            public decimal AFFA_ID { get; set; }
            public string SOCI_CODE { get; set; }
            public string AFFA_CLAU_PCTG { get; set; }
            public string AFFA_TYPE_CLOT { get; set; }
            public string TALE_NOM { get; set; }
            public string TALE_PREN { get; set; }
            public string AFFA_TALE_NOM { get; set; }
        }

        /// <summary>Affaires des œuvres données, ou à défaut des œuvres de même titre que la diffusion.</summary>
        private List<AffaireDiagnostic> ChargerAffairesDiagnostic(List<decimal> oeuvIds, string titre, string typeProg)
        {
            string sql = "SELECT O.OEUV_ID, O.OEUV_TITR, O.CATE_OEUV_CODE, O.OEUV_REAL, O.OEUV_PILO, A.AFFA_ID, A.SOCI_CODE, A.AFFA_CLAU_PCTG, "
                + "A.AFFA_TYPE_CLOT, T.TALE_PSEU_NOM AS TALE_NOM, T.TALE_PSEU_PREN AS TALE_PREN, A.AFFA_TALE_NOM "
                + "FROM Oeuvre O JOIN Affaire A ON A.OEUV_ID = O.OEUV_ID LEFT JOIN Talent T ON T.TALE_ID = A.TALE_ID WHERE ";
            List<SqlParameter> parametres = new List<SqlParameter>();
            // Œuvres données (ids) et/ou œuvres de même titre (titre)
            bool avecIds = oeuvIds != null && oeuvIds.Count > 0;
            if (!avecIds && titre == null)
            {
                return new List<AffaireDiagnostic>();
            }
            sql += "(";
            if (avecIds)
            {
                sql += "O.OEUV_ID IN (" + string.Join(",", oeuvIds.Distinct().Select(i => i.ToString(CultureInfo.InvariantCulture))) + ")";
            }
            if (titre != null)
            {
                string sansAccent = titre.ElimineAccents();
                sql += (avecIds ? " OR " : "") + "(LOWER(O.OEUV_TITR) = @titre OR LOWER([dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)) = @titreSansAccent";
                parametres.Add(new SqlParameter("@titre", (titre ?? "").Trim().ToLower()));
                parametres.Add(new SqlParameter("@titreSansAccent", sansAccent));
                if (typeProg == "Série" || typeProg == "Feuilleton")
                {
                    sql += " OR LOWER([dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)) LIKE @titreSaison";
                    parametres.Add(new SqlParameter("@titreSaison", sansAccent + " saison%"));
                }
                sql += ")";
            }
            sql += ")";
            sql += " ORDER BY O.OEUV_ID, A.AFFA_ID";
            using (Ngdm.App.Entities.EFDbContext context = new Ngdm.App.Entities.EFDbContext())
            {
                return context.Database.SqlQuery<AffaireDiagnostic>(sql, parametres.Cast<object>().ToArray()).ToList();
            }
        }

        /// <summary>Nom sans accent, en minuscules, espaces simples (pour comparer GDM et fichier).</summary>
        private static string NormaliserNom(string valeur)
        {
            return Regex.Replace((valeur ?? "").ElimineAccents().Replace("-", " "), @"\s+", " ").Trim();
        }

        private static string ListeAffaires(IEnumerable<AffaireDiagnostic> affaires)
        {
            List<string> liste = affaires.Select(a => a.AFFA_ID.ToString(CultureInfo.InvariantCulture)).Distinct().ToList();
            return (liste.Count > 1 ? "affaires " : "affaire ") + string.Join(", ", liste);
        }

        /// <summary>Catégorie de l'œuvre différente de celle déduite du type du fichier (Film = LM, Série = STV...).</summary>
        private string CauseCategorie(AffaireDiagnostic oeuvre, string typeProg)
        {
            string catAttendue = _serviceOeuvre.GetCategorieOeuvre(typeProg ?? "");
            if (string.IsNullOrEmpty(catAttendue))
            {
                return $"le type « {typeProg} » du fichier n'est associé à aucune catégorie d'œuvre GDM";
            }
            if (!string.Equals((oeuvre.CATE_OEUV_CODE ?? "").Trim(), catAttendue, StringComparison.OrdinalIgnoreCase))
            {
                return $"la catégorie de l'œuvre ({oeuvre.CATE_OEUV_CODE}) ne correspond pas au type « {typeProg} » du fichier (catégorie {catAttendue} attendue)";
            }
            return null;
        }

        /// <summary>Réalisateur du fichier absent du champ réalisateur de l'œuvre.</summary>
        private static string CauseRealisateur(AffaireDiagnostic oeuvre, string realisateursXml)
        {
            List<string> reals = (realisateursXml ?? "").Split(',').Select(r => r.Trim()).Where(r => r.Length > 0).ToList();
            if (reals.Count == 0)
            {
                return null;
            }
            string realOeuvre = NormaliserNom(oeuvre.OEUV_REAL);
            if (realOeuvre.Length == 0)
            {
                return $"le réalisateur de l'œuvre n'est pas renseigné dans GDM (fichier : {reals[0]})";
            }
            if (reals.Any(r => { string n = NormaliserNom(r); return n.Length > 0 && (realOeuvre.Contains(n) || n.Contains(realOeuvre)); }))
            {
                return null;
            }
            return $"le réalisateur du fichier ({reals[0]}) ne correspond pas à celui de l'œuvre ({oeuvre.OEUV_REAL})";
        }

        /// <summary>
        /// Œuvre trouvée par le titre et le réalisateur mais pas confirmée par les talents du fichier :
        /// explique pourquoi (texte du fichier HTML et de la colonne Commentaire).
        /// </summary>
        /// <param name="plausible">
        /// false si l'œuvre n'est sûrement pas celle de la diffusion : aucune affaire ouverte avec « Clauses pourcent. »,
        /// ou catégorie différente du type du fichier sans aucun talent sous contrat parmi les personnes du fichier.
        /// </param>
        private string ExpliquerAValider(decimal oeuvId, string typeProg, string realisateursXml, List<string[]> personnesXml, out bool plausible)
        {
            plausible = true;
            try
            {
                List<AffaireDiagnostic> lignes = ChargerAffairesDiagnostic(new List<decimal> { oeuvId }, null, typeProg)
                    .Where(l => l.SOCI_CODE != "003").ToList();
                if (lignes.Count == 0)
                {
                    plausible = false;
                    return "aucune affaire n'est rattachée à l'œuvre";
                }
                List<string> causes = new List<string>();
                string causeCat = CauseCategorie(lignes[0], typeProg);
                if (causeCat != null)
                {
                    causes.Add(causeCat);
                }
                List<AffaireDiagnostic> valides = lignes.Where(l => string.IsNullOrWhiteSpace(l.AFFA_TYPE_CLOT) && l.AFFA_CLAU_PCTG == "O").ToList();
                bool talentTrouve = false;
                if (valides.Count == 0)
                {
                    causes.Add($"aucune affaire ouverte n'a « Clauses pourcent. » cochée ({ListeAffaires(lignes)})");
                }
                else if (personnesXml == null || personnesXml.Count == 0)
                {
                    causes.Add("le fichier ne donne aucun acteur pour cette diffusion");
                }
                else
                {
                    // Le batch compare « pseudo nom + pseudo prénom » du talent aux personnes du fichier écrites sans accent
                    HashSet<string> xmlSansAccent = new HashSet<string>();
                    HashSet<string> xmlNormalise = new HashSet<string>();
                    HashSet<string> xmlNoms = new HashSet<string>();
                    foreach (string[] p in personnesXml)
                    {
                        xmlSansAccent.Add((p[0] + " " + p[1]).ElimineAccents());
                        xmlSansAccent.Add((p[1] + " " + p[0]).ElimineAccents());
                        xmlNormalise.Add(NormaliserNom(p[0] + " " + p[1]));
                        xmlNormalise.Add(NormaliserNom(p[1] + " " + p[0]));
                        xmlNoms.Add(NormaliserNom(p[0]));
                    }
                    string talentAccent = null;
                    string talentSansPrenom = null;
                    foreach (AffaireDiagnostic a in valides)
                    {
                        string nom = (a.TALE_NOM ?? "").Trim();
                        string prenom = (a.TALE_PREN ?? "").Trim();
                        string nomPrenom = (nom + " " + prenom).Trim();
                        if (prenom.Length == 0)
                        {
                            if (nom.Length > 0 && xmlNoms.Contains(NormaliserNom(nom)))
                            {
                                talentSansPrenom = nom;
                            }
                            continue;
                        }
                        // Comparaison sans accent des deux côtés (GetOeuvreByTitreAndRealAndAuteur)
                        if (xmlSansAccent.Contains(nomPrenom.ElimineAccents()))
                        {
                            talentTrouve = true;
                        }
                        else if (xmlNormalise.Contains(NormaliserNom(nomPrenom)))
                        {
                            talentAccent = (prenom + " " + nom).Trim();
                        }
                    }
                    if (!talentTrouve)
                    {
                        if (talentAccent != null)
                        {
                            causes.Add($"le nom du talent « {talentAccent} » ne correspond à celui du fichier qu'en ignorant les tirets");
                        }
                        else if (talentSansPrenom != null)
                        {
                            causes.Add($"le pseudo prénom du talent « {talentSansPrenom} » est vide dans GDM");
                        }
                        else
                        {
                            List<string> talents = valides.Select(a => ((a.TALE_PREN ?? "").Trim() + " " + (a.TALE_NOM ?? "").Trim()).Trim())
                                .Where(t => t.Length > 0).Distinct().ToList();
                            List<string> personnes = personnesXml.Select(p => (p[1] + " " + p[0]).Trim()).Distinct().ToList();
                            causes.Add($"aucun talent sous contrat ({string.Join(", ", talents)}) ne figure parmi les personnes du fichier ("
                                + string.Join(", ", personnes.Take(6)) + (personnes.Count > 6 ? "..." : "") + ")");
                        }
                    }
                }
                if (causes.Count == 0 || talentTrouve)
                {
                    string causeReal = CauseRealisateur(lignes[0], realisateursXml);
                    if (causeReal != null)
                    {
                        causes.Add(causeReal);
                    }
                }
                if (causes.Count == 0)
                {
                    causes.Add("les acteurs et le réalisateur du fichier ne suffisent pas à confirmer l'œuvre");
                }
                plausible = valides.Count > 0 && !(causeCat != null && !talentTrouve);
                return string.Join(" ; ", causes);
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error($"Diagnostic de l'œuvre {oeuvId} impossible", ex);
                return "cause non déterminée (voir le log du batch)";
            }
        }

        /// <summary>
        /// Titre connu dans GDM mais diffusion écartée sans comptage : trace une ligne NON_RETENU avec la cause,
        /// seulement si l'œuvre a une affaire de la société du batch. La ligne HTML retournée n'est plus écrite dans le fichier.
        /// </summary>
        /// <summary>Cas de non-retenue éliminés (table DIFFUSION_TV_CAS_ELIMINE), lus une fois par traitement.</summary>
        private HashSet<string> _casElimines;
        private HashSet<string> CasElimines
        {
            get
            {
                if (_casElimines == null)
                {
                    _casElimines = new HashSet<string>(CasNonRetenuDiffusionTv.CodesElimines());
                    LoggerTech.InfoFormat("Cas de non-retenue éliminés : {0}", _casElimines.Count == 0 ? "aucun" : string.Join(", ", _casElimines));
                }
                return _casElimines;
            }
        }

        private string TracerNonRetenue(string titre, string typeProg, string realisateursXml, List<string[]> personnesXml,
            List<VMOeuvre> oeuvresCandidates, string cause, string stCommentaire, string stDateheureDifFr, string stChaine)
        {
            try
            {
                string sociCode = BatchUser.UserSocieteLoginCode;
                List<AffaireDiagnostic> lignes = ChargerAffairesDiagnostic(oeuvresCandidates?.Select(o => o.OEUV_ID).ToList(), titre ?? "", typeProg)
                    .Where(l => l.SOCI_CODE == sociCode).ToList();
                if (lignes.Count == 0)
                {
                    return "";
                }
                // Œuvre la plus probable : catégorie attendue pour le type du fichier, puis titre identique
                string catAttendue = _serviceOeuvre.GetCategorieOeuvre(typeProg ?? "");
                string titreNormalise = NormaliserNom(titre);
                decimal oeuvId = lignes
                    .GroupBy(l => l.OEUV_ID)
                    .OrderByDescending(g => (string.Equals((g.First().CATE_OEUV_CODE ?? "").Trim(), catAttendue, StringComparison.OrdinalIgnoreCase) ? 2 : 0)
                        + (NormaliserNom(g.First().OEUV_TITR) == titreNormalise ? 1 : 0))
                    .ThenBy(g => g.Key)
                    .First().Key;
                List<AffaireDiagnostic> lignesOeuvre = lignes.Where(l => l.OEUV_ID == oeuvId).ToList();
                // La cause reçue concerne la première œuvre candidate : refaite si une autre œuvre est retenue
                if (cause != null && oeuvresCandidates != null && oeuvresCandidates.Count > 0 && oeuvresCandidates[0].OEUV_ID != oeuvId)
                {
                    cause = null;
                }
                if (cause == null)
                {
                    List<AffaireDiagnostic> ouvertes = lignesOeuvre.Where(l => string.IsNullOrWhiteSpace(l.AFFA_TYPE_CLOT)).ToList();
                    if (ouvertes.Count == 0)
                    {
                        cause = $"toutes les affaires de l'œuvre sont clôturées ({ListeAffaires(lignesOeuvre)})";
                    }
                    else if (!ouvertes.Any(l => l.AFFA_CLAU_PCTG == "O"))
                    {
                        cause = $"« Clauses pourcent. » n'est cochée sur aucune affaire de l'œuvre ({ListeAffaires(ouvertes)})";
                    }
                    else if (personnesXml == null || personnesXml.Count == 0)
                    {
                        cause = "le fichier ne donne ni acteur ni réalisateur pour cette diffusion";
                    }
                    else if (lignesOeuvre[0].OEUV_PILO == "O")
                    {
                        cause = "l'œuvre est marquée « pilote » dans GDM";
                    }
                    else
                    {
                        cause = CauseCategorie(lignesOeuvre[0], typeProg)
                            ?? CauseRealisateur(lignesOeuvre[0], realisateursXml)
                            ?? "le titre ou le réalisateur de l'œuvre ne correspondent pas assez à ceux du fichier";
                    }
                }
                // Cas éliminé (popup « Cas des non retenues » de GDM Web) : diffusion rejetée comme avant, sans ligne « Non retenue »
                string casCode = CasNonRetenuDiffusionTv.CodeDeCause(cause);
                if (casCode != null && CasElimines.Contains(casCode))
                {
                    LoggerTech.InfoFormat("Diffusion {0} non retenue (œuvre {1}), cas {2} éliminé : pas de ligne Non retenue ({3})", titre, oeuvId, casCode, cause);
                    return "";
                }
                int autres = lignes.Select(l => l.OEUV_ID).Distinct().Count() - 1;
                if (autres > 0)
                {
                    cause += $" (et {autres} autre(s) œuvre(s) de même titre)";
                }
                LoggerTech.InfoFormat("Diffusion {0} non retenue (œuvre {1}) : {2}", titre, oeuvId, cause);
                TracerDiffusion("TITRE", "NON_RETENU", oeuvId, lignesOeuvre[0].OEUV_TITR, null,
                    // Toutes les affaires de la société, même sans clause pourcentage (sinon la ligne ne serait pas écrite)
                    lignesOeuvre.GroupBy(l => l.AFFA_ID).Select(g => new VMAffaire
                    {
                        AFFA_ID = g.Key,
                        SOCI_CODE = g.First().SOCI_CODE,
                        AFFA_TALE_NOM = g.First().AFFA_TALE_NOM ?? ((g.First().TALE_PREN ?? "") + " " + (g.First().TALE_NOM ?? "")).Trim()
                    }).ToList(),
                    "Non retenue parce que " + cause);
                return $"<font color='#b26b00'>{titre} {oeuvId} {lignesOeuvre[0].CATE_OEUV_CODE} {stCommentaire} {stDateheureDifFr} sur {stChaine}. "
                    + $"Non retenue parce que {WebUtility.HtmlEncode(cause)}.</font><br>";
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error($"Diagnostic de la diffusion {titre} impossible", ex);
                return "";
            }
        }

        /// <summary>
        /// Épisode du fichier compris dans la liste d'épisodes du titre de l'œuvre, après « Ep », « Ep. », « Épisode(s) » :
        /// numéros séparés par « , », « & », « + », « / », « et », ou intervalles « 1 à 3 », « 1 a 3 », « 1 au 3 », « 1-3 ».
        /// </summary>
        private static bool EpisodeDansTitre(string titreOeuvre, string episodeXml)
        {
            int numEpXml;
            if (string.IsNullOrWhiteSpace(titreOeuvre) || !int.TryParse((episodeXml ?? "").Trim(), out numEpXml))
            {
                return false;
            }
            foreach (Match m in Regex.Matches(titreOeuvre, @"\b(?:[ée]pisodes?|ep)\b\.?\s*((?:\d+|\s|,|&|\+|/|-|\bet\b|\bà\b|\ba\b|\bau\b)+)", RegexOptions.IgnoreCase))
            {
                string liste = m.Groups[1].Value;
                // Intervalles d'abord, puis numéros seuls
                foreach (Match intervalle in Regex.Matches(liste, @"(\d+)\s*(?:-|à|au|a)\s*(\d+)", RegexOptions.IgnoreCase))
                {
                    int debut = int.Parse(intervalle.Groups[1].Value);
                    int fin = int.Parse(intervalle.Groups[2].Value);
                    // Pas un intervalle d'épisodes (ex. « Ep 3 - 2020 » : année)
                    if (Math.Max(debut, fin) > 999)
                    {
                        continue;
                    }
                    if (numEpXml >= Math.Min(debut, fin) && numEpXml <= Math.Max(debut, fin))
                    {
                        return true;
                    }
                }
                string seuls = Regex.Replace(liste, @"(\d+)\s*(?:-|à|au|a)\s*(\d+)", " ", RegexOptions.IgnoreCase);
                foreach (Match numero in Regex.Matches(seuls, @"\d+"))
                {
                    if (int.Parse(numero.Value) == numEpXml)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool VerifEpisodeIsExiste(string episodesDB, string episodeXml)
        {
            string deb = "";
            string fin = "";
            string deb1 = "";
            string fin1 = "";

            int numEpXml = 0;
            int numDebut = 0;
            int numFin = 0;
            int numEp = 0;
            int numEpDB = 0;
            string[] monTab = new string[] { };
            string[] seprators = new String[] { " " };
            bool verifEpisodeIsExiste = false;
            episodesDB = episodesDB.Replace(".", "").Trim();
            episodesDB = episodesDB.Replace("/", " ");
            episodesDB = episodesDB.Replace("-", " ");
            episodesDB = episodesDB.Replace("[", "");
            episodesDB = episodesDB.Replace("]", "");
            episodesDB = episodesDB.Replace("(", "");
            episodesDB = episodesDB.Replace(")", "");

            for (int i = 0; i < episodesDB.Length; i++)
            {
                if (episodesDB.Substring(i, 1).ToIntValue() == 0 && episodesDB.Substring(i, 1) != "" && episodesDB.Substring(i, 1) != "à")
                {
                    episodesDB = episodesDB.Replace(episodesDB.Substring(i, 1), "");
                }
            }
            episodesDB = episodesDB.Replace(" à ", "à");
            episodesDB = episodesDB.Replace(" à", "");
            episodesDB = episodesDB.Trim();
            for (int i = 0; i < episodesDB.Length; i++)
            {
                episodesDB = episodesDB.Replace("  ", " ");
            }
            if (episodesDB.Contains(" "))
            {
                if (episodesDB.Contains("à"))
                {

                    deb = episodesDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries)[0];
                    deb = deb.Trim();
                    fin = episodesDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries)[1];
                    if (deb.Contains("à"))
                    {
                        deb1 = deb.Split('à')[0].Trim();
                        fin1 = (deb.Split('à')[1].TrimStart()).Split(seprators, StringSplitOptions.RemoveEmptyEntries)[0];
                        int.TryParse(episodeXml, out numEpXml);
                        int.TryParse(deb1.Trim(), out numDebut);
                        int.TryParse(fin1.Trim(), out numFin);
                        if (numEpXml >= numDebut && numEpXml <= numFin)
                        {
                            verifEpisodeIsExiste = true;
                            return verifEpisodeIsExiste;
                        }
                    }
                    if (fin.Contains("à"))
                    {
                        deb1 = fin.Split('à')[0].Trim();
                        fin1 = (fin.Split('à')[1].TrimStart()).Split(seprators, StringSplitOptions.RemoveEmptyEntries)[0];
                        int.TryParse(episodeXml, out numEpXml);
                        int.TryParse(deb1.Trim(), out numDebut);
                        int.TryParse(fin1.Trim(), out numFin);
                        if (numEpXml >= numDebut && numEpXml <= numFin)
                        {
                            verifEpisodeIsExiste = true;
                            return verifEpisodeIsExiste;
                        }
                    }


                }
                else
                {
                    monTab = episodesDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries);
                    int.TryParse(episodeXml, out numEpXml);
                    for (int i = 0; i < monTab.Length; i++)
                    {
                        int.TryParse(monTab[i].Trim(), out numEp);
                        if (numEpXml == numEp)
                        {
                            verifEpisodeIsExiste = true;
                            return verifEpisodeIsExiste;
                        }
                    }

                }
            }
            else
            {
                if (episodesDB.Contains("à"))
                {
                    deb = episodesDB.Split('à')[0].Trim();
                    fin = (episodesDB.Split('à')[1].TrimStart()).Split(seprators, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
                    int.TryParse(episodeXml, out numEpXml);
                    int.TryParse(deb.Trim(), out numDebut);
                    int.TryParse(fin.Trim(), out numFin);
                    if (numEpXml >= numDebut && numEpXml <= numFin)
                    {
                        verifEpisodeIsExiste = true;
                        return verifEpisodeIsExiste;
                    }
                }
                else
                {
                    if (episodesDB.Contains(" "))
                    {
                        int.TryParse(episodeXml, out numEpXml);
                        monTab = episodesDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < monTab.Length; i++)
                        {
                            int.TryParse(monTab[i].Trim(), out numEp);
                            if (numEpXml == numEp)
                            {
                                verifEpisodeIsExiste = true;
                                return verifEpisodeIsExiste;
                            }
                        }
                    }
                    else
                    {
                        int.TryParse(episodeXml, out numEpXml);
                        int.TryParse(episodesDB.Trim(), out numEpDB);
                        if (numEpXml == numEpDB)
                        {
                            verifEpisodeIsExiste = true;
                        }
                    }
                }


            }





            return verifEpisodeIsExiste;
        }

        private bool VerifSaisonIsExiste(string saisonDB, string stSaison)
        {
            bool verifSaisonIsExiste = false;
            string saison = "";
            saisonDB = saisonDB.Replace(".", "").Trim();
            saisonDB = saisonDB.Replace("/", " ");
            saisonDB = saisonDB.Replace("-", " ");
            saisonDB = saisonDB.Replace("[", "");
            saisonDB = saisonDB.Replace("]", "");
            saisonDB = saisonDB.Replace("(", "");
            saisonDB = saisonDB.Replace(")", "");
            saisonDB = saisonDB.Trim();
            if (saisonDB.ToLower().StartsWith("saison"))
            {
                string[] seprators = new String[] { "saison" };
                saison = saisonDB.ToLower().Split(seprators, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
                // numéro qui suit « saison »
                saison = Regex.Match(saison, @"\d+").Value;
                if (stSaison == saison.Trim())
                {
                    verifSaisonIsExiste = true;
                }
            }
            if (saisonDB.ToLower().Contains("ère série") || saisonDB.ToLower().Contains("ére sèrie"))
            {
                string[] seprators = new String[] { "ère" };
                saison = saisonDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
                // numéro qui précède « ère série »
                saison = Regex.Match(saison, @"(\d+)\s*$").Groups[1].Value;
                if (stSaison == saison.Trim())
                {
                    verifSaisonIsExiste = true;
                }
            }

            return verifSaisonIsExiste;
        }
        private string IncrementeCompteurOeuvreSur(List<VMOeuvre> oeuvreList, string stDateheureDifFr, string stChaine, string chaineCode, string stTypeProg, string stSaison, string stEpisode)
        {

            if (oeuvreList == null || oeuvreList.Any() == false)
            {
                return "";
            }
            DateTime dateValue;
            DateTime.TryParse(stDateheureDifFr, _cultureFr, DateTimeStyles.None, out dateValue);
            VMOeuvre vmOeuvre = oeuvreList.FirstOrDefault();
            List<VMCompteur> recListe = null;

            StringBuilder bodyMail = new StringBuilder();
            string NomSociete = "";
            //on récupère les données de tous les comptes du compteur choisi par l'utilisateur
            recListe = _serviceCompteurs.RecupDonneesCompteurListeByOeuvre(vmOeuvre.OEUV_ID, stSaison, stTypeProg);
            if (recListe.Any() == false)
            {
                //pour le 1er passage on rajoute un nouveau compteur
                //YTR 04/09/2018
                recListe = AjouterCompteur(vmOeuvre.OEUV_ID, vmOeuvre.OEUV_TITR, vmOeuvre.CATE_OEUV_CODE, dateValue, stSaison, stTypeProg);
            }

            decimal IdCompteur = recListe.First().CPTR_ID;

            bool dejaCompte = EstDejaCompte(IdCompteur, stDateheureDifFr, chaineCode);
            if (!dejaCompte)
            {
                AjouterComptage(IdCompteur, dateValue, chaineCode, commentaire: "");
            }

            if (recListe.Any())
            {
                bodyMail.AppendLine($"<font color='blue'>{vmOeuvre.OEUV_TITR} {vmOeuvre.OEUV_ID} {vmOeuvre.CATE_OEUV_CODE}");
                bodyMail.AppendLine($" {stDateheureDifFr} sur {stChaine}.</font> <font color='black'><b>(Trouvé par code)</b></font><br>");
                //Ajout des liste des affaires attachés a cette Oeuvres
                List<VMAffaire> recListeAff = _serviceAffaire.GetListeAffairesByOeuvre(vmOeuvre.OEUV_ID);
                TracerDiffusion("CODE", dejaCompte ? "DEJA_COMPTE" : "COMPTE", vmOeuvre.OEUV_ID, vmOeuvre.OEUV_TITR, IdCompteur, recListeAff);
                if (recListeAff.Any() == true && recListeAff != null)
                {
                    foreach (VMAffaire affa in recListeAff)
                    {
                        if (affa.SOCI_CODE == "001")
                        {
                            NomSociete = "ARTMEDIA";
                        }
                        else
                        {
                            NomSociete = "VMA";
                        }
                        bodyMail.AppendLine($"<font color='green'>{affa.AFFA_ID} {affa.AFFA_TALE_NOM} {NomSociete}.</font><br>");
                    }
                }
            }
            return bodyMail.ToString();
        }
    }





}
