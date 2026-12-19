using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;

namespace Ngdm.App.Business.Erreurs
{
    /// <summary>
    /// Traduit une exception technique en message compréhensible pour l'utilisateur,
    /// attribue un numéro d'incident et journalise la trace complète (log4net).
    /// </summary>
    public static class ErreurUtilisateur
    {
        /// <summary>
        /// Journal de l'application (branché sur log4net dans Global.asax).
        /// À défaut, la trace part dans System.Diagnostics.Trace.
        /// </summary>
        public static Action<string, Exception> Journaliseur { get; set; }

        private static readonly Random _alea = new Random();
        private static readonly object _verrou = new object();

        public const string MessageInattendu =
            "Une erreur inattendue s'est produite : l'opération n'a pas pu aboutir. "
            + "Réessayez ; si le problème persiste, transmettez le numéro d'incident au support.";

        /// <summary>Numéro d'incident court et lisible : AAMMJJ-HHMMSS-XXX.</summary>
        public static string NouvelIncident()
        {
            int n;
            lock (_verrou) { n = _alea.Next(0x100, 0x1000); }
            return DateTime.Now.ToString("yyMMdd-HHmmss") + "-" + n.ToString("X3");
        }

        /// <summary>Journalise la trace complète et renvoie le numéro d'incident.</summary>
        public static string Journaliser(Exception exception, string userLogin, string url)
        {
            string incident = NouvelIncident();
            try
            {
                string entete = $"Incident {incident} | USER_GDM : {userLogin ?? "?"} | URL : {url ?? "?"}";
                if (Journaliseur != null)
                {
                    Journaliseur(entete, exception);
                }
                else
                {
                    System.Diagnostics.Trace.TraceError(entete + Environment.NewLine + exception);
                }
            }
            catch
            {
                // la journalisation ne doit jamais masquer l'erreur d'origine
            }
            return incident;
        }

        /// <summary>Message clair pour l'utilisateur (sans trace technique).</summary>
        public static string MessageClair(Exception exception)
        {
            if (exception == null)
            {
                return MessageInattendu;
            }
            // 1) cause technique reconnue (fichier ouvert, délai, doublon…), même enveloppée
            foreach (Exception ex in Chaine(exception))
            {
                string message = MessageConnu(ex);
                if (message != null)
                {
                    return message;
                }
            }
            // 2) message écrit volontairement pour l'utilisateur par l'application
            foreach (Exception ex in Chaine(exception))
            {
                if (EstMessageApplicatif(ex))
                {
                    return ex.Message;
                }
            }
            return MessageInattendu;
        }

        /// <summary>Résumé technique court (type + message de chaque niveau), pour le support.</summary>
        public static string ResumeTechnique(Exception exception, int longueurMax = 600)
        {
            if (exception == null)
            {
                return "";
            }
            string resume = string.Join(" | ", Chaine(exception).Select(e => e.GetType().Name + " : " + e.Message));
            return resume.Length > longueurMax ? resume.Substring(0, longueurMax) + "…" : resume;
        }

        private static IEnumerable<Exception> Chaine(Exception exception)
        {
            int garde = 0;
            for (Exception ex = exception; ex != null && garde < 20; ex = ex.InnerException, garde++)
            {
                AggregateException agg = ex as AggregateException;
                if (agg != null && agg.InnerExceptions.Count > 0)
                {
                    foreach (Exception inner in agg.Flatten().InnerExceptions)
                    {
                        foreach (Exception e in Chaine(inner))
                        {
                            yield return e;
                        }
                    }
                    yield break;
                }
                yield return ex;
            }
        }

        private static string MessageConnu(Exception ex)
        {
            if (ex is DbUpdateConcurrencyException)
            {
                return "Ces données ont été modifiées par quelqu'un d'autre pendant que vous les consultiez. "
                    + "Rechargez l'écran puis refaites votre modification.";
            }

            DbEntityValidationException validation = ex as DbEntityValidationException;
            if (validation != null)
            {
                List<string> erreurs = validation.EntityValidationErrors
                    .SelectMany(v => v.ValidationErrors)
                    .Select(v => v.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct()
                    .Take(5)
                    .ToList();
                return "Certaines données saisies ne sont pas valides"
                    + (erreurs.Count > 0 ? " : " + string.Join(" ; ", erreurs) : ".");
            }

            SqlException sql = ex as SqlException;
            if (sql != null)
            {
                return MessageSql(sql);
            }

            if (ex is TimeoutException)
            {
                return MessageDelai;
            }

            WebException web = ex as WebException;
            if (web != null)
            {
                if (web.Status == WebExceptionStatus.Timeout)
                {
                    return "Le service distant (signature, API…) a mis trop de temps à répondre. Réessayez dans quelques instants.";
                }
                if (web.Status == WebExceptionStatus.NameResolutionFailure || web.Status == WebExceptionStatus.ConnectFailure)
                {
                    return "Le service distant (signature, API…) est injoignable. Vérifiez la connexion Internet du serveur puis réessayez.";
                }
            }

            if (ex is UnauthorizedAccessException)
            {
                return "Accès refusé au fichier ou au dossier. Le compte du serveur n'a pas les droits nécessaires "
                    + "sur ce partage : prévenez votre administrateur.";
            }

            FileNotFoundException fichier = ex as FileNotFoundException;
            if (fichier != null)
            {
                string nom = string.IsNullOrEmpty(fichier.FileName) ? "" : " « " + Path.GetFileName(fichier.FileName) + " »";
                return "Le fichier" + nom + " est introuvable. Il a peut-être été déplacé, renommé ou supprimé.";
            }

            if (ex is DirectoryNotFoundException)
            {
                return "Le dossier demandé est introuvable. Vérifiez que le lecteur réseau est bien accessible.";
            }

            if (ex is PathTooLongException)
            {
                return "Le chemin du fichier est trop long. Raccourcissez le nom du fichier ou du dossier.";
            }

            IOException io = ex as IOException;
            if (io != null)
            {
                switch (io.HResult & 0xFFFF)
                {
                    case 32: // ERROR_SHARING_VIOLATION
                    case 33: // ERROR_LOCK_VIOLATION
                        return "Le fichier est déjà ouvert dans un autre programme (Word, Excel, Acrobat…). "
                            + "Fermez-le puis réessayez.";
                    case 39:  // ERROR_HANDLE_DISK_FULL
                    case 112: // ERROR_DISK_FULL
                        return "L'espace disque du serveur est plein. Prévenez votre administrateur.";
                    case 53:  // ERROR_BAD_NETPATH
                    case 64:  // ERROR_NETNAME_DELETED
                    case 67:  // ERROR_BAD_NET_NAME
                        return "Le dossier réseau est inaccessible pour le moment. Vérifiez le réseau puis réessayez.";
                    case 80:  // ERROR_FILE_EXISTS
                    case 183: // ERROR_ALREADY_EXISTS
                        return "Un fichier portant ce nom existe déjà.";
                }
            }

            return null;
        }

        private static bool EstMessageApplicatif(Exception ex)
        {
            if (string.IsNullOrWhiteSpace(ex.Message))
            {
                return false;
            }
            return ex.GetType() == typeof(Exception)
                || (ex.GetType() == typeof(InvalidOperationException)
                    && ex.Source != null && ex.Source.StartsWith("Ngdm", StringComparison.OrdinalIgnoreCase));
        }

        private const string MessageDelai =
            "Le serveur a mis trop de temps à répondre. Réessayez dans quelques instants ; "
            + "pour une recherche ou une édition, réduisez la période ou ajoutez des critères.";

        private static string MessageSql(SqlException sql)
        {
            switch (sql.Number)
            {
                case -2: // délai d'exécution dépassé
                    return MessageDelai;
                case 1205: // interblocage
                    return "Une autre personne modifiait les mêmes données au même moment. Réessayez.";
                case 2627: // clé primaire / contrainte unique
                case 2601: // index unique
                    return "Cet enregistrement existe déjà (doublon). Vérifiez le code ou le numéro saisi.";
                case 547: // contrainte de clé étrangère ou CHECK
                    if (sql.Message.IndexOf("DELETE", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return "Suppression impossible : cet élément est encore utilisé ailleurs "
                            + "(affaire, facture, échéance, document…). Supprimez ou modifiez d'abord ces éléments.";
                    }
                    return "Enregistrement impossible : une donnée liée est absente ou n'est pas autorisée.";
                case 515: // NULL interdit
                    return "Enregistrement impossible : un champ obligatoire n'est pas renseigné.";
                case 8152:  // chaîne tronquée
                case 2628:
                    return "Enregistrement impossible : un texte saisi est trop long pour ce champ.";
                case 8114: // conversion
                case 245:
                case 241:
                    return "Enregistrement impossible : une valeur saisie n'a pas le bon format (date, nombre…).";
                case 823:
                case 824:
                case 825:
                    return "Le serveur de base de données signale une erreur de lecture disque. Prévenez votre administrateur.";
                case 229:
                case 230:
                    return "Le compte de connexion à la base n'a pas les droits nécessaires. Prévenez votre administrateur.";
                case -1:
                case 2:
                case 53:
                case 233:
                case 4060:
                case 10053:
                case 10054:
                case 10060:
                case 18456:
                case 40:
                    return "La base de données est injoignable pour le moment. Réessayez dans quelques instants.";
            }
            return null;
        }
    }
}
