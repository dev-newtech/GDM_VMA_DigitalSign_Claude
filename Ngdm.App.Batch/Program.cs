using Ngdm.App.Batch.Banque;
using Ngdm.App.Batch.DiffusionTv;
using Ngdm.App.Batch.SyncCV;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Batch
{
    class Program
    {
        static void Main(string[] args)
        {

            if (args == null || args.Length == 0)
            {
                return;
            };

            string mode = args[0];
            if (string.IsNullOrEmpty(mode))
            {
                return;
            };

            string sociCode = args[1];
            if (string.IsNullOrEmpty(mode))
            {
                return;
            };

            DateTime? execDate = null;
            if (args.Length == 2)
            {
                execDate = DateTime.Now;
            }
            else if (args.Length >= 3 && mode != "IntegrationDiffusionTV")
            {
                string execDateArg = args[2];
                execDate = DateTime.Parse(execDateArg);
            }

            switch (mode)
            {
                case "DiffusionCHaineTV":
                    DiffusionTvMain diffusionTvMain = new DiffusionTvMain(sociCode);
                    var taskdiffusionTvMain = diffusionTvMain.ProcessAsync(execDate.Value);
                    taskdiffusionTvMain.Wait();
                    break;
                case "RelanceDiffusionTV":
                    // Relance depuis GDM Web (Compteurs > Relance diff. TV) : zip déjà traité (dossier Traités), fichiers générés
                    // dans Relances, résultat uniquement dans DIFFUSION_TV_TEMP (aucun compteur, aucune œuvre modifiés, pas de mail).
                    // Ngdm.App.Batch.exe RelanceDiffusionTV 002 2026-12-03 [code chaîne, toutes si absent] [Fin=2026-12-05]
                    // Fin=aaaa-mm-jj (« Date fin traitement ») : relance chaque date de l'intervalle, de la date de début à la date de fin
                    string relanceChaine = null;
                    DateTime relanceFin = execDate.Value.Date;
                    foreach (string option in args.Skip(3))
                    {
                        if (option.StartsWith("Fin=", StringComparison.OrdinalIgnoreCase))
                        {
                            relanceFin = DateTime.Parse(option.Substring("Fin=".Length)).Date;
                        }
                        else if (relanceChaine == null)
                        {
                            relanceChaine = option;
                        }
                    }
                    for (DateTime dateRelance = execDate.Value.Date; dateRelance <= relanceFin; dateRelance = dateRelance.AddDays(1))
                    {
                        DiffusionTvMain relanceDiffusionTv = new DiffusionTvMain(sociCode, relance: true, chaineFiltre: relanceChaine);
                        relanceDiffusionTv.ProcessAsync(dateRelance).Wait();
                    }
                    break;
                case "IntegrationDiffusionTV":
                    // Intégration de l'historique depuis GDM Web (Compteurs > Diff. TV, « Relancer le batch ») : tous les zips
                    // du dossier Traités, du plus récent au plus ancien, résultat dans DIFFUSION_TV (aucun comptage, pas de mail),
                    // reprise à la date interrompue. Ngdm.App.Batch.exe IntegrationDiffusionTV <société> [Recommencer]
                    // Options : Recommencer, Temp (table DIFFUSION_TV_TEMP, page Relance diff. TV), Chaine=<code> (une seule chaîne)
                    List<string> options = args.Skip(2).ToList();
                    string optionChaine = options.FirstOrDefault(o => o.StartsWith("Chaine=", StringComparison.OrdinalIgnoreCase));
                    DiffusionTvMain.IntegrerHistorique(sociCode,
                        options.Any(o => string.Equals(o, "Recommencer", StringComparison.OrdinalIgnoreCase)),
                        options.Any(o => string.Equals(o, "Temp", StringComparison.OrdinalIgnoreCase)),
                        optionChaine == null ? null : optionChaine.Substring("Chaine=".Length));
                    break;
                case "SortieCinema":
                    SortieCinemaMain sortieCinemaMain = new SortieCinemaMain(sociCode);
                    var taskSortieCinemaMain = sortieCinemaMain.ProcessAsync(execDate.Value);
                    taskSortieCinemaMain.Wait();
                    break;
                case "ImportBanque":
                    ImportBanqueMain importBanqueMain = new ImportBanqueMain(sociCode);
                    importBanqueMain.Process(execDate.Value);
                    break;
                case "AccueilSortieCine":
                    // Prépare uniquement la page d'accueil GDM Web à partir de la liste déjà produite par
                    // "SortieCinema" (pas de FTP, pas de mail, pas d'écriture en base). Utile pour tester
                    // ou relancer : Ngdm.App.Batch.exe AccueilSortieCine 002 [date]
                    PreparerAccueilSortieCine(execDate.Value);
                    break;
                case "SynchCvAll":
                    SynchCvAllMain synchCvAllMain = new SynchCvAllMain(sociCode);
                    var task = synchCvAllMain.Process(execDate.Value);
                    task.Wait();
                    Console.WriteLine("SynchCvAll finished.");
                    break;
                default:
                    Console.WriteLine("Invalid Ngdm.App.Batch arguments.");
                    break;
            }
        }

        private static void PreparerAccueilSortieCine(DateTime execDate)
        {
            // Même dossier que celui où le batch SortieCinema écrit sa liste
            string dossierDate = Path.Combine(ConfigTools.GetSetting("TmpPathHtml"), "SortieCine", execDate.ToString("yyyyMMdd"));
            Console.WriteLine($"Dossier : {dossierDate}");
            if (!File.Exists(Path.Combine(dossierDate, ServiceSortieCineAccueil.NomFichierListe)))
            {
                Console.WriteLine($"Fichier {ServiceSortieCineAccueil.NomFichierListe} introuvable dans ce dossier : rien à préparer.");
                return;
            }

            // Affiches : API Cinéma (api-cinema.com), clé dans le paramètre ApiCinemaKey (vide = pas d'affiches)
            string cleApiCinema = ConfigTools.GetSetting("ApiCinemaKey");
            List<VMSortieCineAccueil> films = new ServiceSortieCineAccueil().PreparerAccueil(dossierDate, cleApiCinema, Console.WriteLine);
            foreach (VMSortieCineAccueil film in films)
            {
                string talents = string.Join(", ", film.Talents.Select(t => $"{t.Nom} ({t.SociCode})"));
                Console.WriteLine($"- {film.Titre} | sortie {film.DateSortie?.ToString("dd/MM/yyyy") ?? film.DateSortieTexte} | affiche : {film.AfficheFichier ?? "non trouvée"} | {talents}");
            }
            Console.WriteLine($"{films.Count} film(s) préparé(s) dans {ServiceSortieCineAccueil.NomFichierAccueil}.");
        }
    }
}
