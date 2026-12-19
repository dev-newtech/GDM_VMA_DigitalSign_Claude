using Ngdm.App.Business.Erreurs;
using System;
using System.Configuration;
using System.Text;
using System.Web;

namespace Ngdm.App.Core.Mvc
{
    /// <summary>
    /// Construit l'affichage d'une erreur pour l'utilisateur : message clair, numéro d'incident
    /// et lien « Envoyer le détail au support » (adresse lue dans l'appSetting SupportEmail).
    /// </summary>
    public static class NeoErreurReponse
    {
        public const string CleIncident = "GdmIncident";
        public const string CleMessage = "GdmErreurMessage";
        public const string CleLienSupport = "GdmErreurLienSupport";

        public static string AdresseSupport
        {
            get
            {
                string adresse = ConfigurationManager.AppSettings["SupportEmail"];
                return string.IsNullOrWhiteSpace(adresse) ? null : adresse.Trim();
            }
        }

        /// <summary>Lien mailto prérempli, ou null si aucune adresse support n'est configurée.</summary>
        public static string LienSupport(string incident, string message, string resumeTechnique, string userLogin, string url)
        {
            string adresse = AdresseSupport;
            if (adresse == null)
            {
                return null;
            }
            StringBuilder corps = new StringBuilder();
            corps.AppendLine("Bonjour,");
            corps.AppendLine();
            corps.AppendLine("Une erreur s'est produite dans GDM.");
            corps.AppendLine();
            corps.AppendLine("N° d'incident : " + incident);
            corps.AppendLine("Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            corps.AppendLine("Utilisateur : " + (userLogin ?? "?"));
            corps.AppendLine("Écran / action : " + (url ?? "?"));
            corps.AppendLine("Message affiché : " + message);
            if (!string.IsNullOrEmpty(resumeTechnique))
            {
                corps.AppendLine("Détail technique : " + resumeTechnique);
            }
            corps.AppendLine();
            corps.AppendLine("Ce que je faisais : ");

            return "mailto:" + adresse
                + "?subject=" + Uri.EscapeDataString("GDM - incident " + incident)
                + "&body=" + Uri.EscapeDataString(corps.ToString());
        }

        /// <summary>
        /// Journalise l'exception et renvoie l'objet JSON standard { success, error, message, incident }.
        /// « error » est du HTML prêt à afficher (compatible avec les écrans qui affichent data.error).
        /// </summary>
        public static object Construire(Exception exception, HttpContextBase httpContext, string userLogin)
        {
            string url = httpContext?.Request?.RawUrl;
            string incident = ErreurUtilisateur.Journaliser(exception, userLogin, url);
            string message = ErreurUtilisateur.MessageClair(exception);
            string resume = ErreurUtilisateur.ResumeTechnique(exception);
            string lien = LienSupport(incident, message, resume, userLogin, url);

            if (httpContext != null)
            {
                httpContext.Items[CleIncident] = incident;
                httpContext.Items[CleMessage] = message;
                httpContext.Items[CleLienSupport] = lien;
            }

            string html = Html(message, incident, lien);
#if DEBUG
            html += "<pre class=\"gdm-erreur-technique\">" + HttpUtility.HtmlEncode(resume) + "</pre>";
#endif
            return new
            {
                success = false,
                error = html,
                message = message,
                incident = incident,
                support = lien
            };
        }

        public static string Html(string message, string incident, string lienSupport)
        {
            StringBuilder html = new StringBuilder();
            html.Append("<div class=\"gdm-erreur\" data-incident=\"").Append(HttpUtility.HtmlAttributeEncode(incident)).Append("\">");
            html.Append("<div class=\"gdm-erreur-message\">").Append(HttpUtility.HtmlEncode(message)).Append("</div>");
            html.Append("<div class=\"gdm-erreur-incident\">N° d'incident : <b>").Append(HttpUtility.HtmlEncode(incident)).Append("</b>");
            if (!string.IsNullOrEmpty(lienSupport))
            {
                html.Append(" &nbsp;<a class=\"gdm-erreur-support\" href=\"").Append(HttpUtility.HtmlAttributeEncode(lienSupport))
                    .Append("\"><i class=\"fa fa-envelope-o\"></i> Envoyer le détail au support</a>");
            }
            html.Append("</div></div>");
            return html.ToString();
        }
    }
}
