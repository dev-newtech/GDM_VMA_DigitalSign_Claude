using Ngdm.App.Enums.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    internal partial class NeoButtonUtils
    {
        internal static int GetBtnActionDroit(string controllerName, NeoButtonActions btnAction)
        {
            CST_Droits nDroit = 0;
            switch (controllerName)
            {
                case "Talent":
                    switch (btnAction)
                    {
                        case NeoButtonActions.Visualiser:
                            nDroit = CST_Droits.STI_DROIT_CONS_REF;
                            break;
                        case NeoButtonActions.Supprimer:
                            nDroit = CST_Droits.STI_DROIT_MAX;
                            break;
                        case NeoButtonActions.Ajouter:
                        case NeoButtonActions.Modifier:
                        case NeoButtonActions.Enregistrer:
                        case NeoButtonActions.Annuler:
                            nDroit = CST_Droits.STI_DROIT_MAJ_REF;
                            break;
                    }
                    break;
                case "Agent":
                case "Mandat":
                case "AyantDroit":
                    switch (btnAction)
                    {
                        case NeoButtonActions.Visualiser:
                            nDroit = CST_Droits.STI_DROIT_CONS_REF;
                            break;
                        case NeoButtonActions.Ajouter:
                        case NeoButtonActions.Modifier:
                        case NeoButtonActions.Supprimer:
                        case NeoButtonActions.Enregistrer:
                        case NeoButtonActions.Annuler:
                            nDroit = CST_Droits.STI_DROIT_MAJ_REF;
                            break;
                    }
                    break;
                case "Contractant":
                case "Affaire":
                case "Oeuvre":
                    switch (btnAction)
                    {
                        case NeoButtonActions.Visualiser:
                            nDroit = CST_Droits.STI_DROIT_CONS_MEMODEAL;
                            break;
                        case NeoButtonActions.Supprimer:
                        case NeoButtonActions.SupprimerDefinitif:
                            nDroit = CST_Droits.STI_DROIT_MAX;
                            break;
                        case NeoButtonActions.Ajouter:
                        case NeoButtonActions.Modifier:
                        case NeoButtonActions.Enregistrer:
                        case NeoButtonActions.Annuler:
                            nDroit = CST_Droits.STI_DROIT_MAJ_MEMODEAL;
                            break;
                    }
                    break;
                case "Distinction":
                case "TalentCV":
                    switch (btnAction)
                    {
                        case NeoButtonActions.Visualiser:
                            nDroit = CST_Droits.STI_DROIT_CONS_MEMODEAL;
                            break;
                        case NeoButtonActions.Ajouter:
                        case NeoButtonActions.Modifier:
                        case NeoButtonActions.Supprimer:
                        case NeoButtonActions.Enregistrer:
                        case NeoButtonActions.Annuler:
                            nDroit = CST_Droits.STI_DROIT_MAJ_MEMODEAL;
                            break;
                    }
                    break;

                /* SST 24/06/2017 
             A finir plus tard

Annuaire	 ---->  Consultation = 5
                              Mise à jour = 6
                              
Echéance     ---->  Consultation = 7
Mouvement de fonds            Mise à jour = 8

Clauses      ---->  Consultation = 9
Compteurs                    Mise à jour = 10
Comptes
Décomptes                               

 
Droit Validation Invalidation Affaire  ---->  	Mise à jour = 11

Droit modèle lettre %  ---->  	Mise à jour = 12

Droit édition lettre %  ---->  	Mise à jour = 13

Droit modèle de contrat  ---->  	Mise à jour = 14

Droits sur l’accès au menu statistique  ---->  	Consultation = 15

Contrepasser un mouvement de fond  ---->  	Mise à jour = 16

Muter les titres des œuvres sans conserver le titre dans l’historique	  ---->  Mise à jour = 17

Saisir des montants négatifs dans le net des affectations de mouvements de fond	  ---->  Mise à jour = 18

Droit impression fiche annuaire	  ---->  Mise à jour = 19

Droit de consultation des courses
Ajout, modif, suppression
Acceptation et exécution	---->  Consultation = 20
                                   Mise à jour =21
                                   Acceptation exécution =22

Visualisation des archives Affaire ---> Consultation = 23
MAJ                                     Mise à jour =24
Lien cindoc	                            Lien Vers cindoc =25
                

Modification Main d’œuvre	  ---->  Mise à jour = 26

                
Modification d’un contrat même s’il est classé ou numérisé	 ---->  Mise à jour = 27

Le droit de modifier l’activité et la catégorie d’œuvre 
d’une affaire	 ---->  Mise à jour = 28

Droit d’inclure ou d’exclure les spécialités des listes	  ----> Mise à jour = 11

Droit de copie des informations du talent d’une société 
à une autre (Talent, Adresse, Sports, Langues, Compteur TVA, CV…) ----> Transfert = 29

Droit Affichage des œuvres de regroupement + Chapitres CV ----> MAJ = 30

Droit de création/modification de talent et de mandat 
en attente	Ajout/Modification  ---->  31

Droit de visualiser les affaires des 2 sociétés sans être obligé 
de se re-loger	 ----> Visualisation = 32

Droit de modifier le  libellé et type d’échéance quelque soit 
l’état de l’échéance	 ---->  Modification = 33

Droit de Recherche des affaires par libellé	Accès  ---->  34

Visualisation des archives Mandat
 ---->                    MAJ	Consultation = 35
                          Mise à jour =36

Droit de modifier la société d’origine d’un mandat et de créer des Mandats 

Avenants sans Mandat Attente Avenant	 ----> Mise à jour =37

Droit permettant d’exporter des talents	 ----> 38

Droit permettant basculer d’une société a une autre. ----> 	39

Droit de visualiser les affaires de toutes les 
sociétés sans être obligé de se re-loger ----> 	40

Droit de visualiser 2 sous menus de menu statistique (Récap Annuel,
Tableau recap commission) pour les utilisateurs UBBA ----> 	41

droit permettant d'outre passer le verou empechant de choisir une date
d'echeance postérieure à 1 an ----> 	42

Droit permettant de traiter les sorties cinéma ainsi que les diffision TV ----> 	43

Droit permettant de modifier le Taux TVA talent ----> 	44

Droit permettant d'ajouter ou mettre a jour un Ayant Droit ----> 	45

Droit permettant de consulter les statistiques des documents impayés ----> 	46
*/


                case "Compteur":
                    break;

            }
            return (int)nDroit;
        }

        private static string beforeActionInvokeScript(NeoButtonActions btnAction)
        {
            bool readOnlyAccess = false;
            switch (btnAction)
            {
                case NeoButtonActions.Visualiser:
                    readOnlyAccess = true;
                    break;

                default:
                    readOnlyAccess = false;
                    break;
            }
            string jsGlobalAjaxDataParams = $"setGlobalAjaxDataParams({readOnlyAccess.ToStringJsBoolean()});";
            return jsGlobalAjaxDataParams;
        }
    }
}
