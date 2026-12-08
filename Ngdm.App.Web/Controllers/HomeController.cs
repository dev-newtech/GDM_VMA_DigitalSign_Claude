using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Core.Menus;
using Ngdm.App.Core.Mvc;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Controllers
{
    public class HomeController : NeoController
    {
        // Affiches déposées à la main, prioritaires sur celles du batch : <titre-sans-accents>.jpg
        private const string DossierAffichesManuelles = "~/Images/Affiches/";
        private static readonly string[] ExtensionsAffiche = { ".jpg", ".jpeg", ".png", ".webp" };

        /// <summary>
        /// Page d'accueil après connexion : films de la dernière liste "Sortie ciné" préparée à la fin du batch
        /// (TmpPathHtmlSortieCine\AAAAMMJJ), limités à la société connectée, avec leurs affiches.
        /// </summary>
        public ActionResult Index()
        {
            // Par défaut, les affiches ne s'affichent que le mercredi à partir de 13h (heure du serveur).
            // Option « Affichage permanent » : choix de l'opérateur retenu dans un cookie de son navigateur.
            string nomCookie = NomCookieAffichesPermanentes();
            HttpCookie cookie = Request.Cookies[nomCookie];
            ViewBag.AffichesNomCookie = nomCookie;
            ViewBag.AffichesPermanentes = cookie != null && cookie.Value == "1";
            ViewBag.AffichesMercredi = EstMercrediApresMidi(DateTime.Now);

            VMSortiesCineAccueil liste = new VMSortiesCineAccueil();
            try
            {
                string dossierDate;
                liste = new ServiceSortieCineAccueil().LireDerniereListe(DossierSortiesCine(), DateTime.Today, out dossierDate);
                liste.Films = ServiceSortieCineAccueil.FiltrerSociete(liste.Films, CurrentUser?.UserSocieteLoginCode);

                foreach (VMSortieCineAccueil film in liste.Films)
                {
                    film.AfficheUrl = TrouverAfficheManuelle(film.Titre);
                    if (film.AfficheUrl == null && !string.IsNullOrEmpty(film.AfficheFichier) && liste.DateListe.HasValue)
                    {
                        film.AfficheUrl = Url.Action("Affiche", "Home", new { area = "", dossier = liste.DateListe.Value.ToString("yyyyMMdd"), fichier = film.AfficheFichier });
                    }
                }
            }
            catch (Exception ex)
            {
                // La page d'accueil ne doit jamais bloquer l'utilisateur après sa connexion.
                Trace.TraceError("Accueil - sorties cinéma : " + ex);
                ViewBag.SortiesErreur = true;
            }
            return View(liste);
        }

        /// <summary>
        /// Renvoie une affiche téléchargée par le batch : TmpPathHtmlSortieCine\AAAAMMJJ\Affiches\fichier.
        /// Les deux paramètres sont contrôlés pour qu'on ne puisse lire aucun autre fichier du serveur.
        /// </summary>
        public ActionResult Affiche(string dossier, string fichier)
        {
            if (dossier == null || fichier == null
                || !Regex.IsMatch(dossier, @"^\d{8}$")
                || !Regex.IsMatch(fichier, @"^[a-z0-9-]+\.(jpg|jpeg|png|webp)$"))
            {
                return HttpNotFound();
            }
            string chemin = Path.Combine(DossierSortiesCine() ?? string.Empty, dossier, ServiceSortieCineAccueil.NomDossierAffiches, fichier);
            if (!System.IO.File.Exists(chemin))
            {
                return HttpNotFound();
            }
            Response.Cache.SetCacheability(HttpCacheability.Private);
            Response.Cache.SetMaxAge(TimeSpan.FromDays(7));
            return File(chemin, MimeMapping.GetMimeMapping(fichier));
        }

        [AllowAnonymous]
        public ActionResult About()
        {
            return View();
        }
        [AllowAnonymous]
        public ActionResult Contact()
        {
            return View();
        }

        /// <summary>Mercredi, de 13h à minuit : jour des sorties de films.</summary>
        private static bool EstMercrediApresMidi(DateTime maintenant)
        {
            return maintenant.DayOfWeek == DayOfWeek.Wednesday && maintenant.Hour >= 13;
        }

        /// <summary>Nom du cookie « affichage permanent », propre à l'opérateur connecté (plusieurs opérateurs peuvent partager un poste).</summary>
        private string NomCookieAffichesPermanentes()
        {
            string operateur = Regex.Replace(CurrentUser?.UserLogin ?? string.Empty, "[^A-Za-z0-9]", string.Empty);
            return "GdmAffichesCinePermanent_" + operateur;
        }

        private static string DossierSortiesCine()
        {
            return ConfigurationManager.AppSettings["TmpPathHtmlSortieCine"];
        }

        /// <summary>Affiche déposée dans ~/Images/Affiches, cherchée par titre (avec puis sans la partie entre parenthèses).</summary>
        private string TrouverAfficheManuelle(string titre)
        {
            titre = titre ?? string.Empty;
            List<string> noms = new List<string>
            {
                ServiceSortieCineAccueil.NomFichierAffiche(titre),
                ServiceSortieCineAccueil.NomFichierAffiche(Regex.Replace(titre, @"\(.*?\)", string.Empty))
            };
            foreach (string nom in noms.Distinct())
            {
                foreach (string extension in ExtensionsAffiche)
                {
                    string cheminVirtuel = DossierAffichesManuelles + nom + extension;
                    if (System.IO.File.Exists(Server.MapPath(cheminVirtuel)))
                    {
                        return Url.Content(cheminVirtuel);
                    }
                }
            }
            return null;
        }
    }
}
