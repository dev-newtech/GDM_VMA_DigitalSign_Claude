using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml.Serialization;

namespace Ngdm.App.Business.Oeuvres
{
    /// <summary>
    /// Sorties cinéma de la page d'accueil.
    /// 1) À la fin du batch "SortieCinema" (chaque mercredi) : PreparerAccueil lit le fichier
    ///    &lt;dossier daté&gt;\GDMWeb_ListSortieCine.html, télécharge les affiches dans &lt;dossier daté&gt;\Affiches
    ///    et enregistre la liste prête à afficher dans &lt;dossier daté&gt;\GDMWeb_AccueilSortieCine.xml.
    /// 2) Sur le site : LireDerniereListe lit ce fichier XML du dernier dossier daté.
    /// </summary>
    public class ServiceSortieCineAccueil
    {
        public const string NomFichierListe = "GDMWeb_ListSortieCine.html";
        public const string NomFichierAccueil = "GDMWeb_AccueilSortieCine.xml";
        public const string NomDossierAffiches = "Affiches";
        private const string MarqueAVerifier = "à vérifier manuellement";
        private static readonly string[] FormatsDate = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "dd/MM/yy", "dd-MM-yyyy" };

        /// <summary>
        /// Appelé à la fin du batch : prépare la liste et les affiches de la page d'accueil.
        /// Les affiches sont cherchées sur API Cinéma (api-cinema.com) avec la clé cleApiCinema ;
        /// sans clé, la liste est préparée sans affiche. journal reçoit le compte rendu film par film.
        /// Renvoie les films préparés (liste vide si le batch n'a pas produit de liste).
        /// </summary>
        public List<VMSortieCineAccueil> PreparerAccueil(string dossierDate, string cleApiCinema, Action<string> journal = null, int delaiRequeteMs = 15000)
        {
            string fichierListe = Path.Combine(dossierDate, NomFichierListe);
            if (!File.Exists(fichierListe))
            {
                return new List<VMSortieCineAccueil>();
            }

            Action<string> ecrire = journal ?? (m => { });
            List<VMSortieCineAccueil> films = SansFilmsAVerifier(ParserListe(File.ReadAllText(fichierListe, Encoding.UTF8)), ecrire);
            string dossierAffiches = Path.Combine(dossierDate, NomDossierAffiches);
            bool rechercherAffiches = !string.IsNullOrWhiteSpace(cleApiCinema);
            if (!rechercherAffiches)
            {
                ecrire("Affiches : aucune clé API Cinéma (paramètre ApiCinemaKey), recherche des affiches désactivée.");
            }
            if (rechercherAffiches && films.Count > 0)
            {
                Directory.CreateDirectory(dossierAffiches);
                RechercheAfficheApiCinema recherche = new RechercheAfficheApiCinema(cleApiCinema.Trim(), delaiRequeteMs);
                foreach (VMSortieCineAccueil film in films)
                {
                    string erreur;
                    string url = recherche.ChercherUrlAffiche(film.Titre, film.DateSortie?.Year, out erreur);
                    if (url == null)
                    {
                        ecrire($"Affiche « {film.Titre} » : {erreur}");
                        if (recherche.Interrompue)
                        {
                            ecrire("Affiches : recherche interrompue pour les films suivants.");
                            break;
                        }
                        continue;
                    }
                    string extension = Path.GetExtension(new Uri(url).AbsolutePath);
                    if (string.IsNullOrEmpty(extension) || extension.Length > 5)
                    {
                        extension = ".jpg";
                    }
                    string nomFichier = NomFichierAffiche(film.Titre) + extension.ToLowerInvariant();
                    if (RechercheAfficheApiCinema.TelechargerImage(url, Path.Combine(dossierAffiches, nomFichier), delaiRequeteMs, out erreur))
                    {
                        film.AfficheFichier = nomFichier;
                        ecrire($"Affiche « {film.Titre} » : téléchargée ({nomFichier}).");
                    }
                    else
                    {
                        ecrire($"Affiche « {film.Titre} » : trouvée ({url}) mais non téléchargée : {erreur}");
                    }
                }
            }

            XmlSerializer serialiseur = new XmlSerializer(typeof(List<VMSortieCineAccueil>));
            using (StreamWriter ecrivain = new StreamWriter(Path.Combine(dossierDate, NomFichierAccueil), false, Encoding.UTF8))
            {
                serialiseur.Serialize(ecrivain, films);
            }
            return films;
        }

        /// <summary>
        /// Lit la liste du jour (dossier AAAAMMJJ du jour) ou, à défaut, celle du dernier dossier
        /// daté antérieur (le batch ne tourne que le mercredi). Utilise la liste préparée par le batch ;
        /// si elle n'existe pas encore, lit directement GDMWeb_ListSortieCine.html (sans affiches).
        /// </summary>
        public VMSortiesCineAccueil LireDerniereListe(string dossierRacine, DateTime aujourdhui, out string dossierDate)
        {
            dossierDate = null;
            VMSortiesCineAccueil resultat = new VMSortiesCineAccueil { DossierRacine = dossierRacine };
            if (string.IsNullOrEmpty(dossierRacine) || !Directory.Exists(dossierRacine))
            {
                // Directory.Exists renvoie aussi faux si le compte du site n'a pas le droit de lire le dossier.
                resultat.DossierRacineIntrouvable = true;
                return resultat;
            }

            DateTime? dateRetenue = null;
            foreach (string dossier in Directory.GetDirectories(dossierRacine))
            {
                DateTime dateDossier;
                if (DateTime.TryParseExact(Path.GetFileName(dossier), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateDossier)
                    && dateDossier <= aujourdhui.Date
                    && (dateRetenue == null || dateDossier > dateRetenue.Value))
                {
                    dateRetenue = dateDossier;
                    dossierDate = dossier;
                }
            }
            if (dossierDate == null)
            {
                return resultat;
            }

            resultat.DateListe = dateRetenue;
            string fichierAccueil = Path.Combine(dossierDate, NomFichierAccueil);
            if (File.Exists(fichierAccueil))
            {
                XmlSerializer serialiseur = new XmlSerializer(typeof(List<VMSortieCineAccueil>));
                using (StreamReader lecteur = new StreamReader(fichierAccueil, Encoding.UTF8))
                {
                    // Une liste préparée avant ce changement peut encore contenir des films « à vérifier ».
                    resultat.Films = SansFilmsAVerifier((List<VMSortieCineAccueil>)serialiseur.Deserialize(lecteur));
                }
                return resultat;
            }

            string fichierListe = Path.Combine(dossierDate, NomFichierListe);
            if (!File.Exists(fichierListe))
            {
                // Le batch a tourné mais aucun film ne concernait nos talents cette semaine.
                resultat.FichierAbsent = true;
                return resultat;
            }
            resultat.Films = SansFilmsAVerifier(ParserListe(File.ReadAllText(fichierListe, Encoding.UTF8)));
            return resultat;
        }

        /// <summary>
        /// Retire les films que le batch n'a pas pu rapprocher avec certitude (« à vérifier manuellement ») :
        /// ils ne sont pas affichés sur la page d'accueil (ils restent dans le mail du batch).
        /// </summary>
        public static List<VMSortieCineAccueil> SansFilmsAVerifier(List<VMSortieCineAccueil> films, Action<string> journal = null)
        {
            List<VMSortieCineAccueil> resultat = new List<VMSortieCineAccueil>();
            foreach (VMSortieCineAccueil film in films ?? new List<VMSortieCineAccueil>())
            {
                if (film.AVerifier)
                {
                    journal?.Invoke($"« {film.Titre} » : film à vérifier manuellement, non affiché sur l'accueil.");
                    continue;
                }
                resultat.Add(film);
            }
            return resultat;
        }

        /// <summary>"Mariage au goût d'orange" -> "mariage-au-gout-d-orange"</summary>
        public static string NomFichierAffiche(string titre)
        {
            string decompose = (titre ?? string.Empty).ToLowerInvariant().Normalize(NormalizationForm.FormD);
            StringBuilder sansAccents = new StringBuilder();
            foreach (char c in decompose)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sansAccents.Append(c);
                }
            }
            string nom = Regex.Replace(sansAccents.ToString(), "[^a-z0-9]+", "-").Trim('-');
            return nom.Length == 0 ? "film" : nom;
        }

        /// <summary>
        /// Extrait les films du HTML généré par SortieCinemaMain.AddFilm. Chaque film y est écrit ainsi :
        /// "&lt;br&gt;-  Titre &lt;/b&gt; ... de Réalisateur ... .&lt;br&gt; sortie le ... JJ/MM/AAAA ... produit par X ... avec: A, B".
        /// </summary>
        public List<VMSortieCineAccueil> ParserListe(string html)
        {
            List<VMSortieCineAccueil> films = new List<VMSortieCineAccueil>();
            if (string.IsNullOrEmpty(html))
            {
                return films;
            }

            // Chaque film commence par "<br>-" ; le "<br> sortie le" interne n'est pas suivi d'un tiret.
            string[] morceaux = Regex.Split(html, @"<br\s*/?>\s*-", RegexOptions.IgnoreCase);
            for (int i = 1; i < morceaux.Length; i++)
            {
                string morceau = morceaux[i];
                int finTitre = morceau.IndexOf("</b>", StringComparison.OrdinalIgnoreCase);
                if (finTitre < 0)
                {
                    continue;
                }

                VMSortieCineAccueil film = new VMSortieCineAccueil();
                string titre = Texte(morceau.Substring(0, finTitre));
                if (titre.EndsWith(MarqueAVerifier, StringComparison.OrdinalIgnoreCase))
                {
                    film.AVerifier = true;
                    titre = titre.Substring(0, titre.Length - MarqueAVerifier.Length).Trim();
                }
                if (titre.Length == 0)
                {
                    continue;
                }
                film.Titre = titre;

                string reste = Texte(morceau.Substring(finTitre + 4));
                Match details = Regex.Match(reste,
                    @"^\s*(?:de\s+(?<real>.*?)\s*\.?\s*)?sortie le\s+(?<date>\S+)\s*(?:produit par\s+(?<prod>.*?)\s*)?(?:avec\s*:\s*(?<talents>.*))?$",
                    RegexOptions.IgnoreCase | RegexOptions.Singleline);
                if (details.Success)
                {
                    film.Realisateur = NullSiVide(details.Groups["real"].Value.Trim().TrimEnd('.').Trim());
                    film.Producteur = NullSiVide(details.Groups["prod"].Value.Trim());
                    string dateTexte = details.Groups["date"].Value.Trim().TrimEnd('.');
                    DateTime dateSortie;
                    if (DateTime.TryParseExact(dateTexte, FormatsDate, CultureInfo.GetCultureInfo("fr-FR"), DateTimeStyles.None, out dateSortie))
                    {
                        film.DateSortie = dateSortie;
                    }
                    else
                    {
                        film.DateSortieTexte = NullSiVide(dateTexte);
                    }
                }

                // Société du film : couleur du titre, écrite par le batch juste avant "<br>-"
                // (bleu = 001 Artmedia, vert = 002 VMA, rouge = rapprochement à vérifier).
                Match couleurTitre = Regex.Match(morceaux[i - 1], @"<font color='(?<c>\w+)'>", RegexOptions.IgnoreCase | RegexOptions.RightToLeft);
                film.SociCode = couleurTitre.Success ? SocieteDeCouleur(couleurTitre.Groups["c"].Value) : null;

                // Talents : après "avec:", chaque nom est précédé de <font color='blue'> (001) ou 'green' (002).
                int debutTalents = morceau.IndexOf("avec:", StringComparison.OrdinalIgnoreCase);
                if (debutTalents >= 0)
                {
                    foreach (Match talent in Regex.Matches(morceau.Substring(debutTalents), @"<font color='(?<c>\w+)'>(?<nom>[^<]*)", RegexOptions.IgnoreCase))
                    {
                        string nom = WebUtility.HtmlDecode(talent.Groups["nom"].Value).Trim().TrimEnd(',').Trim();
                        string societe = SocieteDeCouleur(talent.Groups["c"].Value);
                        if (nom.Length > 0 && societe != null && !film.Talents.Any(t => t.Nom == nom))
                        {
                            film.Talents.Add(new VMSortieCineTalent { Nom = nom, SociCode = societe });
                        }
                    }
                }
                // Un même film peut figurer plusieurs fois dans la liste : on le garde une seule fois
                // (même titre et même date de sortie) en réunissant ses talents.
                VMSortieCineAccueil dejaVu = films.FirstOrDefault(f =>
                    string.Equals(f.Titre, film.Titre, StringComparison.OrdinalIgnoreCase)
                    && f.DateSortie == film.DateSortie
                    && f.DateSortieTexte == film.DateSortieTexte);
                if (dejaVu == null)
                {
                    films.Add(film);
                }
                else
                {
                    foreach (VMSortieCineTalent talent in film.Talents.Where(t => !dejaVu.Talents.Any(d => d.Nom == t.Nom)))
                    {
                        dejaVu.Talents.Add(talent);
                    }
                    dejaVu.Realisateur = dejaVu.Realisateur ?? film.Realisateur;
                    dejaVu.Producteur = dejaVu.Producteur ?? film.Producteur;
                    dejaVu.SociCode = dejaVu.SociCode ?? film.SociCode;
                    dejaVu.AVerifier = dejaVu.AVerifier && film.AVerifier;
                }
            }
            return films;
        }

        /// <summary>
        /// Films de la liste qui concernent une société, et seulement les talents de cette société.
        /// Un film avec des talents est gardé si l'un d'eux appartient à la société. Sans talent, on se fie à la
        /// couleur du titre (société de la première affaire) ; un film sans société connue est gardé.
        /// </summary>
        public static List<VMSortieCineAccueil> FiltrerSociete(List<VMSortieCineAccueil> films, string sociCode)
        {
            List<VMSortieCineAccueil> resultat = new List<VMSortieCineAccueil>();
            foreach (VMSortieCineAccueil film in films ?? new List<VMSortieCineAccueil>())
            {
                bool concerne = film.Talents.Count > 0
                    ? film.Talents.Any(t => t.SociCode == sociCode)
                    : film.SociCode == null || film.SociCode == sociCode;
                if (concerne)
                {
                    film.Talents = film.Talents.Where(t => t.SociCode == sociCode).ToList();
                    resultat.Add(film);
                }
            }
            return resultat;
        }

        /// <summary>Couleurs utilisées par SortieCinemaMain.AddFilm pour chaque société.</summary>
        private static string SocieteDeCouleur(string couleur)
        {
            switch ((couleur ?? string.Empty).ToLowerInvariant())
            {
                case "blue": return "001";
                case "green": return "002";
                default: return null;
            }
        }

        /// <summary>Texte lisible d'un fragment HTML : balises retirées, entités décodées, espaces réduits.</summary>
        private static string Texte(string html)
        {
            string sansBalises = Regex.Replace(html, "<[^>]*>", " ");
            string decode = WebUtility.HtmlDecode(sansBalises);
            return Regex.Replace(decode, @"\s+", " ").Trim();
        }

        private static string NullSiVide(string valeur)
        {
            return string.IsNullOrWhiteSpace(valeur) ? null : valeur;
        }
    }

    /// <summary>
    /// Recherche de l'affiche d'un film avec API Cinéma (https://api-cinema.com), parmi les films
    /// programmés dans les cinémas français. Clé d'API envoyée dans l'en-tête Authorization.
    /// Forfait gratuit : 100 requêtes par semaine, usage non commercial (forfait Starter pour la production).
    /// </summary>
    public class RechercheAfficheApiCinema
    {
        private const string UrlFilms = "https://api.api-cinema.com/v1/movies";
        private readonly string _cle;
        private readonly int _delaiMs;
        private DateTime _derniereRequete = DateTime.MinValue;

        public RechercheAfficheApiCinema(string cle, int delaiMs)
        {
            _cle = cle;
            _delaiMs = delaiMs;
        }

        /// <summary>Vrai quand l'API refuse la clé ou le quota est épuisé : inutile d'interroger pour les films suivants.</summary>
        public bool Interrompue { get; private set; }

        /// <summary>Renvoie l'adresse de l'affiche du film, ou null avec la raison dans erreur.</summary>
        public string ChercherUrlAffiche(string titre, int? anneeSortie, out string erreur)
        {
            erreur = null;
            string recherche = Regex.Replace(titre ?? string.Empty, @"\(.*?\)", string.Empty).Trim();
            if (recherche.Length == 0)
            {
                erreur = "titre vide.";
                return null;
            }

            string json = Interroger($"{UrlFilms}?q={Uri.EscapeDataString(recherche)}&country=FR&limit=20", out erreur);
            if (json == null)
            {
                return null;
            }

            List<FilmApiCinema> films;
            try
            {
                ReponseFilmsApiCinema reponse = new JavaScriptSerializer().Deserialize<ReponseFilmsApiCinema>(json);
                films = (reponse?.data ?? new List<FilmApiCinema>()).Where(f => !string.IsNullOrWhiteSpace(f.posterUrl)).ToList();
            }
            catch (Exception ex)
            {
                erreur = $"réponse API Cinéma illisible ({ex.Message}).";
                return null;
            }
            if (films.Count == 0)
            {
                erreur = $"aucun film avec affiche trouvé sur API Cinéma pour « {recherche} ».";
                return null;
            }

            // Plusieurs films peuvent contenir le texte cherché : on préfère le titre identique, puis l'année de sortie.
            string cible = Normaliser(recherche);
            FilmApiCinema choisi = films
                .OrderByDescending(f => Normaliser(f.title) == cible || Normaliser(f.rawTitle) == cible)
                .ThenByDescending(f => anneeSortie.HasValue && f.year == anneeSortie.Value)
                .First();
            return choisi.posterUrl;
        }

        /// <summary>Télécharge une image vers un fichier local. Renvoie vrai si le fichier a été écrit.</summary>
        public static bool TelechargerImage(string url, string fichierDestination, int delaiMs, out string erreur)
        {
            erreur = null;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest requete = (HttpWebRequest)WebRequest.Create(url);
                requete.UserAgent = "GDM Web";
                requete.Timeout = delaiMs;
                requete.ReadWriteTimeout = delaiMs;
                using (HttpWebResponse reponse = (HttpWebResponse)requete.GetResponse())
                {
                    if (reponse.ContentType == null || !reponse.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                    {
                        erreur = $"le contenu reçu n'est pas une image ({reponse.ContentType}).";
                        return false;
                    }
                    using (Stream source = reponse.GetResponseStream())
                    using (FileStream destination = new FileStream(fichierDestination, FileMode.Create, FileAccess.Write))
                    {
                        source.CopyTo(destination);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                erreur = ex.Message;
                return false;
            }
        }

        private string Interroger(string url, out string erreur)
        {
            erreur = null;
            // Forfait gratuit : 60 requêtes par minute ; une requête par seconde au plus.
            TimeSpan ecart = DateTime.Now - _derniereRequete;
            if (ecart < TimeSpan.FromSeconds(1))
            {
                Thread.Sleep(TimeSpan.FromSeconds(1) - ecart);
            }
            _derniereRequete = DateTime.Now;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest requete = (HttpWebRequest)WebRequest.Create(url);
                requete.Headers[HttpRequestHeader.Authorization] = "Bearer " + _cle;
                requete.Accept = "application/json";
                requete.UserAgent = "GDM Web";
                requete.Timeout = _delaiMs;
                requete.ReadWriteTimeout = _delaiMs;
                requete.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                using (HttpWebResponse reponse = (HttpWebResponse)requete.GetResponse())
                using (StreamReader lecteur = new StreamReader(reponse.GetResponseStream(), Encoding.UTF8))
                {
                    return lecteur.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                HttpWebResponse reponseErreur = ex.Response as HttpWebResponse;
                if (reponseErreur == null)
                {
                    erreur = $"API Cinéma injoignable : {ex.Message}";
                    return null;
                }
                int code = (int)reponseErreur.StatusCode;
                string detail = string.Empty;
                try
                {
                    using (StreamReader lecteur = new StreamReader(reponseErreur.GetResponseStream(), Encoding.UTF8))
                    {
                        detail = lecteur.ReadToEnd();
                    }
                }
                catch (Exception)
                {
                    // corps d'erreur illisible : le code HTTP suffit
                }
                if (detail.Length > 300)
                {
                    detail = detail.Substring(0, 300);
                }
                if (code == 401 || code == 403)
                {
                    Interrompue = true;
                    erreur = $"clé API Cinéma refusée (HTTP {code}) : vérifiez le paramètre ApiCinemaKey. {detail}";
                }
                else if (code == 429)
                {
                    Interrompue = detail.Contains("weekly_quota_exceeded");
                    erreur = $"limite de requêtes API Cinéma atteinte (HTTP 429). {detail}";
                }
                else
                {
                    erreur = $"erreur API Cinéma (HTTP {code}). {detail}";
                }
                return null;
            }
            catch (Exception ex)
            {
                erreur = $"API Cinéma injoignable : {ex.Message}";
                return null;
            }
        }

        /// <summary>Minuscules, sans accents ni ponctuation, sans article initial (même règle que la recherche de l'API).</summary>
        private static string Normaliser(string titre)
        {
            if (string.IsNullOrWhiteSpace(titre))
            {
                return string.Empty;
            }
            string decompose = titre.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in decompose)
            {
                UnicodeCategory categorie = CharUnicodeInfo.GetUnicodeCategory(c);
                if (categorie == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }
                sb.Append(char.IsLetterOrDigit(c) ? c : ' ');
            }
            string resultat = Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
            return Regex.Replace(resultat, @"^(le|la|les|l|un|une|des|the|a|an) ", string.Empty);
        }

        public class ReponseFilmsApiCinema
        {
            public List<FilmApiCinema> data { get; set; }
        }

        public class FilmApiCinema
        {
            public string title { get; set; }
            public string rawTitle { get; set; }
            public int? year { get; set; }
            public string posterUrl { get; set; }
        }
    }
}
