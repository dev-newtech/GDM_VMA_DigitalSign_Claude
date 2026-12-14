using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.Business.TabRef;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Reports;
using Ngdm.App.Extensions;
using System.Text.RegularExpressions;
using Ngdm.App.Business.Affaires;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Services;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using Ngdm.App.ViewModels.SyncCV;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using Kendo.Mvc.UI;
using Kendo.Mvc;
using Ngdm.App.Extensions.Utils;
using Ngdm.App.Business.Cv;

namespace Ngdm.App.Business.Oeuvres
{
    public class ServiceOeuvre : ServiceBase
    {
        private ServiceTabRef _serviceTabRef = null;
        MappingContext<AutoMapperOeuvreConfig> _mappingContext = null;

        public ServiceOeuvre(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperOeuvreConfig>(SocieteCode);
            _serviceTabRef = new ServiceTabRef(CurrentUser);
        }
        public List<VMOeuvre> Liste(ISearchCritere critere, DataSourceRequest dsRequest = null)
        {
            return (List<VMOeuvre>)ListeGrille(critere, dsRequest, false).Data;
        }

        // Colonnes du SELECT de ListeGrille utilisables pour le tri et les filtres de la grille faits par SQL Server
        private static readonly HashSet<string> ColonnesGrille = new HashSet<string>(StringComparer.Ordinal)
        {
            "OEUV_ID", "CATE_OEUV_CODE", "OEUV_TYPE", "OEUV_TITR", "OEUV_DATE_SORT", "OEUV_PROD_INIT", "OEUV_PROD_DROI",
            "OEUV_PROD_INIT_NOM", "OEUV_PROD_DROI_NOM", "OEUV_DATE_CREA", "OEUV_DATE_MODI", "OEUV_OPER_CODE", "OEUV_AUTE",
            "OEUV_REAL", "CHAI_CODE", "DIST_CODE", "OEUV_PILO", "OEUV_REGR", "OEUV_REGR_TITRE", "OEUV_ANNE", "OEUV_COAU",
            "OEUV_ADAP", "OEUV_EDIT"
        };

        /// <summary>
        /// Liste des oeuvres pour la grille : seule la page affichée est lue (tri, filtres de colonne et pagination
        /// faits par SQL Server, voir RequeteGrilleSql.LirePage). Le filtre de colonne sur le titre reste traité par FiltreOeuvre.
        /// Si la grille demande un tri ou un filtre non traduisible en SQL, en recherche de doublons, ou si paginer est false :
        /// liste complète, triée/filtrée en mémoire par Kendo (ancien fonctionnement).
        /// </summary>
        public DataSourceResult ListeGrille(ISearchCritere critere, DataSourceRequest dsRequest, bool paginer = true)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMOeuvre> listViewModel = new List<VMOeuvre>();

                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");


                FilterDescriptor filter = dsRequest.GetFilterByFieldName("OEUV_TITR");
                string strRecherche = "";
                if (filter != null)
                {
                    strRecherche = FiltreOeuvre(filter.Value.GetStringValue(), "titre");
                    dsRequest.RemoveFilter(filter);
                }


                strSQLSelect.AppendLine("SELECT Oeuvre.OEUV_ID, Oeuvre.CATE_OEUV_CODE , Oeuvre.OEUV_TYPE , Oeuvre.OEUV_TITR , ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_DATE_SORT, ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_PROD_INIT, Oeuvre.OEUV_PROD_DROI, ");
                strSQLSelect.AppendLine(" ProdInit.CONT_NOM as OEUV_PROD_INIT_NOM, ProdCour.CONT_NOM as OEUV_PROD_DROI_NOM, ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_DATE_CREA, Oeuvre.OEUV_DATE_MODI, ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_OPER_CODE, Oeuvre.OEUV_AUTE , Oeuvre.OEUV_REAL, ");
                strSQLSelect.AppendLine(" Oeuvre.CHAI_CODE , Oeuvre.DIST_CODE , case when Oeuvre.OEUV_PILO is null then 'N' else Oeuvre.OEUV_PILO end AS OEUV_PILO, ");
                strSQLSelect.AppendLine(" Oeuvre.OEUV_REGR, Oeuvre_Reg.OEUV_TITR AS OEUV_REGR_TITRE ");
                strSQLSelect.AppendLine(" ,Oeuvre.OEUV_ANNE , Oeuvre.OEUV_COAU ,Oeuvre.OEUV_ADAP,Oeuvre.OEUV_EDIT ");
                strSQLFrom.AppendLine(" FROM Oeuvre LEFT JOIN CONTRACTANT AS ProdInit ON Oeuvre.OEUV_PROD_INIT = ProdInit.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN CONTRACTANT AS ProdCour ON Oeuvre.OEUV_PROD_DROI = ProdCour.CONT_ID ");
                strSQLFrom.AppendLine(" LEFT JOIN Oeuvre AS Oeuvre_Reg ON Oeuvre_Reg.OEUV_ID = Oeuvre.OEUV_REGR ");

                if (String.IsNullOrEmpty(critere.CritereFiltre) == false)
                {
                    strSQLWhere.AppendLine(critere?.ToSqlClause<VMOeuvre>());
                }
                if (string.IsNullOrEmpty(strRecherche) == false)
                {
                    strSQLWhere.AppendLine($" AND  {strRecherche} ");
                }

                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListOeuvreTalent:
                            strSQLFrom.AppendLine(" INNER JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                            strSQLWhere.AppendLine($" AND Affaire.TALE_ID = {critere.CritereItemId} ");
                            strSQLWhere.AppendLine($" AND Affaire.SOCI_CODE = '{SocieteCode}' ");
                            break;

                        case EnumListMode.ListOeuvreAgent:
                            #region vb
                            /*
                               If InStr(strRecherche, "OEUV_SUPP") = 0 Then
        strSQL = strSQL & IIf(InStr(strSQL, "WHERE") = 0, " WHERE ", " AND ") _
            & " OEUV_SUPP = 'N' "
    End If
                             */
                            #endregion
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_SUPP = 'N' ");
                            strSQLWhere.AppendLine(" AND Oeuvre.OEUV_ID ");
                            strSQLWhere.AppendLine(" IN ( ");
                            strSQLWhere.AppendLine("    SELECT OEUV_ID FROM Affaire ");
                            strSQLWhere.AppendLine("        WHERE (");
                            strSQLWhere.AppendLine($"              AFFA_AGIN_ORIG_COD1 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGIN_ORIG_COD2 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGIN_ORIG_COD3 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGIN_COUR_COD1 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGIN_COUR_COD2 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGIN_COUR_COD3 = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGEX_ORIG_CODE = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"           OR AFFA_AGEX_COUR_CODE = '{critere.CritereItemCode}' ");
                            strSQLWhere.AppendLine($"       ) AND Affaire.SOCI_CODE = '{SocieteCode}'");
                            strSQLWhere.AppendLine("  )  "); // Fin du IN (
                            break;
                        case EnumListMode.ListOeuvreContractant:
                            strSQLFrom.AppendLine(" INNER JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                            strSQLWhere.AppendLine($" AND ( (Affaire.AFFA_CONT_ORIG_ID = {critere.CritereItemId} ) OR ");
                            strSQLWhere.AppendLine($" (Affaire.AFFA_CONT_COUR_ID = {critere.CritereItemId} ) OR");
                            strSQLWhere.AppendLine($" (Affaire.AFFA_CONT_SUBR_ID = {critere.CritereItemId} ) )");
                            strSQLWhere.AppendLine($" AND Affaire.SOCI_CODE = '{SocieteCode}' ");
                            break;

                        case EnumListMode.Selector_ListOeuvreDoublons:
                            // SST : 29/03/17 A faire untérieurement 
                            // dans le module Oeuvres car à cette date on n'a pas besoin 
                            // du case EnumListModeOeuvre.ListOeuvreDoublons:
                            //If strDoublon <> "" Then
                            //    If idOeuv = "" Then idOeuv = "0"
                            //        strListeDoublon = Replace(RechercheDoublon(strDoublon, idOeuv, tDoublon.ProducteurInitial, _
                            //                            tDoublon.Auteur, tDoublon.Realisateur, tDoublon.TypeOeuvre), ")", strListeId) & ")"
                            //        strSQL = strSQL & " WHERE Oeuv_ID in " & " " & strListeDoublon & " AND OEUV_TYPE='" & tDoublon.TypeOeuvre & "'"
                            //    End If
                            break;

                    }
                }
                //MCA 26/04/2018
                // ajouter le filtre de categori d oeuvre
                // dans le cas du talent -> cv -> selector oeuvre
                switch (critere.ListMode)
                {
                    case EnumListMode.Selector_OeuvreTalentCV:
                        if (string.IsNullOrEmpty(critere.CritereFiltre) == false)
                            strSQLWhere.AppendLine($" AND Oeuvre.CATE_OEUV_CODE ='{critere.CritereFiltre}'");
                        break;
                    case EnumListMode.Selector_ListOeuvreDoublons:
                        if (!String.IsNullOrEmpty(critere.CritereSousType?.Trim()))
                        {
                            //OEUV_TITR
                            string[] motTitreTab = critere.CritereSousType.Split(' ');
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_ID in (select DISTINCT idx_oeuv_id as OEUV_ID from idx_oeuvre where idx_oeuv_mot in ({string.Join("\',\'", motTitreTab).ToSqlValue()})");
                            strSQLWhere.AppendLine($"AND IDX_OEUV_ID<> 0 group by idx_oeuv_id Having Count(idx_oeuv_id) > 0 ");
                        }

                        if (!String.IsNullOrEmpty(critere.CritereSelection) || !String.IsNullOrEmpty(critere.CritereFiltre)
                            || !String.IsNullOrEmpty(critere.CritereEtat))
                        {
                            strSQLWhere.AppendLine($" UNION select DISTINCT OEUV_ID as OEUV_ID FROM Oeuvre WHERE ");
                            strSQLWhere.AppendLine($"  Oeuvre.OEUV_PROD_INIT = {critere.CritereSelection.GetDecimalValue()} ");
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_AUTE = {critere.CritereFacturation.ToSqlValue()} ");
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_REAL = {critere.CritereEtat.ToSqlValue()} ");
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_TYPE = {critere.CritereType.ToSqlValue()} ");
                            strSQLWhere.AppendLine($" AND Oeuvre.OEUV_ID <> {critere.CritereItemId.ToSqlValue()} ");
                        }
                        strSQLWhere.AppendLine($" ) AND Oeuvre.OEUV_TYPE = {critere.CritereType.ToSqlValue()} ");
                        strSQLWhere.AppendLine($" AND Oeuvre.OEUV_SUPP = 'N'     ORDER BY Oeuvre.OEUV_TITR ASC ");
                        break;
                }
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";

                // Recherche de doublons : la requête contient un UNION et un ORDER BY, elle ne peut pas servir de sous-requête
                if (paginer && critere.ListMode != EnumListMode.Selector_ListOeuvreDoublons)
                {
                    DataSourceResult page = RequeteGrilleSql.LirePage<VMOeuvre>(_context.Database, sqlDb, dsRequest, ColonnesGrille,
                        "Q.[OEUV_TITR] ASC", "OEUV_ID", "ASC");
                    if (page != null)
                        return page;
                }

                listViewModel = _context.Database.SqlQuery<VMOeuvre>(sqlDb).ToList();

                return RequeteGrilleSql.ResultatComplet(listViewModel, paginer ? dsRequest : null);
            }
        }

        private string FiltreOeuvre(string strTexte, string strCritere)
        {
            string strFind = "";
            if (!string.IsNullOrEmpty(strTexte))
            {
                if (strCritere == "titre")
                {
                    strFind += " ( " + ("Oeuvre.OEUV_TITR").ElimineAccentSQL() + " like '%" + strTexte.FormatSql().ElimineAccents() + "%' )";
                }
            }
            return strFind;
        }

        public bool isDossierExiste(string DocName)
        {
            string tmpPathFolderSortiCine = ConfigTools.GetSetting("TmpPathHtmlSortieCine");
            List<string> lstFolder = FileSytemTools.GetDirectoryFolder(tmpPathFolderSortiCine);
            if (lstFolder.Count() == 0)
            {
                return false;
            }

            int isDocExsite = lstFolder.IndexOf(Path.Combine(tmpPathFolderSortiCine, DocName));
            return isDocExsite > -1;
        }

        public VMMAJIDPlurimedia FindIdPlurimedia(VMMAJIDPlurimedia vmPlurimedia)
        {
            //NBA le 05/03/2021 modification total de la fonction on telechage plus le zip, 
            //on utilise celui qui est dans le repertoire traités on le dézipe dans le repertoire c:\temp 
            //et apres le traitement on supprime le repretoire temporaire.
            ServiceComptages _serviceComptages = new ServiceComptages(CurrentUser);
            ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
            string rootCheminDifTV = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysCheminDifTV_Web);
            string folderEnCours = Path.Combine(rootCheminDifTV, "EnCours");
            string folderTraite = Path.Combine(rootCheminDifTV, "Traités");
            string folderDiffusion = Path.Combine(rootCheminDifTV, @"Diffusions");
            string localZipFilePath = "";

            
            string tmpPathFolder = "";
            string folderTempName = "GDMWeb_" + $"{vmPlurimedia.DATE_DIFFUSION.ToString("yyyyMMdd")}";
            string fileName = $"{folderTempName}.ZIP";
            string tmpPathDecompressFolder = @"C:\temp";
            try
            {

                localZipFilePath = Path.Combine(folderTraite, fileName);
                tmpPathFolder = FileSytemTools.DecompressFolder(localZipFilePath, tmpPathDecompressFolder);
                List<string> lstFiles = FileSytemTools.GetDirectoryFiles(tmpPathFolder, "*.xml");
                if (lstFiles.Count() == 0)
                {
                    return null;
                }
                if (!string.IsNullOrEmpty(vmPlurimedia.CHAINE_CODE))
                {
                    string ChaineLibe = _serviceComptages.GetChaine(vmPlurimedia.CHAINE_CODE).CHAI_LIBE;
                    string filePath = Path.Combine(tmpPathFolder, ChaineLibe + ".xml");

                    //chercher le fichier de la chaine en question 
                    //string fileChaine = lstFiles.FirstOrDefault(str => str.Contains(ChaineLibe));
                    //YTR:Ticket 598
                    if (File.Exists(filePath))
                    {
                        return FindIdPlurimediaWithChaine(vmPlurimedia, filePath);
                    }
                    else
                    {
                        return vmPlurimedia;
                    }
                }
                else
                {
                    foreach (string file in lstFiles)
                    {
                        if (vmPlurimedia.ID_PLURIMEDIA.Count() != 0)
                            return vmPlurimedia;
                        FindIdPlurimediaWithChaine(vmPlurimedia, file);

                    }
                }

            }
            catch (System.Exception ex)
            {
                string exMessage = ex.Message;
            }
            if (Directory.Exists(tmpPathFolder))
            {
                Directory.Delete(tmpPathFolder, true);
            }
            return null;
        }

        private VMMAJIDPlurimedia FindIdPlurimediaWithChaine(VMMAJIDPlurimedia vmPlurimedia, string fileChaine)
        {
            ServiceComptages _serviceComptages = new ServiceComptages(CurrentUser);

            XmlSerializer serializer = new XmlSerializer(typeof(GRILLETV));

            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(fileChaine, FileMode.Open))
            {
                try
                {
                    XmlReader readerXmlFile = XmlReader.Create(fs);
                    GRILLETV rootItem = (GRILLETV)serializer.Deserialize(readerXmlFile);
                    foreach (JOURNEE journee in rootItem.JOURNEE)
                    {
                        string titreOeuvre = (vmPlurimedia.TITRE_OEUV.Equals(vmPlurimedia.TITRE_OEUV_MODIF)) ? vmPlurimedia.TITRE_OEUV : vmPlurimedia.TITRE_OEUV_MODIF;
                        List<DIFFUSION> listDiffusion = journee.DIFFUSION.Where(a => a.TITRE.ToLower() == titreOeuvre.ToLower()).ToList();
                        if (listDiffusion != null && listDiffusion.Any() == true)
                        {
                            foreach (DIFFUSION diff in listDiffusion)
                            {
                                if (vmPlurimedia.ID_PLURIMEDIA.ContainsKey(diff.DATEHEURE) == false)
                                    vmPlurimedia.ID_PLURIMEDIA.Add(diff.DATEHEURE, diff.EMISSION?.CLEEMI?.ToString());
                            }
                            vmPlurimedia.CHAINE_CODE = (vmPlurimedia.CHAINE_CODE == null) ? _serviceComptages.GetCodeChaine(Path.GetFileNameWithoutExtension(fileChaine)) : vmPlurimedia.CHAINE_CODE;
                            return vmPlurimedia;
                        }
                    }

                }
                catch (System.Exception ex)
                {
                    string exMessage = ex.Message;
                }
                return null;
            }
        }

        public VMModelStateError ControleSaisie(VMOeuvre item)
        {
            VMModelStateError modelStateError = new VMModelStateError();

            using (EFDbContext _context = new EFDbContext())
            {

                if (string.IsNullOrEmpty(item.CATE_OEUV_CODE))
                {
                    modelStateError.FieldName = "Catégorie";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }


                if (string.IsNullOrEmpty(item.OEUV_TITR))
                {
                    modelStateError.FieldName = "Titre";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }

                if (item.IsFilmTV && string.IsNullOrEmpty(item.DIST_CODE))
                {
                    modelStateError.FieldName = "Distributeur";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }

                //le producteur initial est obligatoire s'il est affiché à l'écran (cad OEUV_TYPE != 'DIV')
                if (item.OEUV_TYPE != "DIV" && string.IsNullOrEmpty(item.OEUV_PROD_INIT_NOM))
                {
                    modelStateError.FieldName = $"{item.LabelProducteur} initial";
                    modelStateError.FieldError = "Ce champs est obligatoire";
                    return modelStateError;
                }

                if (item.OEUV_REGR != null && !string.IsNullOrEmpty(item.OEUV_REGR_TITRE))
                {
                    // Extraire les informations nécessaires sur l'oeuvre de regroupement
                    VMOeuvre oeuvreRegroupement = UneOeuvre(item.OEUV_REGR);
                    if (oeuvreRegroupement == null)
                    {
                        modelStateError.FieldName = $"OeuvreReg";
                        modelStateError.FieldError = "Le code de l'oeuvre de regroupement n'existe pas";
                        return modelStateError;
                    }
                    if (_serviceTabRef.TestSuppressionLogique(oeuvreRegroupement.OEUV_SUPP_DATE))
                    {
                        modelStateError.FieldName = $"OeuvreReg";
                        modelStateError.FieldError = "L'oeuvre de regroupement sélectionnée est supprimée";
                        return modelStateError;
                    }
                    if (oeuvreRegroupement.IsOeuvreRegroupee)
                    {
                        modelStateError.FieldName = $"OeuvreReg";
                        modelStateError.FieldError = "L'oeuvre de regroupement sélectionnée est déjà une oeuvre avec regroupement";
                        return modelStateError;
                    }
                    if (HasOeuvreDependante(item.OEUV_ID))
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "L'oeuvre courante est déjà une oeuvre de regroupement";
                        return modelStateError;
                    }
                    if (item.OEUV_REGR == item.OEUV_ID)
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "L'oeuvre courante ne peut pas être regroupée sur elle-même";
                        return modelStateError;
                    }
                    if (item.CATE_OEUV_CODE != oeuvreRegroupement.CATE_OEUV_CODE)
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "L'oeuvre de regroupement doit être de la même catégorie que l'oeuvre courante";
                        return modelStateError;
                    }
                    if (oeuvreRegroupement.OEUV_PILO == "N")
                    {
                        modelStateError.FieldName = "Oeuvre";
                        modelStateError.FieldError = "L'oeuvre de regroupement doit être une oeuvre pilote";
                        return modelStateError;
                    }
                }
                //If ControleSaisie And txtRegroupement = "" And chkOeuvrePilote.Value = vbUnchecked And cboCategorie.BoundText = "STV" Then
                if (item.OEUV_REGR == null && item.OEUV_PILO_BOOL == false && item.CATE_OEUV_CODE == "STV")
                {
                    modelStateError.FieldName = "Oeuvre";
                    modelStateError.FieldError = "Vous devez cocher oeuvre pilote ou sélectionner une oeuvre de regroupement";
                    return modelStateError;
                }

                if (item.OEUV_ANNE == null)
                {
                    modelStateError.FieldName = "Année";
                    modelStateError.FieldError = "La date de début CV est obligatoire";
                    return modelStateError;
                }

                return modelStateError;

            }
        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByTitreAndReal ; getOeuvreByTitreAndRealisateurPasSur")]
        public List<VMOeuvre> GetOeuvreByTitreAndRealisateur
            (string titre, string stRealisateur, int nbrTitreExist, bool isTalentByOeuvre = false, string strFiltre = "", string idOeuv = "0", bool Sur = true)
        {
            StringBuilder strSQL = new StringBuilder(), strRecherche = new StringBuilder(), strListeDoublon = new StringBuilder();
            string titre2, titre3;
            List<string> szTabReal = new List<string>(), tabTitre, tabTitre2;
            stRealisateur = stRealisateur.FormatSql();
            if (stRealisateur.Contains(","))
            {
                szTabReal = stRealisateur.Trim().Split(',').ToList();
            }
            titre = titre.Replace("' ", "'");
            titre = titre.FormatSql().Replace(",", "").Replace("3D", "").Replace("!", "").Replace("?", "").Trim();
            titre3 = titre;

            if (titre.StartsWith("-") == false)
            {
                tabTitre = titre.Split(new string[] { " - " }, StringSplitOptions.None).ToList();
                titre = tabTitre[0];
            }
            if (titre.StartsWith("(") == false)
            {
                tabTitre = titre.Split('(').ToList();
                titre = tabTitre[0];
            }
            tabTitre2 = titre.Split(new string[] { "chapitre" }, StringSplitOptions.None).ToList();
            titre2 = tabTitre2[0].Trim();
            titre = titre.ToUpper().Replace("Œ", "OE");
            titre = titre.ToUpper().Replace("&", "ET");
            titre3 = titre3.Replace("-", " ").Trim();
            strSQL.AppendLine(" select distinct Oeuvre.OEUV_ID , Oeuvre.CATE_OEUV_CODE , OEUV_TYPE , OEUV_TITR , ");
            strSQL.AppendLine(" OEUV_OPER_CODE , OEUV_AUTE , OEUV_REAL , OEUV_DATE_SORT, OEUV_VISA, OEUV_ANNE ");
            strSQL.AppendLine(" FROM Oeuvre ");
            strSQL.AppendLine($" WHERE (LOWER(Replace(Replace(Replace(OEUV_TITR, 'n°',''), ',',''),'&','et')) like '%{titre.ToLower()}%' or LOWER(Replace(Replace(Replace(Replace(OEUV_TITR, 'n°',''), ',',''), '?',''), '!','')) like '%{titre2.ToLower()}%' or LOWER(Replace(Replace(Replace(Replace(Replace(OEUV_TITR, 'n°',''), ',',''),'- ',''), '?',''), '!','')) like '{titre3.ToLower()}%'");
            strSQL.AppendLine($" or OEUV_TITR like '%{titre.ToLower()}%'");
            strSQL.AppendLine($" or OEUV_TITR like '%{titre3.ToLower()}%')");
            strSQL.AppendLine(" and Oeuvre.CATE_OEUV_CODE in ('LM', 'DSS', 'DCI', 'REM')");
            if (stRealisateur != "")
            {
                if (stRealisateur.Contains(","))
                {
                    strSQL.AppendLine($" AND ( OEUV_REAL IN ('{szTabReal[0].Trim().FormatSql().ToLower() }','{szTabReal[1].Trim().FormatSql().ToLower()}')");
                    strSQL.AppendLine(" or (");
                    foreach (string realItem in szTabReal)
                    {
                        strSQL.AppendLine($" ( OEUV_REAL like ('%{realItem.Trim().FormatSql().ToLower()}%'))");
                        if (szTabReal.IndexOf(realItem) < szTabReal.Count - 1)
                        {
                            strSQL.AppendLine(" or ");
                        }
                    }
                    if (Sur == false)
                    {
                        strSQL.AppendLine(" or (OEUV_REAL is null or OEUV_REAL = '')");
                    }
                }
                else
                {
                    strSQL.AppendLine($" AND ( OEUV_REAL IN ('{stRealisateur.Trim().FormatSql().ToLower()} ')");
                    strSQL.AppendLine($" or ( OEUV_REAL like ('%{stRealisateur.Trim().FormatSql().ToLower()}%')");
                    if (Sur == false)
                    {
                        strSQL.AppendLine(" or (OEUV_REAL is null or OEUV_REAL = '')");
                    }
                }
                strSQL.AppendLine("))");
            }
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Database.SqlQuery<VMOeuvre>(strSQL.ToString()).ToList();
            }
        }

        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "MajOeuvreSortieCine")]
        public void MajOeuvreSortieCine(VMOeuvre vmOeuvre, string dateSortie, string visa, string anneeSortie, EFDbContext _context)
        {
            try
            {
                string ChaineSQL = " UPDATE Oeuvre ";
                ChaineSQL += " SET ";
                ChaineSQL += $" OEUV_DATE_SORT = {dateSortie.ToSqlValue()} ";
                if (string.IsNullOrEmpty(visa) == false)
                {
                    ChaineSQL += $", OEUV_VISA= {visa} ";
                }
                if (string.IsNullOrEmpty(anneeSortie) == false)
                {
                    //NBA 02/06/2022 NE PAS MODIFIER L'année sortie si ce champ est déjà rempli (ce champs ne sera rempli que pour les nouveaux films
                    if(vmOeuvre.OEUV_ANNE == null)
                        ChaineSQL += $", OEUV_ANNE= {anneeSortie} ";
                }
                ChaineSQL += $" WHERE OEUV_ID ={vmOeuvre.OEUV_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            catch (System.Exception ex)
            {
                string str = ex.Message;
                throw;
            }

        }

        public List<VMDataRule> ControleSaisieAvecForcage(VMOeuvre item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {

                VMItemDeleted itemDeleted = null;

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMCategorie_Oeuvre>(item.CATE_OEUV_CODE);
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"La catégorie d'oeuvre sélectionnée est supprimée depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                itemDeleted = _serviceTabRef.TestSuppressionLogique<VMContractant>(item.OEUV_PROD_DROI.ToString());
                if (itemDeleted.IsDeleted)
                {
                    modelStateErrorList.Add(new VMDataRule($"Le contractant courant est supprimé depuis le {itemDeleted.DeleteDate.ToShortDate()}"));
                }

                return modelStateErrorList;
            }
        }


        #region vb6Code
        /*
        Public Function ControleSaisie() As Boolean
    Dim bFilmTV As Boolean
    Dim DateSupp As Date
    Dim OeuvreRegroupee As Boolean
    Dim RegroupementCourant As Boolean
    Dim CategorieRegroup As String
    Dim dtSuppLogique As Date
    Dim Reponse As Long
    Dim OeuvrePilote As String
    On Error GoTo Gestion_err


    ControleSaisie = True

    ReinitCombo Me

    If ControleSaisie And cboCategorie.BoundText = "" Then
        MessageStatus "La categorie est obligatoire", vbRed
        ControleSaisie = False
        cboCategorie.SetFocus
    End If


    If TestSuppressionLogique(cboCategorie, dtSuppLogique) And ControleSaisie Then
        Reponse = MsgBox("Cette catégorie d'oeuvre est supprimée depuis le " & dtSuppLogique & vbLf & _
            "Voulez-vous forcer la sélection ?", vbYesNo, App.ProductName)
        If Reponse = vbYes Then
            ControleSaisie = True
        Else
            ControleSaisie = False
            cboCategorie.SetFocus
        End If
    End If


    If ControleSaisie Then bFilmTV = (RecupChampCbo(cboCategorie, "CATE_OEUV_TYPE") = STI_FITV)

    If ControleSaisie And txtTitre = "" Then
        MessageStatus "Le titre est obligatoire", vbRed
        ControleSaisie = False
        txtTitre.SetFocus
    End If
    If ControleSaisie And bFilmTV And cboDistributeur.BoundText = "" Then
        MessageStatus "Le Distributeur est obligatoire", vbRed
        ControleSaisie = False
        txtTitre.SetFocus
    End If
    ' le producteur initial est obligatoire s'il est affiché à l'écran
    If ControleSaisie And txtProdInit.Visible And txtProdInit.Text = "" Then
        If RecupChampCbo(cboCategorie, "CATE_OEUV_TYPE") = STI_CODE_LIVRE Then
            MessageStatus "L'éditeur initial est obligatoire", vbRed
            ControleSaisie = False
            txtProdInit.SetFocus
        Else
            MessageStatus "Le producteur initial est obligatoire", vbRed
            ControleSaisie = False
            txtProdInit.SetFocus
        End If
    End If


    If ControleSaisie And txtProdCour.Visible And txtProdCour.Text<> "" Then
       DateSupp = 0
        If Not Feuille.coeuvre.ContractantExiste(txtProdCour.Text, DateSupp) Then
            MessageStatus "Ce contractant n'existe pas", vbRed
            ControleSaisie = False
            SSTabOeuvre.Tab = 0
            txtProdInit.SetFocus
        Else
            If DateSupp <> 0 Then
                Reponse = MsgBox("Le contractant courant est supprimé depuis le " & DateSupp & vbLf & _
                    "Voulez-vous forcer la sélection ?", vbYesNo, App.ProductName)
                If Reponse = vbNo Then

                    'SSTabOeuvre.Tab = 2
                    ControleSaisie = False
                    txtProdCour.SetFocus
                End If
            End If
        End If
    End If


    If ControleSaisie And txtRegroupement<> "" Then
        If Not Feuille.coeuvre.OeuvreExiste(txtRegroupement, DateSupp, OeuvreRegroupee, CategorieRegroup, OeuvrePilote) Then
            MessageStatus "Le code de l'oeuvre de regroupement n'existe pas", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf DateSupp <> 0 And DateSupp <= Date Then
            MessageStatus "L'oeuvre de regroupement sélectionnée est supprimée", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf OeuvreRegroupee Then
            MessageStatus "L'oeuvre de regroupement sélectionnée est déjà une oeuvre avec regroupement", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf recOeuvreDependante.RecordCount > 0 Then
            MessageStatus "L'oeuvre courante est déjà une oeuvre de regroupement", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf txtRegroupement.Text = txtID.Text Then
            MessageStatus "L'oeuvre courante ne peut pas être regroupée sur elle-même", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf cboCategorie.BoundText<> CategorieRegroup Then
            MessageStatus "L'oeuvre de regroupement doit être de la même catégorie que l'oeuvre courante", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        ElseIf OeuvrePilote = "N" Then
            MessageStatus "L'oeuvre de regroupement doit être une oeuvre pilote", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
        End If
    End If

    If ControleSaisie And txtRegroupement = "" And chkOeuvrePilote.Value = vbUnchecked And cboCategorie.BoundText = "STV" Then
            MessageStatus "Vous devez cocher oeuvre pilote ou sélectionner une oeuvre de regroupement.", vbRed
            ControleSaisie = False
            txtRegroupement.SetFocus
    End If

    If ControleSaisie And txtDateSuppression<> "" And Not IsDate(STIFormatDate(txtDateSuppression.Text)) Then
       MessageStatus "La date de suppression est incorrecte"
        ControleSaisie = False
        txtDateSuppression.SetFocus
    End If
    If ControleSaisie And txtDateSortie <> "" And Not IsDate(STIFormatDate(txtDateSortie.Text)) Then
        MessageStatus "La date de sortie est incorrecte"
        ControleSaisie = False
        txtDateSortie.SetFocus
    End If
    If ControleSaisie And txtDepotLegal <> "" And Not IsDate(STIFormatDate(txtDepotLegal.Text)) Then
        MessageStatus "La date de dépôt légal est incorrecte"
        ControleSaisie = False
        txtDepotLegal.SetFocus
    End If
    If ControleSaisie And txtAnnee = "" Then
        MessageStatus "La date de début CV est obligatoire"
        ControleSaisie = False
        txtAnnee.SetFocus
    End If
    If ControleSaisie And Not txtAnnee = "" And Not Len(txtAnnee) = 4 And txtAnnee.Text<> "0" Then
        MessageStatus "La date de début CV est incorrecte"
        ControleSaisie = False
        txtAnnee.SetFocus
    End If




Gestion_fin:
    On Error GoTo 0
    Err.Clear
    Screen.MousePointer = vbDefault
Exit Function
Gestion_err:
    Select Case Err.Number
        Case 0
            '
        Case Else
            MessageStatus Err.Number & ":" & Err.Description, Err.Source, vbBlack
    End Select
    Resume Gestion_fin
    Resume
End Function
*/

        #endregion

        public List<VMDataRule> ControleSuppression(VMOeuvre item)
        {
            List<VMDataRule> modelStateErrorList = new List<VMDataRule>();

            using (EFDbContext _context = new EFDbContext())
            {
                if (OeuvreHasEcheance(item.OEUV_ID))
                {
                    //modelStateErrorList.Add(new VMDataRule("Attention cette oeuvre possède des échéances."));
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer une oeuvre ayant des échéances."));
                }
                if (_context.Affaire.Any(m => m.OEUV_ID == item.OEUV_ID))
                {
                    modelStateErrorList.Add(new VMDataRule("Vous ne pouvez pas supprimer une oeuvre ayant des affaires."));
                }
                return modelStateErrorList;
            }
        }
        public VMOeuvre Delete(VMOeuvre item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " UPDATE Oeuvre ";
                ChaineSQL += " SET ";
                ChaineSQL += " OEUV_SUPP = 'O', ";
                ChaineSQL += " OEUV_SUPP_DATE = GETDATE() ";
                ChaineSQL += $" WHERE OEUV_ID ={item.OEUV_ID}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        public void SuppressionPhysique(EFDbContext _context, decimal idOeuvre)
        {
            var listCompteur = _context.Compteur.Where(o => o.OEUV_ID == idOeuvre);
            var queryIds = from c in listCompteur.ToList() select c.CPTR_ID;
            List<decimal> compteurIDs = queryIds.ToList();
            foreach (decimal idCompteur in compteurIDs)
            {
                _context.PS_DELETE_COMPTEUR(idCompteur, SocieteCode);
            }

            _context.PS_DELETE_OEUVRE(idOeuvre, SocieteCode);
        }
        public void SuppressionPhysique(VMOeuvre item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        //Dependances Compteurs
                        var listCompteur = _context.Compteur.Where(o => o.OEUV_ID == item.OEUV_ID);
                        var queryIds = from c in listCompteur.ToList() select c.CPTR_ID;
                        List<decimal> compteurIDs = queryIds.ToList();
                        foreach (decimal idCompteur in compteurIDs)
                        {
                            _context.PS_DELETE_COMPTEUR(idCompteur, SocieteCode);
                        }

                        _context.PS_DELETE_OEUVRE(item.OEUV_ID, SocieteCode);
                        dbContextTransaction.Commit();

                    }
                    catch
                    {
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }
        #region  vb6Code
        /*
Public Sub Suppression()

    On Error GoTo Suppression_Err

    Screen.MousePointer = vbHourglass
    MessageStatus "Supprimer un Oeuvre", vbBlack
    
    If coeuvre.oeuvreHaveEcheance(IdOeuvre) Then
        If MsgBox("Attention cette oeuvre possède des échances êtes vous sur de vouloir la supprimer ?", vbYesNo + vbCritical, App.ProductName) = vbYes Then
            coeuvre.SuppressionOeuvre IdOeuvre
            Call ChargeListeOeuvre
        End If
    Else
        If MsgBox("Etes vous sur de vouloir supprimer cette oeuvre ?", vbYesNo + vbCritical, App.ProductName) = vbYes Then
            coeuvre.SuppressionOeuvre IdOeuvre
            Call ChargeListeOeuvre
        End If
    End If
    MessageStatus "", vbBlack
    
Suppression_fin:
    On Error GoTo 0
    Err.Clear
    Screen.MousePointer = vbDefault
    Exit Sub          
        */
        #endregion
        /// <summary>
        /// List item simple pour combo et autocomplete
        /// </summary>
        /// <returns></returns>
        public List<VMSelectItem> ListeSimple()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string sqlDb = $"SELECT CAST(OEUV_ID As VARCHAR) AS ItemCode, OEUV_TITR AS ItemLabel FROM OEUVRE ORDER BY ItemLabel";
                List<VMSelectItem> lstViewModel = _context.Database.SqlQuery<VMSelectItem>(sqlDb).ToList();
                return lstViewModel;
            }
        }
        public List<VMOeuvre> ListeOeuvrePlurimedia()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string sqlDb = $"SELECT Oeuvre.OEUV_ID,OEUV_TITR,OEUV_REAL,OEUV_AUTE, Oeuvre.CATE_OEUV_CODE, PLURIMEDIA_ID  ";
                sqlDb += " FROM OEUVRE ORDER BY OEUV_TITR";
                List<VMOeuvre> lstViewModel = _context.Database.SqlQuery<VMOeuvre>(sqlDb).ToList();
                return lstViewModel;
            }
        }

        public bool MajIdPlurimedia(decimal oeuvreId, string plurimediaId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                try
                {
                    string sqlDb = $"UPDATE OEUVRE SET PLURIMEDIA_ID='{plurimediaId}' WHERE oeuv_id = {oeuvreId.GetDecimalValue()} ";
                    _context.Database.ExecuteSqlCommand(sqlDb);
                    return true;
                }
                catch (System.Exception ex)
                {
                    string str = ex.Message;
                    return false;
                    throw;
                }
            }
        }
        public string GetTypeOeuvreByCategory(string categorieOeuvre)
        {
            string typeOeuvre = "";
            using (EFDbContext _context = new EFDbContext())
            {
                Categorie_Oeuvre model = _context.Categorie_Oeuvre.FirstOrDefault(c => c.CATE_OEUV_CODE == categorieOeuvre);
                if (model != null)
                {
                    typeOeuvre = model.CATE_OEUV_TYPE;
                }
            }
            return typeOeuvre;
        }

        public List<VMCategorie_Oeuvre> AddSpecialCategories(List<VMCategorie_Oeuvre> listCateg, EnumListMode listMode = EnumListMode.ListOeuvre)
        {
            if (listCateg.Any(c => c.CATE_OEUV_CODE == CST_Oeuvres.STI_TOUTES) == false)
            {
                // Ajouter la catégorie toutes au début
                listCateg.Insert(0, new VMCategorie_Oeuvre() { CATE_OEUV_CODE = CST_Oeuvres.STI_TOUTES, CATE_OEUV_LIBE = CST_Oeuvres.STI_TOUTES_LIB });
            }
            if (listCateg.Any(c => c.CATE_OEUV_CODE == CST_Oeuvres.STI_SUPPRIME) == false)
            {
                // Ajouter la catégorie oeuvres supprimées à la fin
                listCateg.Add(new VMCategorie_Oeuvre() { CATE_OEUV_CODE = CST_Oeuvres.STI_SUPPRIME, CATE_OEUV_LIBE = CST_Oeuvres.STI_SUPPRIME_LIB });
            }
            return listCateg;
        }

        public string OeuvreTitre(EFDbContext _context, decimal? idOeuvre, ref decimal? ContractantCourant, ref string Categorie)
        {
            Oeuvre unViewModel = new Oeuvre();
            decimal? Contc;
            string valeurDeRetour = null;
            if (idOeuvre != null || idOeuvre != 0)
            {
                unViewModel = _context.Oeuvre.FirstOrDefault(c => c.OEUV_ID == idOeuvre);
                if (unViewModel != null)
                {
                    Contc = unViewModel.OEUV_PROD_DROI;
                    Categorie = unViewModel?.CATE_OEUV_CODE;
                    valeurDeRetour = unViewModel.OEUV_TITR;
                }
                else
                {
                    Contc = null;
                    valeurDeRetour = "";
                }
            }
            else
            {
                Contc = null;
                valeurDeRetour = "";
            }
            ContractantCourant = Contc;
            return valeurDeRetour;
        }

        public VMOeuvre UneOeuvre(decimal? idOeuvre)
        {
            if (idOeuvre == null || idOeuvre == 0)
                return null;
            using (EFDbContext _context = new EFDbContext())
            {
                Oeuvre model = _context.Oeuvre.FirstOrDefault(o => o.OEUV_ID == idOeuvre);
                VMOeuvre viewModel = _mappingContext.GetViewModel<Oeuvre, VMOeuvre>(model);
                return viewModel;
            }
        }
        public VMOeuvre Detail(decimal? idOeuvre)
        {
            if (idOeuvre == null || idOeuvre == 0)
                return null;

            using (EFDbContext _context = new EFDbContext())
            {
                Oeuvre model = _context.Oeuvre.FirstOrDefault(o => o.OEUV_ID == idOeuvre);
                VMOeuvre viewModel = _mappingContext.GetViewModel<Oeuvre, VMOeuvre>(model);

                // Mémoriser  l'ancien producteur courant pour éventuellement pouvoir écrire dans l'historique
                viewModel.OEUV_PROD_DROI_OLD = viewModel.OEUV_PROD_DROI;

                // Mémoriser  l'ancien titre pour éventuellement pouvoir écrire dans l'historique
                viewModel.OEUV_TITR_OLD = viewModel.OEUV_TITR;

                // Compléter les infos autres
                if (viewModel.OEUV_REGR != null)
                {
                    Oeuvre modelRegoup = _context.Oeuvre.FirstOrDefault(o => o.OEUV_ID == viewModel.OEUV_REGR);
                    viewModel.OEUV_REGR_TITRE = modelRegoup?.OEUV_TITR;
                }
                // Producteur initial
                if (viewModel.OEUV_PROD_INIT != null)
                {
                    Contractant modelCOntractantInit = _context.Contractant.FirstOrDefault(t => t.CONT_ID == viewModel.OEUV_PROD_INIT);
                    viewModel.OEUV_PROD_INIT_NOM = modelCOntractantInit?.CONT_NOM;
                }
                // Producteur Courant
                if (viewModel.OEUV_PROD_DROI != null)
                {
                    Contractant modelCOntractantCourant = _context.Contractant.FirstOrDefault(t => t.CONT_ID == viewModel.OEUV_PROD_DROI);
                    viewModel.OEUV_PROD_DROI_NOM = modelCOntractantCourant?.CONT_NOM;
                }
                // Si l'oeuvre ets utilisée dans une ffaire ou pas
                viewModel.IsOeuvreDansAffaire = _isOeuvreDansAffaire(_context, viewModel.OEUV_ID);

                // Est ce que l'utilsiateur a le droit Muter ?
                viewModel.UserHasDroitMuter = CurrentUser.DroitDomaines.Contains(CST_Droits.STI_DROIT_MUTER);

                //Recuperer le dossier archive finance de l'oeuvre
                ServiceArchiveDossier _serviceArchiveDossier = new ServiceArchiveDossier(CurrentUser);
                if (idOeuvre != null)
                    viewModel.Dossier_Archive_Financement = _serviceArchiveDossier.UnDossierFinancement(idOeuvre.GetDecimalValue());
                return viewModel;
            }
        }
        public bool _isOeuvreDansAffaire(EFDbContext context, decimal? idOeuvre)
        {
            if (idOeuvre == null || idOeuvre == 0)
                return false;
            return context.Affaire.Any(a => a.OEUV_ID == idOeuvre);
        }
        /// <summary>
        /// Joue le rôle de AjoutOeuvre et ModifOeuvre
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        public VMOeuvre SaveOeuvre(VMOeuvre viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set Char(1) Boolean Fields
                        viewModel.OEUV_PILO = viewModel.OEUV_PILO_BOOL.ToStrBool();
                        viewModel.OEUV_SUPP = viewModel.OEUV_SUPP_BOOL.ToStrBool();

                        Oeuvre model = null;
                        if (viewModel.IsNewOeuvre)
                        {
                            viewModel.OEUV_ID = ServiceIdentification.IdentifiantOeuvre(_context, DateTime.Now.Year);
                            model = GetModelForInsert<VMOeuvre, Oeuvre>(_context, viewModel);
                            model.OEUV_DATE_CREA = DateTime.Now;
                        }
                        else
                        {
                            model = _context.Oeuvre.FirstOrDefault(item => item.OEUV_ID == viewModel.OEUV_ID);

                            // MCA / SST  13/04/2018
                            // Ticket 352 
                            ServiceAffaire serviceAffaire = new ServiceAffaire(CurrentUser);
                            ServiceCompteurs serviceCompteur = new ServiceCompteurs(CurrentUser);
                            ServiceReferenceCv serviceReferenceCv = new ServiceReferenceCv(CurrentUser);


                            if (model.OEUV_TITR != viewModel.OEUV_TITR)
                            {
                                serviceAffaire.MAJTitreOeuvre(_context, viewModel.OEUV_ID, viewModel.OEUV_TITR);
                                serviceCompteur.MAJTitreOeuvre(_context, viewModel.OEUV_ID, viewModel.OEUV_TITR);

                            }
                            //NBA 22/06/2021 mise a jour de categorie oeuvre dans l'affaire et dans ref cv
                            if (model.CATE_OEUV_CODE != viewModel.CATE_OEUV_CODE)
                            {

                                serviceAffaire.MAJCategorieOeuvre(_context, viewModel.OEUV_ID, viewModel.CATE_OEUV_CODE);
                                serviceReferenceCv.MAJCategorieOeuvre(_context, viewModel.OEUV_ID, viewModel.CATE_OEUV_CODE);
                            }
                            model = GetModelForUpdate<VMOeuvre, Oeuvre>(_context, viewModel, model);

                        }
                        
                       

                        model.OEUV_DATE_MODI = DateTime.Now;
                        model.OEUV_OPER_CODE = CurrentUser.UserLogin;
                        //*********************************************************************************************
                        model.CATE_OEUV_CODE = viewModel.CATE_OEUV_CODE;
                        _context.SaveChanges();

                        // Ajout du titre
                        if (viewModel.InsertHistoTitre)
                            _ajoutTitre(_context, viewModel.OEUV_ID, viewModel.OEUV_TITR_OLD, viewModel.OEUV_OPER_CODE);

                        // Ajout du producteur
                        if (viewModel.InsertHistoProducteur)
                            _ajoutProducteur(_context, viewModel.OEUV_ID, viewModel.OEUV_PROD_DROI_OLD, viewModel.OEUV_OPER_CODE);

                        // Récupérer le viewModel final
                        viewModel = _mappingContext.GetViewModel<Oeuvre, VMOeuvre>(model);

                        // Ajout des indexes
                        _ajoutIndex(_context, viewModel.OEUV_TITR, viewModel.OEUV_ID);


                        // Sauvegarde finale dans la base de donnéers
                        _context.SaveChanges();

                        //Commit de la transaction
                        dbContextTransaction.Commit();

                        return viewModel;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void _ajoutTitre(EFDbContext _context, decimal idOeuvre, string libelle, string operateur)
        {
            VMHistorique_Titre viewModel = new VMHistorique_Titre()
            {
                HIST_TITR_LIBE = libelle,
                HIST_TITR_DATE_CREA = DateTime.Now,
                HIST_TITR_OPER_CODE = operateur,
                OEUV_ID = idOeuvre
            };
            Historique_Titre model = GetModelForInsert<VMHistorique_Titre, Historique_Titre>(_context, viewModel);
            _context.SaveChanges();
        }
        private void _ajoutProducteur(EFDbContext _context, decimal idOeuvre, decimal? producteur, string operateur)
        {
            VMHistorique_Producteur viewModel = new VMHistorique_Producteur()
            {
                CONT_ID = producteur,
                HIST_PROD_DATE_CREA = DateTime.Now,
                HIST_PROD_OPER_CODE = operateur,
                OEUV_ID = idOeuvre
            };
            Historique_Producteur model = GetModelForInsert<VMHistorique_Producteur, Historique_Producteur>(_context, viewModel);
            _context.SaveChanges();
        }

        private void _ajoutIndex(EFDbContext _context, string strNom = "", decimal idOeuvre = 0)
        {
            List<string> tabIndex = new List<string>();
            string strSQL = $"DELETE FROM Idx_Oeuvre WHERE IDX_OEUV_ID={idOeuvre}";
            // 'suppression des anciens index
            _context.Database.ExecuteSqlCommand(strSQL);

            tabIndex = RecupMotSigni(_context, strNom, "OEUV");
            if (tabIndex == null || tabIndex.Any() == false)
                return;
            //' ajout des nouveaux index
            foreach (string idx in tabIndex)
            {
                _context.Database.ExecuteSqlCommand($"INSERT INTO Idx_Oeuvre (IDX_OEUV_MOT,IDX_OEUV_ID) VALUES('{idx}',{idOeuvre})");
            }
        }
        public bool OeuvreExiste(EFDbContext _context, decimal? idOeuvre, ref decimal? contractantCourant,
            ref DateTime? dateSupp, ref bool isOeuvreRegroupee, ref string categorie, ref string oeuvrePilote)
        {
            bool valRetoure = false;
            //' prend l'id d'une oeuvre et renvoi :
            //' - true ou false si l'oeuvre existe ou non
            //' - la date de suppression si elle existe
            //' - oeuvreRegroupee=true si l'oeuvre possede un code de regroupement
            string strSql = $"SELECT OEUV_ID,OEUV_SUPP_DATE,OEUV_REGR,CATE_OEUV_CODE,OEUV_PILO FROM Oeuvre WHERE OEUV_ID='{idOeuvre}'";
            Oeuvre ViewModelOeuvre = _context.Database.SqlQuery<Oeuvre>(strSql).FirstOrDefault();
            if (ViewModelOeuvre != null)
            {
                valRetoure = true;

                if (ViewModelOeuvre.OEUV_SUPP_DATE != null)
                {
                    dateSupp = ViewModelOeuvre.OEUV_SUPP_DATE;
                }

                isOeuvreRegroupee = (ViewModelOeuvre.OEUV_REGR != null);
                categorie = ViewModelOeuvre.CATE_OEUV_CODE;
                oeuvrePilote = (ViewModelOeuvre.OEUV_PILO == null ? ViewModelOeuvre.OEUV_PILO : CST_Common.STI_NON);
            }
            else
            {
                valRetoure = false;
                dateSupp = null;
                isOeuvreRegroupee = false;
                categorie = "";
                oeuvrePilote = CST_Common.STI_NON;



            }
            return valRetoure;
        }



        public List<VMHistorique_Producteur> Oeuvre_ListeHistProducteur(decimal? idOeuvre)
        {
            List<VMHistorique_Producteur> listHistProducteur = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $" SELECT HIST_PROD_ID, OEUV_ID, P.CONT_ID, C.CONT_NOM, ";
                szSQL += " HIST_PROD_DATE_CREA, HIST_PROD_OPER_CODE ";
                szSQL += " FROM ";
                szSQL += " Historique_Producteur AS P ";
                szSQL += " INNER JOIN Contractant AS C on C.CONT_ID=P.CONT_ID";
                szSQL += " WHERE ";
                szSQL += $" OEUV_ID={idOeuvre}";
                szSQL += $" ORDER BY P.HIST_PROD_DATE_CREA";

                listHistProducteur = _context.Database.SqlQuery<VMHistorique_Producteur>(szSQL)?.ToList();
                return listHistProducteur;
            }
        }
        public List<VMHistorique_Titre> Oeuvre_ListeHistTitre(decimal? idOeuvre)
        {
            List<VMHistorique_Titre> listHistTitre = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $" SELECT HIST_TITR_ID, OEUV_ID, HIST_TITR_LIBE, ";
                szSQL += " HIST_TITR_DATE_CREA, HIST_TITR_OPER_CODE ";
                szSQL += " FROM ";
                szSQL += " Historique_Titre ";
                szSQL += " WHERE ";
                szSQL += $" OEUV_ID={idOeuvre}";
                szSQL += $" ORDER BY HIST_TITR_DATE_CREA";

                listHistTitre = _context.Database.SqlQuery<VMHistorique_Titre>(szSQL)?.ToList();
                return listHistTitre;
            }
        }
        public bool HasOeuvreDependante(decimal? IdOeuvre)
        {
            List<VMOeuvreDependante> listItem = ListOeuvre_Dependantes(IdOeuvre);
            return listItem != null && listItem.Any();
        }
        public bool OeuvreHasEcheance(decimal? IdOeuvre)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Echeance.Any(e => e.OEUV_ID == IdOeuvre);
            }
        }
        public List<VMOeuvreDependante> ListOeuvre_Dependantes(decimal? idOeuvre)
        {
            List<VMOeuvreDependante> listItem = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $" SELECT OEUV_ID, OEUV_TITR, CATE_OEUV_CODE, OEUV_TYPE ";
                szSQL += " FROM Oeuvre ";
                szSQL += $" WHERE OEUV_ID IN (SELECT OEUV_ID FROM OEUVRE WHERE OEUV_REGR={idOeuvre}) ";

                listItem = _context.Database.SqlQuery<VMOeuvreDependante>(szSQL)?.ToList();
                return listItem;
            }
        }

        public void Delete_HistoTitre(decimal histItemId)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Historique_Titre item = _context.Historique_Titre.FirstOrDefault(i => i.HIST_TITR_ID == histItemId);
                if (item == null)
                    return;
                _context.Historique_Titre.Remove(item);
                _context.SaveChanges();
            }

        }

        public VMOeuvreInfo GetOeuvreInfo(string idOeuvre)
        {
            VMOeuvreInfo item = null;
            List<VMOeuvreInfo> listItem = null;
            using (EFDbContext _context = new EFDbContext())
            {
                string szSQL = $" SELECT ";
                szSQL += " (CASE CONT.CONT_TYPE WHEN 'S' THEN CONT.CONT_NOM ELSE CONT.CIVI_CODE + ' ' + ";
                szSQL += " CONT.CONT_PREN + ' ' + CONT.CONT_NOM END) AS CONT_NOM,";
                szSQL += " ADRE.ADRE_ADR1 AS CONT_ADR1, ";
                szSQL += " ADRE.ADRE_ADR2 AS CONT_ADR2,";
                szSQL += " ADRE.ADRE_ADR3 AS CONT_ADR3,";
                szSQL += " ADRE.ADRE_CP AS CONT_CODE_POSTAL, ";
                szSQL += " ADRE.ADRE_VILL AS CONT_VILLE, ";
                szSQL += " PAYS.PAYS_LIBE AS CONT_NOM_PAYS,";
                szSQL += " ADRE.ADRE_CORR AS DESTINATAIRE";
                szSQL += " FROM OEUVRE";
                szSQL += " LEFT JOIN CONTRACTANT CONT ON CONT.CONT_ID = OEUVRE.OEUV_PROD_DROI";
                szSQL += " LEFT JOIN ADRESSE ADRE ON ADRE.CONT_ID = CONT.CONT_ID AND TYPE_ADRE_CODE = 'COR'";
                szSQL += " LEFT JOIN PAYS ON PAYS.PAYS_CODE = ADRE.PAYS_CODE";
                szSQL += $" WHERE OEUV_ID = {idOeuvre}";

                listItem = _context.Database.SqlQuery<VMOeuvreInfo>(szSQL)?.ToList();
                if (listItem.Any())
                {
                    item = listItem.FirstOrDefault();
                }
                return item;
            }
        }

        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "TitreIsExist")]
        public int TitreIsExist(string stTitre, string typeOeuvre = "", string strTalent = "", string strFiltre = "", string idOeuv = "0")
        {
            string szSQL = "";
            string titre = stTitre.FormatSql();
            string titrexml = titre;
            //vérifier si le titre n'est pas composé d'un seule mot
            //titre = Trim(LCase(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(Replace(titre, "ê", "e"), "è", "e"), "é", "e"), "ô", "o"), "î", "i"), "î", "i"), "à", "a"), "â", "a"), "?", ""), "!", "")))
            titre = titre.ElimineAccents();

            string[] tabTitre = titre.Split(' ');
            List<VMOeuvre> listItem = null;
            using (EFDbContext _context = new EFDbContext())
            {
                if (tabTitre.Length > 0)
                {
                    titre = titre.Replace("' ", "'");
                    //titre = titre.Trim(titre.Replace(titre.Replace(titre.Replace(titre.Replace(",", ""), "3D", ""), "!", ""), "?", ""));

                    titre = Regex.Replace(titre, "[,|3D|!|?]", "");
                    string titre3 = titre;
                    if (titre.PadLeft(1) != "-")
                    {
                        tabTitre = titre.Split('-');
                        titre = tabTitre[0];
                    }
                    if (titre.PadLeft(1) != "(")
                    {
                        tabTitre = titre.Split('(');
                        titre = tabTitre[0];
                    }
                    string titre2 = "";
                    string[] tabTitre2 = new string[] { };
                    string[] seprators = new String[] { "chapitre" };
                    tabTitre2 = titre.Split(seprators, StringSplitOptions.RemoveEmptyEntries);
                    if (tabTitre2.Length == 0 || string.IsNullOrWhiteSpace(titre))
                    {
                        return 0; // titre vide une fois nettoyé (ex. "(version restaurée)") : rien à chercher
                    }
                    titre2 = tabTitre2[0].Trim();

                    titre = titre.ToUpper().Replace("Œ", "OE");

                    titre = titre.ToUpper().Replace("&", "ET");

                    titre3 = titre3.Replace("-", " ").Trim();

                    szSQL += "select distinct O.OEUV_ID as ID, O.CATE_OEUV_CODE as Categorie, O.OEUV_TYPE as Type, O.OEUV_TITR as Titre,  O.OEUV_OPER_CODE as Operateur, O.OEUV_AUTE as Auteur, ";
                    szSQL += $" O.OEUV_REAL as Realisateur, O.OEUV_DATE_SORT, O.OEUV_VISA, O.OEUV_ANNE, T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren as nomTale  FROM AFFAIRE A ";
                    szSQL += $" INNER JOIN Oeuvre O ON A.OEUV_ID = O.OEUV_ID  ";
                    szSQL += $" INNER JOIN Talent T ON A.TALE_ID = T.Tale_ID ";
                    szSQL += $" WHERE (lower(O.OEUV_TITR) like lower('%{titrexml}%')) or ";
                    szSQL += $" LOWER(Replace(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''),'&','et')) ";
                    szSQL += $"like Lower('%{titre}%') or LOWER(Replace(Replace(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''), ";
                    szSQL += $"  '?',''), '!','')) like Lower('%{titre2}%') or LOWER(Replace(Replace(Replace";
                    szSQL += $"(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''),'- ',''), '?',''), '!','')) like Lower('{titre3}%')";
                    szSQL += $" or [dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)  like Lower('%{titre}%')";
                    szSQL += $" or [dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)  like Lower('%{titre3}%')";
                    szSQL += $" or {TitreSansAccentSql("O.OEUV_TITR", titrexml)}";

                }
                else
                {

                    szSQL += "select distinct O.OEUV_ID as ID, O.CATE_OEUV_CODE as Categorie, O.OEUV_TYPE as Type, O.OEUV_TITR as Titre, ";
                    szSQL += "O.OEUV_OPER_CODE as Operateur, O.OEUV_AUTE as Auteur, ";
                    szSQL += $" O.OEUV_REAL as Realisateur, O.OEUV_DATE_SORT, O.OEUV_VISA, O.OEUV_ANNE, T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren as nomTale  FROM AFFAIRE A ";
                    szSQL += $" INNER JOIN Oeuvre O ON A.OEUV_ID = O.OEUV_ID  ";
                    szSQL += $" INNER JOIN Talent T ON A.TALE_ID = T.Tale_ID ";
                    szSQL += $" WHERE  [dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)  = Lower('{titre}')";
                    szSQL += $" or LOWER(REPLACE(REPLACE(O.OEUV_TITR, '.', ''), ',', '')) = Lower(Replace(Replace({titre}, '.', ''), ',', '')) ";
                }
                if (typeOeuvre.ToLower() != "série")
                {
                    szSQL += " and O.CATE_OEUV_CODE in ('LM', 'DSS', 'DCI', 'REM')";
                }
                else
                {
                    szSQL += " and O.CATE_OEUV_CODE = 'STV'";
                }
                listItem = _context.Database.SqlQuery<VMOeuvre>(szSQL)?.ToList();
                return listItem.Count();
            }

        }

        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByIdPlurimedia")]
        public List<VMOeuvre> GetOuvreByIdPlurimedia(string idPlurimedia)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder szSQL = new StringBuilder();

                szSQL.AppendLine("SELECT OEUV_ID,OEUV_TITR,OEUV_REAL,OEUV_AUTE, Oeuvre.CATE_OEUV_CODE, Plurimedia_ID FROM Oeuvre ");
                szSQL.AppendLine($" WHERE Plurimedia_ID = '{idPlurimedia}' or Plurimedia_ID like '{idPlurimedia},%'");
                szSQL.AppendLine($" or Plurimedia_ID like '%, {idPlurimedia},%' or Plurimedia_ID like '%, {idPlurimedia}'");
                szSQL.AppendLine($" or Plurimedia_ID like '%,{idPlurimedia},%' or Plurimedia_ID like '%,{idPlurimedia}'");



                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(szSQL.ToString())?.ToList();
                return listItem;
            }

        }

        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByTitreAndReal")]
        /// <summary>
        /// Batch Diff. TV : condition SQL « titre GDM contient le titre du fichier », sans accent, sans casse et
        /// sans différence d'apostrophe (’ dans GDM, ' dans le fichier). titreSql : titre déjà passé par FormatSql.
        /// </summary>
        private static string TitreSansAccentSql(string colonne, string titreSql)
        {
            // Même nettoyage que FN_ElimineAccentSQL (accents, ? ! . : supprimés, - remplacé par un espace)
            string titreSansAccent = (titreSql ?? "").Replace(":", "").ElimineAccents();
            return $"REPLACE(REPLACE(REPLACE([dbo].[FN_ElimineAccentSQL]({colonne}), NCHAR(8217), ''''), NCHAR(8216), ''''), '`', '''') like '%{titreSansAccent}%'";
        }

        public List<VMOeuvre> GetOeuvreByTitreAndReal(string titre, string titrePossible, string catOeuvre, string stRealisateur, string stTypeProg, string stSaison)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<VMOeuvre> listOeuvre = new List<VMOeuvre>();

                StringBuilder strSQL = new StringBuilder();

                string[] szTabReal = new string[] { };
                string saison = "";

                stRealisateur = stRealisateur.FormatSql();
                szTabReal = stRealisateur.Trim().Split(',');

                titre = titre.FormatSql();
                titrePossible = titrePossible.FormatSql();

                if (!String.IsNullOrEmpty(titrePossible))
                {
                    strSQL.AppendLine("SELECT Distinct Oeuvre.OEUV_ID,OEUV_TITR, Oeuvre.CATE_OEUV_CODE, OEUV_REAL,OEUV_AUTE FROM Oeuvre JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                    strSQL.AppendLine($" WHERE ((OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)}) or OEUV_TITR like '%{titrePossible}%'");
                    strSQL.AppendLine($" or [dbo].[FN_ElimineAccentSQL](Oeuvre.OEUV_TITR) like '%{titre.ElimineAccents().ToLower()}%') ");
                    strSQL.AppendLine($" and(OEUV_PILO = 'N' or OEUV_PILO is null) and Oeuvre.CATE_OEUV_CODE = '{catOeuvre}'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");
                }
                else
                {
                    strSQL.AppendLine("SELECT Distinct Oeuvre.OEUV_ID,OEUV_TITR, Oeuvre.CATE_OEUV_CODE, OEUV_REAL,OEUV_AUTE FROM Oeuvre JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                    strSQL.AppendLine($" WHERE (OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)})");
                    strSQL.AppendLine($" or [dbo].[FN_ElimineAccentSQL](Oeuvre.OEUV_TITR) like '%{titre.ElimineAccents().ToLower()}%'");
                    strSQL.AppendLine($" and  (OEUV_PILO = 'N' or OEUV_PILO is null) and Oeuvre.CATE_OEUV_CODE = '{catOeuvre}'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");
                }
                if (stTypeProg == "Série")
                {
                    strSQL.AppendLine(" AND  Oeuvre.cate_oeuv_code = 'STV'");
                    if (!String.IsNullOrEmpty(stSaison))
                    {
                        saison = "saison " + stSaison;
                        if (stSaison != "0" && stSaison != "1" && !String.IsNullOrEmpty(stSaison))
                        {
                            strSQL.AppendLine($" AND  LOWER(Oeuvre.OEUV_TITR) like '%{saison}%'");
                        }
                        else
                        {
                            strSQL.AppendLine($" AND  ((Lower(Oeuvre.OEUV_TITR) like '%saison 1%') or (Lower(Oeuvre.OEUV_TITR) Not like '%saison%'))");
                        }
                    }
                }
                strSQL.AppendLine(" order by Oeuvre.OEUV_ID");
                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(strSQL.ToString())?.ToList();
                return listItem;
            }
        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByTitreAndTalent")]
        public bool IsOeuvreByTitreAndTalentExist(string titre, string stNomTalent, string stPrenomTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                StringBuilder strSQLReal = new StringBuilder();
                string strSQLG = "";
                string titre3 = "";

                titre = titre.Replace("' ", "'");
                titre = Regex.Replace(titre.FormatSql(), "[,|3D|!|?]", "");
                titre = titre.Replace("!", "");
                titre3 = titre;
                if (string.IsNullOrWhiteSpace(titre))
                {
                    return false;
                }
                string[] tabTitre = new string[] { };
                if (titre.Substring(0, 1) != "-")
                {
                    tabTitre = titre.Split('-');
                    titre = tabTitre[0];
                }
                if (titre.Substring(0, 1) != "(")
                {
                    tabTitre = titre.Split('(');
                    titre = tabTitre[0];
                }
                string titre2 = "";
                string[] tabTitre2 = new string[] { };
                string[] seprators = new String[] { "chapitre" };
                tabTitre2 = titre.Split(seprators, StringSplitOptions.RemoveEmptyEntries);
                if (tabTitre2.Length == 0 || string.IsNullOrWhiteSpace(titre))
                {
                    return false; // titre vide une fois nettoyé : rien à chercher
                }
                titre2 = tabTitre2[0].Trim();
                titre = titre.ToUpper().Replace("Œ", "OE");
                titre = titre.ToUpper().Replace("&", "ET");
                titre3 = titre3.Replace("-", " ").Trim();

                strSQL.AppendLine("select distinct O.OEUV_ID as ID, O.CATE_OEUV_CODE as Categorie, O.OEUV_TYPE as Type, O.OEUV_TITR as Titre,  O.OEUV_OPER_CODE as Operateur, O.OEUV_AUTE as Auteur, ");
                strSQL.AppendLine(" O.OEUV_REAL as Realisateur, O.OEUV_DATE_SORT, O.OEUV_VISA, O.OEUV_ANNE , T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren as nomTale FROM AFFAIRE A ");
                strSQL.AppendLine(" INNER JOIN Oeuvre O ON A.OEUV_ID = O.OEUV_ID  ");
                strSQL.AppendLine(" INNER JOIN Talent T ON A.TALE_ID = T.Tale_ID ");
                strSQL.AppendLine($" WHERE (LOWER(Replace(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''),'&','et')) like '%{titre.ToLower()}%' ");
                strSQL.AppendLine($" or LOWER(Replace(Replace(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''), '?',''), '!','')) like '%{titre2.ToLower()}%'");
                strSQL.AppendLine($" or LOWER(Replace(Replace(Replace(Replace(Replace(O.OEUV_TITR, 'n°',''), ',',''),'- ',''), '?',''), '!','')) like '{titre3.ToLower()}%'");
                strSQL.AppendLine($" or  [dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)   like '%{titre.ToLower()}%'");
                strSQL.AppendLine($" or [dbo].[FN_ElimineAccentSQL](O.OEUV_TITR)  like '%{titre3.ToLower()}%')");
                strSQL.AppendLine(" and O.CATE_OEUV_CODE in ('LM', 'DSS', 'DCI', 'REM', 'STV')");

                string strNomPrenomTale = "";
                string strPrenomNomTale = "";
                if (stNomTalent != "")
                {
                    strNomPrenomTale = stNomTalent.FormatSql() + " " + stPrenomTalent.FormatSql();
                    strPrenomNomTale = stPrenomTalent.FormatSql() + " " + stNomTalent.FormatSql();
                    strSQLReal.AppendLine($" and (LOWER(T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren) like '%{strNomPrenomTale.Trim().ToLower()}%' ");
                    strSQLReal.AppendLine($" or UPPER(T.Tale_PSEU_Pren  + ' ' + T.Tale_PSEU_Nom) like '%{strNomPrenomTale.Trim().ToUpper()}%'");
                    strSQLReal.AppendLine($" or [dbo].[FN_ElimineAccentSQL](T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren) like '%{strNomPrenomTale.ElimineAccents().Trim().ToUpper()}%' ");
                    strSQLReal.AppendLine($" or [dbo].[FN_ElimineAccentSQL](T.Tale_PSEU_Nom + ' ' + T.Tale_PSEU_Pren) like '%{strNomPrenomTale.ElimineAccents().Trim().ToLower()}%'");
                    strSQLReal.AppendLine($" or [dbo].[FN_ElimineAccentSQL](O.OEUV_AUTE) like '%{strNomPrenomTale.ElimineAccents().Trim().ToLower()}%'");
                    strSQLReal.AppendLine($" or [dbo].[FN_ElimineAccentSQL](O.OEUV_REAL) like '%{strNomPrenomTale.ElimineAccents().Trim().ToUpper()}%')");
                }

                strSQLG = strSQL.ToString() + strSQLReal.ToString();
                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(strSQLG)?.ToList();
                return listItem.Any();

            }
        }
        [BatchMethod(STIClass = "frmListeCompteurs", Vb6Function = "getCategorieOeuvre")]
        public string GetCategorieOeuvre(string categorie)
        {
            string myCat = "";
            switch (categorie.ToLower())
            {
                case "film":
                    myCat = "LM";
                    break;
                case "long métrage":
                    myCat = "LM";
                    break;
                case "court métrage":
                    myCat = "CM";
                    break;
                case "téléfilm":
                    myCat = "TV";
                    break;
                case "série":
                    myCat = "STV";
                    break;
                case "théatre":
                    myCat = "TTH";
                    break;
                case "dessin animé":
                    myCat = "DSS";
                    break;
                case "documentaire":
                    myCat = "DTV";
                    break;
            }
            return myCat;
        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByTitreAndRealSur")]
        public List<VMOeuvre> GetOeuvreByTitreAndRealSur(string titre, string titrePossible, string catOeuvre,
            string stRealisateur, string stTypeProg, string stSaison)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                string[] szTabReal = new string[] { };
                int x = 0;
                string saison = "";

                stRealisateur = stRealisateur.FormatSql();
                if (stRealisateur.Contains(","))
                {
                    szTabReal = stRealisateur.Trim().Split(',');
                }
                titre = titre.FormatSql();
                titrePossible = titrePossible.FormatSql();
                if (!String.IsNullOrEmpty(titrePossible))
                {
                    strSQL.AppendLine("SELECT Distinct Oeuvre.OEUV_ID,OEUV_TITR, Oeuvre.CATE_OEUV_CODE, OEUV_REAL,OEUV_AUTE FROM Oeuvre JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                    strSQL.AppendLine($" WHERE (OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)}) or OEUV_TITR like '%{titrePossible}%'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");

                }
                else
                {
                    strSQL.AppendLine("SELECT Distinct Oeuvre.OEUV_ID,OEUV_TITR, Oeuvre.CATE_OEUV_CODE, OEUV_REAL,OEUV_AUTE FROM Oeuvre JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID ");
                    strSQL.AppendLine($" WHERE (OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)})");
                    strSQL.AppendLine($" and  (OEUV_PILO = 'N' or OEUV_PILO is null) and Oeuvre.CATE_OEUV_CODE = '{catOeuvre}'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");



                }
                if (!String.IsNullOrEmpty(stRealisateur))
                {
                    if (stRealisateur.Contains(","))
                    {

                        strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{szTabReal[0].Trim().ElimineAccents().ToLower()}','{szTabReal[1].Trim().ElimineAccents().ToLower()}')");
                        strSQL.AppendLine(" or (");
                        for (x = 0; x < szTabReal.Length; x++)
                        {

                            strSQL.AppendLine($" ([dbo].[FN_ElimineAccentSQL](OEUV_REAL)  like ('%{szTabReal[x].Trim().ElimineAccents().ToLower()}%'))");
                            if (x < szTabReal.Length - 1) { strSQL.AppendLine(" or "); }
                        }

                        strSQL.AppendLine("))");
                    }
                    else
                    {
                        strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{stRealisateur.Trim().ElimineAccents().ToLower()}')");
                        strSQL.AppendLine($" or ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) like ('%{stRealisateur.Trim().ElimineAccents().ToLower()}%')))");

                    }
                }
                if (stTypeProg == "Série")
                {
                    strSQL.AppendLine(" AND  Oeuvre.cate_oeuv_code = 'STV'");
                    if (!String.IsNullOrEmpty(stSaison))
                    {
                        saison = "saison " + stSaison;
                        if (stSaison != "0" && stSaison != "1" && !String.IsNullOrEmpty(stSaison))
                        {
                            strSQL.AppendLine($" AND  LOWER(Oeuvre.OEUV_TITR) like '%{saison}%'");
                        }
                        else
                        {
                            strSQL.AppendLine($" AND  ((Lower(Oeuvre.OEUV_TITR) like '%saison 1%') or (Lower(Oeuvre.OEUV_TITR) Not like '%saison%'))");
                        }
                    }
                }
                strSQL.AppendLine(" order by Oeuvre.OEUV_ID");




                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(strSQL.ToString())?.ToList();
                return listItem;
            }

        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getOeuvreByTitreAndRealAndAuteur")]
        public List<VMOeuvre> GetOeuvreByTitreAndRealAndAuteur(string titre, string titrePossible, string Acteurs, string catOeuvre,
            bool isTalentOeuvre, string stRealisateur, string stAllActeurs, string stTypeProg, string stSaison)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                string[] szTabReal = new string[] { };
                string[] szTabActeurs = new string[] { };
                int x = 0;
                string saison = "";
                stRealisateur = stRealisateur.FormatSql();
                if (stRealisateur.Contains(","))
                {
                    szTabReal = stRealisateur.Trim().Split(',');
                }
                if (Acteurs.Contains(","))
                {
                    szTabActeurs = Acteurs.Trim().Split(',');
                }
                titre = titre.FormatSql();
                titrePossible = titrePossible.FormatSql();
                if (String.IsNullOrEmpty(titrePossible))
                {
                    strSQL.AppendLine("SELECT distinct Oeuvre.OEUV_ID,OEUV_TITR,OEUV_REAL,OEUV_AUTE, Oeuvre.CATE_OEUV_CODE ");
                    strSQL.AppendLine(" FROM Oeuvre");
                    strSQL.AppendLine(" JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID");
                    strSQL.AppendLine(" JOIN Talent t ON t.tale_ID = Affaire.tale_ID");
                    strSQL.AppendLine($" WHERE (OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)})");
                    // Noms du fichier sans accent (allActeur.ElimineAccents()) : talent GDM comparé sans accent lui aussi
                    strSQL.AppendLine($"  and [dbo].[FN_ElimineAccentSQL](t.Tale_pseu_Nom + ' ' + t.Tale_pseu_pren) in ({stAllActeurs})");
                    strSQL.AppendLine($" and (OEUV_PILO = 'N' or OEUV_PILO is null) and Oeuvre.CATE_OEUV_CODE = '{catOeuvre}'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND Affaire.SOCI_CODE <> '003'");
                    if (!String.IsNullOrEmpty(stRealisateur))
                    {
                        if (stRealisateur.Contains(","))
                        {
                            strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{szTabReal[0].Trim().ElimineAccents().ToLower()}','{szTabReal[1].Trim().ElimineAccents().ToLower()}')");
                            strSQL.AppendLine(" or (");
                            for (x = 0; x < szTabReal.Length; x++)
                            {
                                strSQL.AppendLine($" ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) like ('%{szTabReal[x].Trim().ElimineAccents().ToLower()}%'))");
                                if (x < szTabReal.Length - 1)
                                {
                                    strSQL.AppendLine(" or ");
                                }
                            }
                            strSQL.AppendLine("))");
                        }
                        else
                        {
                            strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{stRealisateur.Trim().ElimineAccents().ToLower()}')");
                            strSQL.AppendLine($" or ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) like ('%{stRealisateur.Trim().ElimineAccents().ToLower()}%')))");
                        }
                    }

                    if (!isTalentOeuvre && !String.IsNullOrEmpty(Acteurs))
                    {
                        strSQL.AppendLine($" and ([dbo].[FN_ElimineAccentSQL](OEUV_AUTE) IN ({Acteurs.Trim().ElimineAccents().ToLower()})");
                        strSQL.AppendLine($" or [dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ({Acteurs.Trim().ElimineAccents().ToLower()}))");
                    }
                }
                else
                {
                    strSQL.AppendLine("SELECT distinct Oeuvre.OEUV_ID,OEUV_TITR,OEUV_REAL,OEUV_AUTE, Oeuvre.CATE_OEUV_CODE");
                    strSQL.AppendLine(" FROM Oeuvre");
                    strSQL.AppendLine(" JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID");
                    strSQL.AppendLine(" JOIN Talent t ON t.tale_ID = Affaire.tale_ID");
                    strSQL.AppendLine($" WHERE ((OEUV_TITR like '%{titre}%' or {TitreSansAccentSql("OEUV_TITR", titre)})");
                    strSQL.AppendLine($" or OEUV_TITR like '%{titrePossible}%')");
                    // Noms du fichier sans accent (allActeur.ElimineAccents()) : talent GDM comparé sans accent lui aussi
                    strSQL.AppendLine($"  and [dbo].[FN_ElimineAccentSQL](t.Tale_pseu_Nom + ' ' + t.Tale_pseu_pren) in ({stAllActeurs})");
                    strSQL.AppendLine($" and  (OEUV_PILO = 'N' or OEUV_PILO is null) and Oeuvre.CATE_OEUV_CODE = '{catOeuvre}'");
                    strSQL.AppendLine(" and ( AFFA_CLAU_PCTG = 'O' )");
                    strSQL.AppendLine(" AND  ( AFFA_TYPE_CLOT = '' OR AFFA_TYPE_CLOT IS NULL )");
                    strSQL.AppendLine(" AND  Affaire.SOCI_CODE <> '003'");

                    if (stRealisateur.Contains(","))
                    {
                        strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{szTabReal[0].Trim().ElimineAccents().ToLower()}','{szTabReal[1].Trim().ElimineAccents().ToLower()}')");
                        strSQL.AppendLine(" or (");
                        for (x = 0; x < szTabReal.Length; x++)
                        {

                            strSQL.AppendLine($" ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) like ('%{szTabReal[x].Trim().ElimineAccents().ToLower()}%'))");
                            if (x < szTabReal.Length - 1)
                            {
                                strSQL.AppendLine(" or ");
                            }
                        }
                        strSQL.AppendLine("))");

                    }
                    else
                    {
                        strSQL.AppendLine($" AND ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ('{stRealisateur.Trim().ElimineAccents().ToLower()}')");
                        strSQL.AppendLine($" or ([dbo].[FN_ElimineAccentSQL](OEUV_REAL) like ('%{stRealisateur.Trim().ElimineAccents().ToLower()}%')))");
                    }
                    if (!isTalentOeuvre && !String.IsNullOrEmpty(Acteurs))
                    {
                        strSQL.AppendLine($" and ([dbo].[FN_ElimineAccentSQL](OEUV_AUTE)  IN ({Acteurs.Trim().ElimineAccents().ToLower()})");
                        strSQL.AppendLine($" or  [dbo].[FN_ElimineAccentSQL](OEUV_REAL) IN ({Acteurs.Trim().ElimineAccents().ToLower()}))");

                    }

                }
                if (stTypeProg == "Série")
                {
                    strSQL.AppendLine(" AND  Oeuvre.cate_oeuv_code = 'STV'");
                    if (!String.IsNullOrEmpty(stSaison))
                    {
                        saison = "saison " + stSaison;
                        if (stSaison != "0" && stSaison != "1" && !String.IsNullOrEmpty(stSaison))
                        {
                            strSQL.AppendLine($" AND  LOWER(Oeuvre.OEUV_TITR) like '%{saison}%'");
                        }
                        else
                        {
                            strSQL.AppendLine(" AND  ((Lower(Oeuvre.OEUV_TITR) like '%saison 1%') or (Lower(Oeuvre.OEUV_TITR) Not like '%saison%'))");
                        }
                    }
                }
                strSQL.AppendLine(" order by Oeuvre.OEUV_ID");

                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(strSQL.ToString())?.ToList();
                return listItem;
            }
        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "UpdateIdPlurimedia")]
        public void UpdateIdPlurimedia(decimal oeuvreId, string idPlurimedia)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                // L'id Plurimedia est lu directement dans Oeuvre : GetIdPlurimediaByIDOeuv passe par Affaire et renvoie null
                // quand l'oeuvre a plusieurs affaires (ou aucune), ce qui faisait planter le batch Diffusions TV.
                string oldIdPlurimedia = _context.Database
                    .SqlQuery<string>($"SELECT PLURIMEDIA_ID FROM Oeuvre WHERE OEUV_ID = {oeuvreId}")
                    .FirstOrDefault();
                if (!String.IsNullOrEmpty(oldIdPlurimedia)
                    && oldIdPlurimedia.Split(',').Select(i => i.Trim()).Contains(idPlurimedia))
                {
                    // id déjà enregistré pour cette oeuvre : rien à faire (évite « a, b, b » à chaque passage)
                    return;
                }
                if (!String.IsNullOrEmpty(oldIdPlurimedia))
                {
                    strSQL.AppendLine($"UPDATE Oeuvre SET Plurimedia_Id = '{oldIdPlurimedia}, {idPlurimedia}'");
                    strSQL.AppendLine($" WHERE OEUV_ID ={oeuvreId}");
                }
                else
                {
                    strSQL.AppendLine($"UPDATE Oeuvre SET Plurimedia_Id ='{idPlurimedia}' WHERE OEUV_ID ={oeuvreId}");
                }
                _context.Database.ExecuteSqlCommand(strSQL.ToString());
            }

        }
        [BatchMethod(STIClass = "STIoeuvre", Vb6Function = "getIdPlurimediaByIDOeuv")]
        public VMOeuvre GetIdPlurimediaByIDOeuv(decimal oeuvreId)
        {
            VMOeuvre item = null;
            using (EFDbContext _context = new EFDbContext())
            {

                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine("SELECT Oeuvre.OEUV_ID, PLURIMEDIA_ID FROM Oeuvre JOIN Affaire ON Oeuvre.OEUV_ID = Affaire.OEUV_ID");
                strSQL.AppendLine($" WHERE Oeuvre.OEUV_ID = {oeuvreId}");
                List<VMOeuvre> listItem = _context.Database.SqlQuery<VMOeuvre>(strSQL.ToString())?.ToList();
                if (listItem.Count == 1)
                {
                    item = listItem.FirstOrDefault();
                }
                return item;
            }
        }

    }


}

