using log4net;
using Ngdm.App.Batch.Common;
using Ngdm.App.Batch.XmlEntities;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Ngdm.App.Batch.DiffusionTv
{
    public class SortieCinemaMain : BatchBase, IBatchAsync
    {
        private ServiceOeuvre _serviceOeuvre = null;
        private ServiceOperateur _serviceOperateur = null;
        private ServiceCommun _serviceCommun = null;
        private ServiceTalent _serviceTalent = null;
        public SortieCinemaMain(string sociCode) : base(sociCode, "SortieCinema")
        {
            _serviceOeuvre = new ServiceOeuvre(BatchUser);
            _serviceOperateur = new ServiceOperateur(BatchUser);
            _serviceCommun = new ServiceCommun(BatchUser);
            _serviceTalent = new ServiceTalent(BatchUser);
        }

        protected override string MailingList
        {
            get { return ConfigurationManager.AppSettings["GroupMail_SortieCinema"]; }
        }

        public async Task ProcessAsync(DateTime execDate)
        {
            string tmpPathHtml = Path.Combine(ConfigTools.GetSetting("TmpPathHtml"), "SortieCine", execDate.ToString("yyyyMMdd"));
            string rootSortiesCine = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminSortieCine_Web);
            string folderEnCours = Path.Combine(rootSortiesCine, "EnCours");
            string folderTraite = Path.Combine(rootSortiesCine, "Traités");
            string fileName = "NouveauxFilms.xml";
            string localFilePath = string.Empty;
            string ftpUserName = ConfigTools.GetSetting("FtpUser");
            string ftpPassword = ConfigTools.GetSetting("FtpPwd");
            string ftpServer = ConfigTools.GetSetting("FtpServer");
            string remoteFilePath = $"ftp://{ftpServer}/{fileName}";
            int nbrSortiesDeFilmsAnnoncees = 0, nbrSortiesDeTousLesFilmsAnnoncees = 0;
            StringBuilder bodyMail = new StringBuilder("");
            StringBuilder bodyMailAllFilm = new StringBuilder();
            string mailingList = ConfigTools.GetSetting("SmtpDebugEmailto");
            if (string.IsNullOrEmpty(mailingList))
            {
                mailingList = _serviceOperateur.GetMailingOperateurGroup(MailingList);
            }
            string sujetMail = "";
            LoggerTech.Info("************************************************************************");
            LoggerTech.InfoFormat("Starting Sortie Cinema Process (execDate : {0}, sociCode : {1})", execDate.ToShortDateString(), BatchUser.UserSocieteLoginCode);
            if (!Directory.Exists(tmpPathHtml))
            {
                Directory.CreateDirectory(tmpPathHtml);
            }
            if (!Directory.Exists(folderEnCours))
            {
                Directory.CreateDirectory(folderEnCours);
            }

            if (!Directory.Exists(folderTraite))
            {
                Directory.CreateDirectory(folderTraite);
            }
            LoggerTech.InfoFormat("Start Downloading {0} File From FTP", fileName);
            try
            {
                FluxAgenda docitem = null;
                Contenus rootItem = null;
                localFilePath = FtpTools.DownloadFileFromFtp(ftpServer, ftpUserName, ftpPassword, "", fileName, folderEnCours);
                if (File.Exists(localFilePath))
                {
                    LoggerTech.InfoFormat("Patientez traitement en cours...");
                    XmlSerializer serializer = new XmlSerializer(typeof(FluxAgenda));
                    // A FileStream is needed to read the XML document.
                    using (FileStream fs = new FileStream(localFilePath, FileMode.Open))
                    {
                        try
                        {
                            // Pour des raisons de sécurité, DTD interdite dans ce document XML.
                            // Pour activer le traitement DTD, définissez sur Parse la propriété DtdProcessing
                            // sur XmlReaderSettings et transmettez les paramètres à la méthode XmlReader.Create.
                            XmlReaderSettings xmlRs = new XmlReaderSettings();
                            xmlRs.DtdProcessing = DtdProcessing.Ignore;
                            XmlReader readerXmlFile = XmlReader.Create(fs, xmlRs);
                            docitem = (FluxAgenda)serializer.Deserialize(readerXmlFile);
                            rootItem = docitem.Contenus;
                            foreach (Film film in rootItem.Film)
                            {
                                // Un film en erreur ne doit pas arrêter le traitement des films suivants
                                try
                                {
                                    AddFilm(film, ref bodyMailAllFilm, ref bodyMail, LoggerTech, ref nbrSortiesDeFilmsAnnoncees, ref nbrSortiesDeTousLesFilmsAnnoncees);
                                }
                                catch (System.Exception exFilm)
                                {
                                    LoggerTech.Error($"Film « {film?.Titre} » ignoré suite à une erreur : {exFilm.Message}", exFilm);
                                }
                            }
                        }
                        catch (System.Exception ex)
                        {
                            LoggerTech.Error(ex.Message);
                        }
                    }
                    //NouveauxFilms_19-02-2018 10h20
                    fileName = $"GDMWeb_NouveauxFilms_{execDate.ToString("dd-MM-yyyy HH")}h{execDate.ToString("mm")}.xml";
                    // deplacer le fichier une fois qu'il est traité
                    File.Copy(localFilePath, Path.Combine(folderTraite, fileName), true);
                    File.Delete(localFilePath);
                }
                else
                {
                    LoggerTech.Info("Aucun fichier à traité");
                }
                if (string.IsNullOrEmpty(bodyMail.ToString()))
                {
                    LoggerTech.Info("Aucune sortie de film n'est traitée ou tous ces fichier on été déjà traités");
                }
                else
                {
                    StringBuilder tmpFileContent = new StringBuilder($"<html> <head> </head> <body> Bonjour,<br><br>Voici la liste des {nbrSortiesDeFilmsAnnoncees} sorties de films annoncées, concernant ARTMEDIA & VMA: <br><br>{bodyMail}</body></html> ");
                    string htmlFile = Path.Combine(tmpPathHtml, "GDMWeb_ListSortieCine.html");
                    using (FileStream fs = new FileStream(htmlFile, FileMode.Create))
                    {
                        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            sw.WriteLine(tmpFileContent);
                        }
                    }
                    LoggerTech.Info("Traitement Sorties Ciné");
                    sujetMail = $"Sorties Cinéma concernant Artmedia du {execDate.ToString(CST_Core.NEO_SHORT_DATE_BATCH_FORMAT)}";
                    bodyMail = new StringBuilder($"Bonjour,<br><br>Voici la liste des {nbrSortiesDeFilmsAnnoncees} sorties de films annoncées : <br>{bodyMail.ToString()}<P>Cordialement,<br><br> Infos Artmedia-VMA");
                    if (string.IsNullOrEmpty(mailingList))
                    {
                        LoggerTech.Info($"Aucune adresse email n'est configurée dans le groupe {MailingList}. Le notification par messagerie est donc impossible.");
                    }
                    else
                    {
                        //MCA : 04/09/2018 : suite au fiche 613, il ne faut pas bloquer la creation de HTML 
                        // ALL sortie cinéma lorsque le send mail crash ==> vu avec sst 
                        try
                        {
                            string copieEmail = ConfigurationManager.AppSettings["SmtpBccEmails"];
                            LoggerTech.InfoFormat("Begin SendEmailAsync To: \"{0}\", Cc :\"{1}\"", mailingList, copieEmail.GetStringValue());
                            await MailKitTools.SendEmailAsync(mailingList, bodyMail.ToString(), sujetMail, copieEmail);
                            LoggerTech.Info("SendEmailAsync Successfull");
                            LoggerTech.Info($"{nbrSortiesDeFilmsAnnoncees} sorties des films ont été traitées, un mail vous a été envoyé");
                        }
                        catch (System.Exception ex)
                        {
                            LoggerTech.Error(ex);
                        }
                    }
                }
                if (string.IsNullOrEmpty(bodyMailAllFilm.ToString()) == false)
                {
                    StringBuilder tmpFileContent = new StringBuilder($"<html> <head> </head> <body> Bonjour,<br><br>Voici la liste des {nbrSortiesDeTousLesFilmsAnnoncees} sorties de tous les films annoncés : <br><br>{bodyMailAllFilm}</body></html> ");
                    string htmlFile = Path.Combine(tmpPathHtml, "GDMWeb_ListAllSortieCine.html");
                    using (FileStream fs = new FileStream(htmlFile, FileMode.Create))
                    {
                        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                        {
                            sw.WriteLine(tmpFileContent);
                        }
                    }
                    sujetMail = $"Sorties Cinéma du {execDate.ToString(CST_Core.NEO_SHORT_DATE_BATCH_FORMAT)}";
                    bodyMail = new StringBuilder($"Bonjour,<br><br>Voici la liste des {nbrSortiesDeTousLesFilmsAnnoncees} sorties de tous les films annoncés : <br><br>{bodyMailAllFilm }<P>Cordialement,<br><br> Infos Artmedia-VMA");
                    if (string.IsNullOrEmpty(mailingList))
                    {
                        LoggerTech.Info($"Aucune adresse email n'est configurée dans le groupe {MailingList}. Le notification par messagerie est donc impossible.");
                    }
                    else
                    {
                        try
                        {
                            string copieEmail = ConfigurationManager.AppSettings["SmtpBccEmails"];
                            LoggerTech.InfoFormat("Begin SendEmailAsync To: \"{0}\", Cc :\"{1}\"", mailingList, copieEmail.GetStringValue());
                            await MailKitTools.SendEmailAsync(mailingList, bodyMail.ToString(), sujetMail, copieEmail);
                            LoggerTech.Info("SendEmailAsync Successfull");
                        }
                        catch (System.Exception ex)
                        {
                            LoggerTech.Error(ex);
                        }
                    }
                }
                LoggerTech.Info("Traitement terminé");
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error(ex);
            }

            // Fin du batch : préparation de la page d'accueil de GDM Web (films de la liste + affiches).
            // Bloc séparé : un échec ici ne remet pas en cause le traitement des sorties ni l'envoi des mails.
            try
            {
                // Affiches : API Cinéma (api-cinema.com), clé dans le paramètre ApiCinemaKey (vide = pas d'affiches)
                string cleApiCinema = ConfigTools.GetSetting("ApiCinemaKey");
                LoggerTech.InfoFormat("Préparation de l'accueil GDM Web (affiches : {0}) dans {1}", string.IsNullOrWhiteSpace(cleApiCinema) ? "non" : "oui", tmpPathHtml);
                List<VMSortieCineAccueil> filmsAccueil = new ServiceSortieCineAccueil().PreparerAccueil(tmpPathHtml, cleApiCinema, message => LoggerTech.Info(message));
                LoggerTech.InfoFormat("Accueil GDM Web : {0} film(s) préparé(s), {1} affiche(s) téléchargée(s)",
                    filmsAccueil.Count, filmsAccueil.Count(f => !string.IsNullOrEmpty(f.AfficheFichier)));
            }
            catch (System.Exception ex)
            {
                LoggerTech.Error("Accueil GDM Web : échec de la préparation des sorties cinéma", ex);
            }
        }

        private void AddFilm(Film film, ref StringBuilder bodyMailAllFilm, ref StringBuilder bodyMail, ILog LoggerTech, ref int nbrSortiesDeFilmsAnnoncees, ref int nbrSortiesDeTousLesFilmsAnnoncees)
        {
            string stNVisa = string.Empty, stRealisateur = string.Empty, stReal = string.Empty, stNationalite = string.Empty;
            string stDateSortie, stTitre, sAnneeSortie, nomprenom, stTitreXml, stNomTalent, stPrenomTalent, stPrenomReal, stTitreRes;
            Personne oPersonne;
            RoleId oRoleId;
            bool isTalentOeuvre = false;
            int nbrTitreExist;
            List<decimal> listIdTalentsAffaireMG;
            string listTale = string.Empty, stNomReal = string.Empty;

            //'Attributes.getNamedItem
            if (film.DateMiseEnSalle == null)
            {
                bodyMailAllFilm.Append($"<b><font color='red'><br>-   {film.Titre} Attention la date de mise en salle est vide  </font></b> <font color='Black'>");
                return;
            }
            stDateSortie = film.DateMiseEnSalle;
            if (string.IsNullOrEmpty(film.Nationalite) == false)
            {
                stNationalite = film.Nationalite;
                if (stNationalite == "français")
                {
                    stNationalite = $"<font color='red'> ({stNationalite})";
                }
                else
                {
                    stNationalite = $"<font color='green'> ({stNationalite})";
                }
            }
            stTitreXml = film.Titre;
            stTitre = stTitreXml;
            sAnneeSortie = film.AnneeSortie;
            LoggerTech.InfoFormat($"traitement de film {stTitre} est en cours...");
            //'enlever les chiffre du titre
            stTitreRes = Regex.Replace(film.Titre, @"[\d-]", string.Empty);
            nbrTitreExist = _serviceOeuvre.TitreIsExist(film.Titre);
            //'pour ganger le temps d'exécution chercher déjà si le titre existe
            // Titre sans ses chiffres : seulement s'il reste un vrai titre en dehors des parenthèses
            // (ex. "1984 (version restaurée)" donnerait " (version restaurée)", qui faisait planter la recherche).
            if (nbrTitreExist == 0 && Regex.IsMatch(Regex.Replace(stTitreRes, @"\(.*?\)", string.Empty), @"\w"))
            {
                stTitre = stTitreRes;
                if (stTitre != "" && stTitre != "'")
                {
                    nbrTitreExist = _serviceOeuvre.TitreIsExist(stTitre);
                }
            }
            //'stNVisa = oFilm.getElementsByTagName("NVisa").Item(0).Text
            //'stRealisateur = oFilm.getElementsByTagName("Realisateur").Item(0).Text
            //'stDistributeur = oFilm.getElementsByTagName("Distributeur").Item(0).Text
            //'Set oIntervenant = oFilm.selectSingleNode("Intervenant")
            if (stTitreXml == "Fou d'amour")
            {
                stTitreXml = "Fou d'amour";
            }
            foreach (Intervenant intervenant in film.Intervenant)
            {
                oPersonne = intervenant.Personne;
                oRoleId = intervenant.RoleId;
                if (oRoleId.Id == "RO3")
                {
                    stPrenomReal = oPersonne.Prenom;
                    stNomReal = oPersonne.Nom;
                    stRealisateur = $"{oPersonne.Nom} { oPersonne.Prenom}, {oPersonne.Prenom} {oPersonne.Nom}";
                }
                //' comparer les talents s'il sont déjà attachés a l'oeuvre
                if (nbrTitreExist > 0)
                {
                    if (isTalentOeuvre == false)
                    {
                        stNomTalent = oPersonne.Nom;
                        stPrenomTalent = oPersonne.Prenom;
                        isTalentOeuvre = _serviceOeuvre.IsOeuvreByTitreAndTalentExist(stTitre, stNomTalent, stPrenomTalent);
                        if (isTalentOeuvre == false)
                        {
                            stNomTalent = oPersonne.Nom;
                            stPrenomTalent = oPersonne.Prenom;
                            isTalentOeuvre = _serviceOeuvre.IsOeuvreByTitreAndTalentExist(stTitre, stNomTalent, stPrenomTalent);
                        }
                    }
                }
            }
            bodyMailAllFilm.Append($"<b><font color='black'><br>-   {stTitreXml} </font></b> <font color='Indigo'>");
            if (stReal != "")
            {
                bodyMailAllFilm.Append($"<font color='Indigo'> de {stReal} </font>");
            }
            bodyMailAllFilm.Append($"<font color='Indigo'> sortie le </font><b><font color='black'>  {stDateSortie} </font></b> {stNationalite} </font>");
            nbrSortiesDeTousLesFilmsAnnoncees++;
            if (nbrTitreExist > 0)
            {
                bool isNotSur = false;
                //getOeuvreByTitreAndReal
                List<VMOeuvre> recListeDesOeuvres = _serviceOeuvre.GetOeuvreByTitreAndRealisateur(titre: stTitre, stRealisateur: stRealisateur, isTalentByOeuvre: isTalentOeuvre, nbrTitreExist: nbrTitreExist, Sur: true);
                isNotSur = recListeDesOeuvres.Count == 0;
                //getOeuvreByTitreAndRealisateurPasSur
                recListeDesOeuvres = _serviceOeuvre.GetOeuvreByTitreAndRealisateur(titre: stTitre, stRealisateur: stRealisateur, isTalentByOeuvre: isTalentOeuvre, nbrTitreExist: nbrTitreExist, Sur: false);
                VMAffaire vmAffaire;
                string strSQL;
                VMTalent vmTalent;
                using (EFDbContext _context = new EFDbContext())
                {
                    foreach (VMOeuvre vmOeuvre in recListeDesOeuvres)
                    {
                        strSQL = $"SELECT * FROM Affaire WHERE Oeuv_ID={vmOeuvre.OEUV_ID}";
                        vmAffaire = _context.Database.SqlQuery<VMAffaire>(strSQL.ToString()).ToList().FirstOrDefault();
                        if (vmAffaire == null)
                        {
                            continue;
                        }
                        #region process
                        //Resumee
                        vmAffaire.AFFA_RESUME = _context.Contrat
                            .FirstOrDefault(contrat => contrat.AFFA_ID == vmAffaire.AFFA_ID
                            && contrat.SOCI_CODE == vmAffaire.SOCI_CODE
                            && contrat.COTY_CODE == CST_Contrats.STI_TYPE_CONTRAT_RESUME)?.COTR_COMM;
                        if (vmAffaire.SOCI_CODE != "003")
                        {
                            if (vmOeuvre == recListeDesOeuvres.FirstOrDefault())
                            {
                                if (isNotSur == true)
                                {
                                    //Si ce n'est pas sur
                                    bodyMail.Append(" <b><font color='red'> ");
                                }
                                else
                                {
                                    if (vmAffaire.SOCI_CODE == "001")
                                    {
                                        bodyMail.Append(" <b><font color='blue'> ");
                                    }
                                    else
                                    {
                                        bodyMail.Append(" <b><font color='green'> ");
                                    }
                                }
                                if (isNotSur)
                                {
                                    bodyMail.Append($"<br>-  {stTitreXml} à vérifier manuellement</b> <font color='Indigo'> ");
                                }
                                else
                                {
                                    bodyMail.Append($"<br>-  {stTitreXml} </b> <font color='Indigo'> ");
                                    string strReal;

                                    if (stReal.Length > vmOeuvre.OEUV_REAL.Length)
                                    {
                                        strReal = stNomReal + " " + stNomReal;
                                    }
                                    else
                                    {
                                        strReal = vmOeuvre.OEUV_REAL;
                                    }
                                    if (strReal != "")
                                    {

                                        bodyMail.Append($"<font color='Indigo'> de {strReal}</font>");
                                    }
                                    bodyMail.Append($"<font color='Indigo'>.<br> sortie le </font><b><font color='black'>  {stDateSortie} </font></b> <font color='Indigo'> ");


                                    if (vmAffaire.AFFA_CONT_NOM != "")
                                    {
                                        bodyMail.Append($" produit par {vmAffaire.AFFA_CONT_NOM} </font> ");
                                    }
                                }
                            }
                            if (!isNotSur)
                            {
                                strSQL = $"select distinct affaire.Tale_ID from affaire inner join Talent on affaire.Tale_ID = Talent.Tale_ID where oeuv_id = '{vmOeuvre.OEUV_ID}' and acti_code in('CO','COM','VOF','DOU')";
                                listIdTalentsAffaireMG = _context.Database.SqlQuery<decimal>(strSQL.ToString()).ToList();
                                foreach (decimal talentId in listIdTalentsAffaireMG)
                                {
                                    vmTalent = _serviceTalent.GetTalent(talentId.GetDecimalValue(), false);
                                    nomprenom = vmTalent.TALE_PSEU_NOM + " " + vmTalent.TALE_PSEU_PREN;

                                    if (listTale.Contains(nomprenom) == false)
                                    {
                                        if (vmTalent.SOCI_CODE == "001")
                                        {
                                            listTale += $" <font color='blue'>{vmTalent.TALE_PSEU_NOM} {vmTalent.TALE_PSEU_PREN}, ";
                                        }
                                        if (vmTalent.SOCI_CODE == "002")
                                        {
                                            listTale += $" <font color='green'>{vmTalent.TALE_PSEU_NOM} {vmTalent.TALE_PSEU_PREN}, ";
                                        }
                                    }
                                }
                                _serviceOeuvre.MajOeuvreSortieCine(vmOeuvre, stDateSortie, stNVisa, sAnneeSortie, _context);
                            }
                            nbrSortiesDeFilmsAnnoncees++;
                        }
                        #endregion
                    }
                }
                if (listTale.Length > 2)
                {
                    listTale = listTale.Substring(0, listTale.Length - 2);
                }
                if (listTale != string.Empty)
                {
                    bodyMail.Append($" <font color='Indigo'> avec: {listTale} </font>");
                }
            }
        }
    }
}
