using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Ngdm.App.Extensions
{
    public enum NeoButtonActions
    {
        ListeAll, // sst 04/2018 liste init
        Visualiser,
        Filtrer,
        VisualiserPopup,
        VisualiserContrat,
        Ajouter,
        AjouterMandat,
        AjouterAvenant,
        Modifier,
        Enregistrer,
        Supprimer,
        SupprimerDefinitif,
        ModifAgentCle,
        Liste,
        SelectRow,
        Annuler,
        Fermer,
        Confirmer,
        Archiver,
        ArchiverActeNot,
        VisualiserActeNot,
        SupprimerActeNot,
        Valider,
        Invalider,
        Terminer,
        Ok,
        OkSearch,
        SelectDataItem,
        Oui,
        Non,
        Copier,
        PwdGenerer,
        ParcoursProf,
        Transfert,
        TransfertCV,
        VoirContrat,
        VoirClauses,
        ModifierContractant,
        MuterContractant,
        ModifierTitre,
        MuterTitre,
        SupprimerHistoTitre,
        ModifierAgents,
        MuterAgents,
        OpenUrl,
        GenererMotCle,
        Consignes,
        Imprimer,
        Monter,
        Descendre,
        ArchiveNumerique,
        plus,
        ModifierFacturer,
        RepriseIdentifiantAffaire,
        VersLesCompteurs,
        AjouterUnCompte,
        TrtDiffusionTv,
        ListeDesComptes,
        Lettre,
        DateAppel,
        DetailDeLaClause,
        Decompte,
        Cumuls,
        Echeance,
        Echeance_Menu, // Une action qui se termine par _Menu va 
        // voir un buton  spécial (split-button)
        //http://docs.telerik.com/kendo-ui/controls/navigation/menu/how-to/creating-split-button
        Classer,

        // facture
        FactDemandeFacturation,
        FactNDA,
        FactReprise,
        FactImpression,
        FactDuplicata,
        FactRevision,
        //compta
        Mail,
        Contrepasser,
        // Btn oaction export Excel
        ExportExcel,
        voirLeContenuDeLaBoite,
        ListeDossier,
        Reprise,
        Documents,
        Etiquette,
        VisualiserDossier,
        ConfigScan,
        Numeriser,
        OutilAffaire_Menu,
        Comptabiliser,
        InclureTous,
        InclureCHA,
        InclureCHV,
        Exclure,
        GererLesCompteurs,
        Uploader,
        Cindoc,
        ImportCindoc,
        VoirLaSource,
        ImprimerContratResultat,
        EffacerLesFiltres,
        SelectModeleContrat,
        SelectNext,
        SelectPrevious,
        InfoTalent_Menu,
        //Talent CV
        SynchroniserCVWeb,
        VisualiserPdf,
        MoveTop,
        MoveBottom,
        //Doublons
        VisualiserDoublons,
        FermerDoublons,
        Telecharger
    }

    public enum NeoButtonSubMenu
    {
        CreerEcheance,
        AnnulerEcheance,
        FicheComptable,
        FicheAffaire,
        EditionGlobaleEch,
        FicheAffaireTalentSociete,
        ParcoursProfessionnel,
        RenseignementComplementaire,
    }

    internal partial class NeoButtonUtils
    {
        /// <summary>
        /// Donne la liste des sous-menu d'un button menu
        /// Exmple : Ecran décompte sous meu "créer échéance" et "annuler échéance"
        /// sous le bouton Echeance
        /// </summary>
        /// <param name="btnAction"></param>
        /// <returns></returns>
        private static List<NeoButtonSubMenu> GetBtnSubMenu(NeoButtonActions btnAction)
        {
            List<NeoButtonSubMenu> lst = new List<NeoButtonSubMenu>();
            // Si laction ne se termine pas pas _Menu, on sort
            if (btnAction.ToString().EndsWith("_Menu") == false)
            {
                return lst;
            }
            switch (btnAction)
            {
                case NeoButtonActions.Echeance_Menu:
                    lst.Add(NeoButtonSubMenu.CreerEcheance);
                    lst.Add(NeoButtonSubMenu.AnnulerEcheance);
                    break;
                case NeoButtonActions.OutilAffaire_Menu:
                    lst.Add(NeoButtonSubMenu.FicheComptable);
                    lst.Add(NeoButtonSubMenu.FicheAffaire);
                    lst.Add(NeoButtonSubMenu.EditionGlobaleEch);
                    lst.Add(NeoButtonSubMenu.FicheAffaireTalentSociete);
                    break;
                case NeoButtonActions.InfoTalent_Menu:
                    lst.Add(NeoButtonSubMenu.ParcoursProfessionnel);
                    lst.Add(NeoButtonSubMenu.RenseignementComplementaire);
                    break;


            }

            return lst;
        }

        /// <summary>
        /// Bouton menu 
        /// http://docs.telerik.com/kendo-ui/controls/navigation/menu/how-to/creating-split-button
        /// </summary>
        /// <param name="btnAction"></param>
        /// <param name="controllerName"></param>
        /// <returns></returns>
        internal static string GetHtmlToolBarButtonMenu(NeoButtonActions btnAction, string controllerName)
        {
            int actionDroit = GetBtnActionDroit(controllerName, btnAction);
            string menuText = GetBtnActionText(btnAction);
            string btnHtml = $"<div class=\"btn-menu-container\" style=\"display:none;\" >";
            btnHtml += $"   <ul btn-action-id='{btnAction.ToString()}' btn-action-droit={actionDroit} id=\"btn{controllerName}{btnAction.ToString()}\">";
            btnHtml += $"    <li class=\"btn-menu-defaultItem\">{menuText}</li>";
            btnHtml += "    <li class=\"btn-menu-emptyItem\"><span class=\"empty\">&nbsp;</span>";
            btnHtml += "        <ul>";
            List<NeoButtonSubMenu> sousMenus = GetBtnSubMenu(btnAction);
            foreach (NeoButtonSubMenu subMenu in sousMenus)
            {
                string subMenuText = GetBtnSubMenuText(subMenu);
                btnHtml += $"           <li class=\"btn-menu-subitem\" onclick=\"fn{btnAction}{controllerName}('{subMenu.ToString()}')\">{subMenuText}</li>";
            }
            btnHtml += "        </ul>";
            btnHtml += "    </li>";
            btnHtml += "</ul>";
            btnHtml += "</div>";

            return btnHtml;
        }

        internal static string GetHtmlToolBarButton(NeoButtonActions btnAction, string controllerName, string subView,
             bool onKendoGridAddItem = false)
        {
            // SST 07/08/2047
            // Si c'est un bouton menu, c'est pas le boutot de cette fonction
            if (btnAction.ToString().EndsWith("_Menu"))
            {
                return GetHtmlToolBarButtonMenu(btnAction, controllerName);
            }
            /*
                for add record: k-grid-add
                for delete: k-grid-delete
                for update: k-grid-update
                for edit: k-grid-edit
                for cancel: k-grid-cancel
                for batch editing cancel: k-grid-cancel-changes
                for batch editing save: k-grid-save-changes
             */
            string gridName = $"Grid{controllerName}{subView}";
            string iconHtml = NeoButtonUtils.GetBtnIconHtml(btnAction);
            string btnKendoAction = "";

            switch (btnAction)
            {
                case NeoButtonActions.Ajouter:
                    btnKendoAction = "k-grid-add";
                    break;

                case NeoButtonActions.Supprimer:
                    btnKendoAction = "k-grid-delete";
                    break;

                case NeoButtonActions.Enregistrer:
                    btnKendoAction = "k-grid-update";
                    break;

                case NeoButtonActions.Modifier:
                    btnKendoAction = "k-grid-edit";
                    break;

                case NeoButtonActions.Visualiser:
                case NeoButtonActions.VisualiserDoublons:
                case NeoButtonActions.VisualiserPopup:
                    btnKendoAction = "k-grid-edit";
                    break;

                case NeoButtonActions.Annuler:
                    btnKendoAction = "k-grid-cancel";
                    break;

                case NeoButtonActions.ExportExcel:
                    btnKendoAction = "k-grid-excel";
                    break;


            }
            string jsFunction = "";
            string jsOnKendoGridAddItem = "";
            switch (btnAction)
            {
                case NeoButtonActions.SelectRow:
                    // SST trés important 14/08/2047
                    // toutes les grilles ouvertes avec un list mode Selector_XXXXX ou MvvmSelector_XXXXX
                    /// Utilisée uniquemet si on risue d'avoir deux grid kando de même nom
                    /// Exemple : 
                    ///   - affetctaion de contractant sur un contractant
                    ///   - affetctaion de oeuvre de regroupement sur une oeuvre
                    /// </summary>
                    //if (controllerName == "CompteurDetail")
                    //    jsFunction = $"ListDataItem_OnSelected('{gridName}')";
                    //else
                    //    jsFunction = $"ListDataItem_OnSelected('{gridName}Popup')";
                    //break;
                    //MCA : 13/12/2017 :
                    // selector compteur et compte avec les bouton 
                    // ajouter et modifier : recette evol 
                    // ce test sert à garder le nom du grid tel qu'il est pour pouvoir
                    // selectionner le iteme dans la fonction js ListDataItem_OnSelected
                    switch (controllerName)
                    {
                        case "CompteurDetail":
                            jsFunction = $"ListDataItem_OnSelected('{gridName}')";
                            break;

                        //case "Comptage":
                        //    jsFunction = $"ListDataItem_OnSelected('{gridName}')";
                        //    break;
                        default:
                            jsFunction = $"ListDataItem_OnSelected('{gridName}Popup')";
                            break;
                    }
                    break;

                case NeoButtonActions.Ajouter:
                    if (onKendoGridAddItem)
                    {
                        jsOnKendoGridAddItem = $"if (OnKendoGridAddItem('{gridName}') == false){{ return false; }};";
                    }
                    jsFunction = $"fn{btnAction}{controllerName}{subView}()";
                    break;

                case NeoButtonActions.ExportExcel:
                    jsFunction = "";
                    break;
                case NeoButtonActions.ListeAll:
                    jsFunction = $"GridInitData('{gridName}')";
                    break;
                case NeoButtonActions.VisualiserPopup:
                    jsFunction = $"FnGridPopupPreviewItem('{gridName}')";
                    break;

                default:
                    jsFunction = $"fn{btnAction}{controllerName}{subView}()";
                    break;
            }

            int actionDroit = GetBtnActionDroit(controllerName, btnAction);
            string jsGlobalAjaxDataParams = beforeActionInvokeScript(btnAction);


            string btnHtml = $"<button  type='button' class='k-button k-button-icontext {btnKendoAction}' ";
            btnHtml += $" btn-action-id='{btnAction.ToString()}' btn-action-droit={actionDroit} onclick=\"{jsGlobalAjaxDataParams}{jsOnKendoGridAddItem}{jsFunction}\">";
            btnHtml += $"{iconHtml}{GetBtnActionText(btnAction)}</button>";
            return btnHtml;
        }



        internal static string GetBtnIconHtml(NeoButtonActions btnAction)
        {
            string iconHtml = "";
            string iconCssFa = getBtnActionFaCss(btnAction);
            if (!string.IsNullOrEmpty(iconCssFa))
            {
                iconHtml = $"<i class=\"fa {iconCssFa}\">&nbsp;&nbsp;</i>";
            }
            return iconHtml;
        }

        private static string getBtnActionFaCss(NeoButtonActions btnAction)
        {
            string iconCssFa = "";
            switch (btnAction)
            {
                case NeoButtonActions.ListeAll:
                    iconCssFa = "fa-list";
                    break;
                case NeoButtonActions.Visualiser:
                case NeoButtonActions.VisualiserDoublons:
                case NeoButtonActions.VisualiserPopup:
                case NeoButtonActions.VisualiserDossier:
                case NeoButtonActions.VisualiserActeNot:
                case NeoButtonActions.VisualiserContrat:
                    iconCssFa = "fa-search";
                    break;
                case NeoButtonActions.Ajouter:
                    iconCssFa = "fa-plus-circle";
                    break;
                case NeoButtonActions.Modifier:
                case NeoButtonActions.ModifierFacturer:
                    iconCssFa = "fa-pencil";
                    break;
                case NeoButtonActions.Enregistrer:
                    iconCssFa = "fa-floppy-o";
                    break;
                case NeoButtonActions.Supprimer:
                case NeoButtonActions.SupprimerDefinitif:                    
                case NeoButtonActions.SupprimerHistoTitre:
                case NeoButtonActions.SupprimerActeNot:
                    iconCssFa = "fa-trash";
                    break;
                case NeoButtonActions.Annuler:
                    iconCssFa = "fa-ban";
                    break;
                case NeoButtonActions.ExportExcel:
                    iconCssFa = "fa-file-excel-o";
                    break;
                case NeoButtonActions.Fermer:
                case NeoButtonActions.FermerDoublons:
                    iconCssFa = "fa-window-close";
                    break;
                case NeoButtonActions.Confirmer:
                case NeoButtonActions.SelectRow:
                    iconCssFa = "fa-check";
                    break;
                case NeoButtonActions.Archiver:
                case NeoButtonActions.ArchiverActeNot:
                case NeoButtonActions.ArchiveNumerique:
                    iconCssFa = "fa-archive";
                    break;
                case NeoButtonActions.Valider:
                    iconCssFa = "fa-lock";
                    break;
                case NeoButtonActions.Invalider:
                    iconCssFa = "fa-unlock-alt";
                    break;
                case NeoButtonActions.Terminer:
                    iconCssFa = "fa-stop-circle";
                    break;
                case NeoButtonActions.Ok:
                case NeoButtonActions.OkSearch:
                case NeoButtonActions.Filtrer:
                    iconCssFa = "fa-check";
                    break;
                case NeoButtonActions.Oui:
                    iconCssFa = "fa-check-circle-o";
                    break;
                case NeoButtonActions.Non:
                    iconCssFa = "fa-ban";
                    break;
                case NeoButtonActions.Copier:
                    iconCssFa = "fa-copy";
                    break;
                case NeoButtonActions.PwdGenerer:
                    iconCssFa = "fa-repeat";
                    break;
                case NeoButtonActions.Transfert:
                    iconCssFa = "fa-share";
                    break;
                case NeoButtonActions.TransfertCV:
                    iconCssFa = "fa-id-card";
                    break;
                case NeoButtonActions.VoirContrat:
                    iconCssFa = "fa-file-pdf-o";
                    break;
                case NeoButtonActions.VoirClauses:
                    iconCssFa = "fa-file-text";
                    break;
                case NeoButtonActions.ModifierContractant:
                    iconCssFa = "fa-pencil";
                    break;
                case NeoButtonActions.MuterContractant:
                    iconCssFa = "fa-deaf";
                    break;
                case NeoButtonActions.ModifierTitre:
                    iconCssFa = "fa-pencil";
                    break;
                case NeoButtonActions.MuterTitre:
                    iconCssFa = "fa-deaf";
                    break;
                case NeoButtonActions.ModifierAgents:
                    iconCssFa = "fa-pencil";
                    break;
                case NeoButtonActions.MuterAgents:
                    iconCssFa = "fa-deaf";
                    break;
                case NeoButtonActions.GenererMotCle:
                    iconCssFa = "fa-cogs";
                    break;
                case NeoButtonActions.Consignes:
                    iconCssFa = "fa-question";
                    break;
                case NeoButtonActions.Imprimer:
                case NeoButtonActions.Liste:
                case NeoButtonActions.ImprimerContratResultat:
                    iconCssFa = "fa-print";
                    break;
                case NeoButtonActions.Monter:
                    iconCssFa = "fa-chevron-up";
                    break;
                case NeoButtonActions.Descendre:
                    iconCssFa = "fa-chevron-down";
                    break;

                case NeoButtonActions.plus:
                case NeoButtonActions.GererLesCompteurs:
                    iconCssFa = "fa-plus";
                    break;

                case NeoButtonActions.VersLesCompteurs:
                    iconCssFa = "fa-share";
                    break;
                case NeoButtonActions.AjouterUnCompte:
                    iconCssFa = "fa-plus";
                    break;
                case NeoButtonActions.TrtDiffusionTv:
                    iconCssFa = "fa-television";
                    break;
                case NeoButtonActions.ListeDesComptes:
                    iconCssFa = "fa-list-ol";
                    break;

                case NeoButtonActions.Lettre:
                    iconCssFa = "fa-envelope";
                    break;

                case NeoButtonActions.DateAppel:
                    iconCssFa = "fa-calendar-check-o";
                    break;

                case NeoButtonActions.Mail:
                    iconCssFa = "fa-envelope";
                    break;

                case NeoButtonActions.Contrepasser:
                    iconCssFa = "fa-external-link";
                    break;

                case NeoButtonActions.Numeriser:
                    iconCssFa = "fa-file";
                    break;

                case NeoButtonActions.Uploader:
                    iconCssFa = "fa-upload";
                    break;
                case NeoButtonActions.EffacerLesFiltres:
                    iconCssFa = "fa-eraser";
                    break;

                case NeoButtonActions.SelectModeleContrat:
                    iconCssFa = "fa-files-o";
                    break;
                case NeoButtonActions.SelectNext:
                    iconCssFa = "fa-arrow-right";
                    break;
                case NeoButtonActions.SelectPrevious:
                    iconCssFa = "fa-arrow-left";
                    break;
                case NeoButtonActions.SynchroniserCVWeb:
                    iconCssFa = "fa-cloud-upload";
                    break;
                case NeoButtonActions.VisualiserPdf:
                    iconCssFa = "fa-file-pdf-o";
                    break;
                case NeoButtonActions.MoveTop:
                    iconCssFa = "fa-angle-double-up";
                    break;
                case NeoButtonActions.MoveBottom:
                    iconCssFa = "fa-angle-double-down";
                    break;
                case NeoButtonActions.ImportCindoc:
                    iconCssFa = "fa-file";
                    break;
                case NeoButtonActions.Telecharger:
                    iconCssFa = "fa-download";
                    break;
                // Toute autre action n'aura pas d'icône
                default:
                    iconCssFa = "";
                    break;
            }
            return iconCssFa;
        }
        internal static string GetBtnActionText(NeoButtonActions btnAction)
        {
            string btnText = "";
            switch (btnAction)
            {

                case NeoButtonActions.ListeAll: btnText = "Liste complète"; break;
                case NeoButtonActions.Visualiser: btnText = "Visualiser"; break;
                case NeoButtonActions.VisualiserDoublons: btnText = "Visualiser"; break;
                case NeoButtonActions.VisualiserPopup: btnText = "Visualiser"; break;
                case NeoButtonActions.Ajouter: btnText = "Ajouter"; break;
                case NeoButtonActions.AjouterMandat: btnText = "Ajout Mdt"; break;
                case NeoButtonActions.AjouterAvenant: btnText = "Ajout Avt"; break;
                case NeoButtonActions.Modifier: btnText = "Modifier"; break;
                case NeoButtonActions.Enregistrer: btnText = "Enregistrer"; break;
                case NeoButtonActions.Supprimer: btnText = "Supprimer"; break;
                case NeoButtonActions.SupprimerDefinitif: btnText = "Supp. Definitif"; break;                    
                case NeoButtonActions.ExportExcel: btnText = "Export Excel"; break;
                case NeoButtonActions.ModifAgentCle: btnText = "Modif clé stat"; break;
                case NeoButtonActions.SupprimerHistoTitre: btnText = "Supprimer"; break;
                case NeoButtonActions.SelectRow: btnText = "Sélectionner"; break;
                case NeoButtonActions.Annuler: btnText = "Annuler"; break;
                case NeoButtonActions.Fermer: btnText = "Fermer"; break;
                case NeoButtonActions.FermerDoublons: btnText = "Fermer"; break;
                case NeoButtonActions.Confirmer: btnText = "Confirmer"; break;
                case NeoButtonActions.Archiver: btnText = "Archiver"; break;
                case NeoButtonActions.ArchiverActeNot: btnText = "Archiver acte de notorité"; break;
                case NeoButtonActions.VisualiserActeNot: btnText = "Visualiser"; break;
                case NeoButtonActions.SupprimerActeNot: btnText = "Supprimer"; break;
                case NeoButtonActions.Valider: btnText = "Valider"; break;
                case NeoButtonActions.Invalider: btnText = "Invalidation"; break;
                case NeoButtonActions.Terminer: btnText = "Terminer"; break;
                case NeoButtonActions.Ok: btnText = "Ok"; break;
                case NeoButtonActions.OkSearch: btnText = "Search"; break;
                case NeoButtonActions.SelectDataItem: btnText = "..."; break;
                case NeoButtonActions.Oui: btnText = "Oui"; break;
                case NeoButtonActions.Non: btnText = "Non"; break;
                case NeoButtonActions.Copier: btnText = "Copier"; break;
                case NeoButtonActions.PwdGenerer: btnText = "Générer PWD"; break;
                case NeoButtonActions.ParcoursProf: btnText = "Parcours professionnel"; break;
                case NeoButtonActions.Transfert: btnText = "Transfert"; break;
                case NeoButtonActions.TransfertCV: btnText = "Transfert CV"; break;
                case NeoButtonActions.VoirContrat: btnText = "Voir Contrat"; break;
                case NeoButtonActions.VoirClauses: btnText = "Voir Clauses"; break;
                case NeoButtonActions.ModifierContractant: btnText = "Modifier"; break;
                case NeoButtonActions.MuterContractant: btnText = "Muter"; break;
                case NeoButtonActions.ModifierTitre: btnText = "Modifier"; break;
                case NeoButtonActions.MuterTitre: btnText = "Muter"; break;
                case NeoButtonActions.ModifierAgents: btnText = "Modifier"; break;
                case NeoButtonActions.MuterAgents: btnText = "Muter"; break;
                case NeoButtonActions.OpenUrl: btnText = "Open Url"; break;
                case NeoButtonActions.GenererMotCle: btnText = "Générer Mot Clé"; break;
                case NeoButtonActions.Consignes: btnText = "Consignes"; break;
                case NeoButtonActions.Imprimer: btnText = "Imprimer"; break;
                case NeoButtonActions.ImprimerContratResultat: btnText = "Imprimer"; break;
                case NeoButtonActions.Monter: btnText = "Monter"; break;
                case NeoButtonActions.Descendre: btnText = "Descendre"; break;
                case NeoButtonActions.ArchiveNumerique: btnText = "Archive Numérique"; break;
                case NeoButtonActions.plus: btnText = ""; break;
                case NeoButtonActions.ModifierFacturer: btnText = "Modifier et facturer"; break;
                case NeoButtonActions.RepriseIdentifiantAffaire: btnText = "..."; break;
                case NeoButtonActions.VersLesCompteurs: btnText = "Vers les compteurs"; break;
                case NeoButtonActions.AjouterUnCompte: btnText = "Ajouter un compte"; break;
                case NeoButtonActions.TrtDiffusionTv: btnText = "Traitement diffusion TV"; break;
                case NeoButtonActions.ListeDesComptes: btnText = "Liste des comptes"; break;
                case NeoButtonActions.Lettre: btnText = "Lettres"; break;
                case NeoButtonActions.DateAppel: btnText = "Date d'appel"; break;
                case NeoButtonActions.DetailDeLaClause: btnText = "Détail de la clause"; break;
                case NeoButtonActions.Decompte: btnText = "Décompte"; break;
                case NeoButtonActions.Cumuls: btnText = "Cumuls"; break;

                case NeoButtonActions.FactDemandeFacturation: btnText = "Demande facturation"; break;
                case NeoButtonActions.FactNDA: btnText = "NDA"; break;
                case NeoButtonActions.FactReprise: btnText = "Reprise"; break;
                case NeoButtonActions.FactImpression: btnText = "Impression"; break;
                case NeoButtonActions.FactDuplicata: btnText = "Duplicata"; break;
                case NeoButtonActions.FactRevision: btnText = "Révision"; break;

                case NeoButtonActions.Echeance: btnText = "Echéance"; break;
                case NeoButtonActions.Echeance_Menu: btnText = "Echéance..."; break;
                case NeoButtonActions.Classer: btnText = "Classer"; break;
                case NeoButtonActions.Mail: btnText = "Mail"; break;
                case NeoButtonActions.Contrepasser: btnText = "Contrepasser"; break;
                case NeoButtonActions.voirLeContenuDeLaBoite: btnText = "Voir le contenu de la boite"; break;
                case NeoButtonActions.ListeDossier: btnText = "Liste Dossier"; break;
                case NeoButtonActions.Reprise: btnText = "Reprise"; break;
                case NeoButtonActions.Documents: btnText = "Documents"; break;
                case NeoButtonActions.Etiquette: btnText = "Etiquette"; break;
                case NeoButtonActions.VisualiserDossier: btnText = "Visualiser"; break;
                case NeoButtonActions.Numeriser: btnText = "Numériser"; break;
                case NeoButtonActions.ConfigScan: btnText = "Config Scan"; break;
                case NeoButtonActions.OutilAffaire_Menu: btnText = "Outils "; break;
                case NeoButtonActions.Comptabiliser: btnText = "Comptabiliser "; break;
                case NeoButtonActions.InclureTous: btnText = "Inclure tous les chèques candidats"; break;
                case NeoButtonActions.InclureCHA: btnText = "Inclure CHA  "; break;
                case NeoButtonActions.InclureCHV: btnText = "Inclure CHV "; break;
                case NeoButtonActions.Exclure: btnText = "Exclure "; break;
                case NeoButtonActions.GererLesCompteurs: btnText = "Gérer les Compteurs "; break;
                case NeoButtonActions.Uploader: btnText = "Importer"; break;
                case NeoButtonActions.VisualiserContrat: btnText = "Visualiser"; break;
                case NeoButtonActions.Cindoc: btnText = "Cindoc"; break;
                case NeoButtonActions.ImportCindoc: btnText = "Import Cindoc"; break;
                case NeoButtonActions.VoirLaSource: btnText = "Voir la source"; break;
                case NeoButtonActions.Filtrer: btnText = "Filtrer les Affaires"; break;
                case NeoButtonActions.EffacerLesFiltres: btnText = "Effacer les filtres"; break;
                case NeoButtonActions.Liste: btnText = "Liste"; break;
                case NeoButtonActions.SelectModeleContrat: btnText = "Sélectionner"; break;
                case NeoButtonActions.SelectPrevious:
                    btnText = "Précedent"; break;
                case NeoButtonActions.SelectNext:
                    btnText = "Suivant"; break;
                case NeoButtonActions.InfoTalent_Menu: btnText = "Info Talent"; break;
                case NeoButtonActions.SynchroniserCVWeb: btnText = "Synchroniser CV"; break;
                case NeoButtonActions.VisualiserPdf: btnText = "Visualiser en PDF"; break;
                case NeoButtonActions.MoveTop: btnText = "en Haut"; break;
                case NeoButtonActions.MoveBottom: btnText = "en bas"; break;
                case NeoButtonActions.Telecharger:
                    btnText = "Télécharger"; break;
                    
                default: btnText = $"!{btnAction.ToString()}!"; break;


            }
            return btnText;
        }
        internal static string GetBtnSubMenuText(NeoButtonSubMenu btnSubMenu)
        {
            string btnSubMenuText = "";
            switch (btnSubMenu)
            {
                case NeoButtonSubMenu.CreerEcheance: btnSubMenuText = "Création de l'échéance"; break;
                case NeoButtonSubMenu.AnnulerEcheance: btnSubMenuText = "Annuler l'échéance"; break;
                case NeoButtonSubMenu.FicheComptable: btnSubMenuText = "Fiche Comptable Affaire"; break;
                case NeoButtonSubMenu.FicheAffaire: btnSubMenuText = "Fiche Affaire"; break;
                case NeoButtonSubMenu.EditionGlobaleEch: btnSubMenuText = "Edition globle des échéances échues"; break;
                case NeoButtonSubMenu.FicheAffaireTalentSociete: btnSubMenuText = "Fiche affaire talent société talent"; break;
                case NeoButtonSubMenu.ParcoursProfessionnel:
                    btnSubMenuText = "Parcours Professionnel"; break;
                case NeoButtonSubMenu.RenseignementComplementaire:
                    btnSubMenuText = "Renseignements complémentaires"; break;
                default: btnSubMenuText = $"!{btnSubMenu.ToString()}!"; break;
            }
            return btnSubMenuText;
        }


    }
}
