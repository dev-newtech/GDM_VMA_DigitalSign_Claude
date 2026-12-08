using Ngdm.App.Business.Base;
using Ngdm.App.Business.Services;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Search;
using Ngdm.App.ViewModels.SyncCV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Cv
{
    public class ServiceReferenceCv : ServiceBase
    {
        MappingContext<AutoMapperTalentListConfig> _mappingContextList = null;
        MappingContext<AutoMapperAutresObjetsConfig> _mappingContext = null;
        private ServiceCommun _serviceService = null;

        public ServiceReferenceCv(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContextList = new MappingContext<AutoMapperTalentListConfig>(SocieteCode);

            _mappingContext = new MappingContext<AutoMapperAutresObjetsConfig>(SocieteCode);
            _serviceService = new ServiceCommun(CurrentUser);
        }

        public void MAJCategorieOeuvre(EFDbContext _context, string CategorieOeuvre, string SecteurActivite, decimal idAffaire, decimal? idOeuvre, decimal? IdTalent)
        {
            string ChaineSQL = null;
            ChaineSQL = $" UPDATE REFERENCE_CV  SET CATE_OEUV_CODE ='{CategorieOeuvre.GetStringValue(true)}', ";
            ChaineSQL += $" SEAC_CODE ='{SecteurActivite.GetStringValue(true)}' ";
            ChaineSQL += $" WHERE AFFA_ID ={idAffaire}";
            ChaineSQL += $" AND TALE_ID ={IdTalent}";
            ChaineSQL += $" AND SOCI_CODE = '{SocieteCode}'";
            ChaineSQL = ChaineSQL.Replace("'null'", "null");
            _context.Database.ExecuteSqlCommand(ChaineSQL);

            ChaineSQL = $" UPDATE REFERENCE_CV  SET CATE_OEUV_CODE ='{ CategorieOeuvre.GetStringValue(true)}', ";
            ChaineSQL += $" SEAC_CODE ='{SecteurActivite.GetStringValue(true)}'";
            ChaineSQL += $" WHERE OEUV_ID ={idOeuvre}";
            ChaineSQL += $" AND TALE_ID ={IdTalent}";
            ChaineSQL += $" AND SOCI_CODE ='{SocieteCode}'";
            ChaineSQL = ChaineSQL.Replace("'null'", "null");
            _context.Database.ExecuteSqlCommand(ChaineSQL);
        }
        //Public Function MAJActivite(Activite As String, Metier As String, Affaire As String, Oeuvre As String, IdTalent As String)
        public void MAJActivite(EFDbContext _context, string Activite, string Metier, decimal idAffaire, decimal? idOeuvre, decimal? IdTalent)
        {
            string chapitre = null;
            RecupChapitre(_context, Activite, Metier, ref chapitre);
            string ChaineSQL = null;
            ChaineSQL = $" UPDATE REFERENCE_CV  SET ACTI_CODE ='{Activite.GetStringValue(true)}', CHAP_CODE='{chapitre.GetStringValue(true)}'";
            ChaineSQL += $" WHERE AFFA_ID ={idAffaire}";
            ChaineSQL += $" AND TALE_ID ={IdTalent}";
            ChaineSQL += $" AND SOCI_CODE ='{SocieteCode}'";
            ChaineSQL = ChaineSQL.Replace("'null'", "null");
            _context.Database.ExecuteSqlCommand(ChaineSQL);

        }

        public List<VMReference_CV> ListeReference(decimal IdTalent, string strSociete, out bool Rafraichissement,
                                       out bool Repris, string strFiltre = "",
                                        string strCritere = "",
                                        string strTri = "RECV_ANNE,RECV_RANG",
                                        string strSens = "ASC"
                                        )

        {
            // return new List<VMReference_CV>();
            using (EFDbContext _context = new EFDbContext())
            {
                return ListeReference(_context, IdTalent, strSociete, out Rafraichissement,
                                       out Repris, strFiltre = "",
                                        strCritere = "",
                                        strTri = "RECV_ANNE,RECV_RANG",
                                        strSens = "ASC"
                                        );
            }
        }

        public List<VMReference_CV> ListeReference(EFDbContext _context, decimal IdTalent, string strSociete, out bool Rafraichissement,
                                       out bool Repris, string strFiltre = "",
                                        string strCritere = "",
                                        string strTri = "RECV_ANNE,RECV_RANG",
                                        string strSens = "ASC"
                                        )
        {
            StringBuilder strSQL = new StringBuilder();
            StringBuilder strListeDoublon = new StringBuilder();
            string strRecherche = Filtre(strFiltre);
            bool PramAdvIsCheked = GetTalentCVPramAdv(IdTalent);


            // 'REALISATEUR
            strSQL.Append($"SELECT ");
            strSQL.Append($" RECV_ID,RECV_RANG,CHAP_LIBE,REFERENCE_CV.SEAC_CODE,REFERENCE_CV.CATE_OEUV_CODE,RECV_ANNE,");
            strSQL.Append($" CASE WHEN RECV_ORIG ='S' THEN ");
            strSQL.Append($" RECV_TITR  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_TITR  ELSE ");
            strSQL.Append($" OEU_OEUVRE.OEUV_TITR  END  END as RECV_TITR,  CASE WHEN RECV_ORIG ='S' THEN ");
            strSQL.Append($" RECV_REAL  ELSE ");
            strSQL.Append($" CASE WHEN RECV_ORIG ='A' THEN");
            strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{CST_Oeuvres.STI_CODE_FICIN }' THEN AFF_OEUVRE.OEUV_REAL ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{CST_Oeuvres.STI_CODE_FITV }' THEN AFF_OEUVRE.OEUV_REAL ");
            strSQL.Append($" ELSE '' ");
            strSQL.Append($" END ");
            strSQL.Append($" ELSE ");
            strSQL.Append($"CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN OEU_OEUVRE.OEUV_REAL ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN OEU_OEUVRE.OEUV_REAL ");
            strSQL.Append($" ELSE '' ");
            strSQL.Append($" END ");
            strSQL.Append($" END ");
            strSQL.Append($" END as RECV_REAL ");

            //'METTEUR EN SCENE

            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_METT  ELSE ");
            strSQL.Append(" CASE WHEN RECV_ORIG ='A' THEN ");
            strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN ");
            strSQL.Append($" AFF_OEUVRE.OEUV_REAL  ELSE ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN ");
            strSQL.Append(" OEU_OEUVRE.OEUV_REAL  ELSE ''  END  END  END as RECV_METT");

            //   'SCENARISTE
            strSQL.Append(" , CASE WHEN RECV_ORIG ='S' THEN  RECV_SCEN  ELSE  CASE WHEN RECV_ORIG ='A' THEN ");
            strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN AFF_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN AFF_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" ELSE  ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN OEU_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN OEU_OEUVRE.OEUV_AUTE ");
            strSQL.Append(" ELSE  ''  END  END  END as RECV_SCEN ");
            //   'ADAPTATEUR
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_ADAP  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_ADAP ");
            strSQL.Append(" ELSE  OEU_OEUVRE.OEUV_ADAP  END  END as RECV_ADAP ");
            //   'AUTEUR
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_AUTE  ELSE  CASE WHEN RECV_ORIG ='A' THEN ");
            strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN AFF_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_LIVRE }' THEN AFF_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" ELSE ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN OEU_OEUVRE.OEUV_AUTE ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_LIVRE }' THEN OEU_OEUVRE.OEUV_AUTE ");
            strSQL.Append(" ELSE ''  END  END END as RECV_AUTE ");
            // 'DIALOGUISTE
            strSQL.Append(" , CASE WHEN RECV_ORIG ='S' THEN  RECV_DIAL  ELSE ");
            strSQL.Append(" CASE WHEN RECV_ORIG ='A' THEN ");
            strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN}' THEN AFF_OEUVRE.OEUV_COAU ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN AFF_OEUVRE.OEUV_COAU ");
            strSQL.Append($" ELSE ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN}' THEN OEU_OEUVRE.OEUV_COAU ");
            strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN OEU_OEUVRE.OEUV_COAU ");
            strSQL.Append(" ELSE ''  END  END  END as RECV_DIAL");
            //'EDITEUR
            strSQL.Append(" , CASE WHEN RECV_ORIG ='S' THEN  RECV_EDIT  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_EDIT ");
            strSQL.Append(" ELSE  OEU_OEUVRE.OEUV_EDIT  END  END as RECV_EDIT");
            //'LIEU
            strSQL.Append(",  CASE WHEN RECV_ORIG ='S' THEN  RECV_LIEU  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFFAIRE.AFFA_LIEU ");
            strSQL.Append(" ELSE  ''  END  END as RECV_LIEU");
            //'CHAINE CODE
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN REFERENCE_CV.CHAI_CODE ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.CHAI_CODE ");
            strSQL.Append(" ELSE  OEU_OEUVRE.CHAI_CODE  END  END as CHAI_CODE ");
            //'CHAINE CODE
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN ChaineSaisie.CHAI_LIBE ELSE  CASE WHEN RECV_ORIG ='A' THEN  ChaineAffaire.CHAI_LIBE ");
            strSQL.Append(" ELSE  ChaineOeuvre.CHAI_LIBE  END  END as CHAI_LIBE ");
            //'Annee Fin
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_FIN  ELSE  CASE WHEN RECV_ORIG ='A' THEN ");
            strSQL.Append("CASE WHEN RECV_FIN IS NULL THEN AFF_OEUVRE.OEUV_ANNE_FIN ELSE RECV_FIN END ");
            strSQL.Append(" ELSE CASE WHEN RECV_FIN IS NULL THEN OEU_OEUVRE.OEUV_ANNE_FIN ELSE RECV_FIN END  END  END as RECV_FIN");
            //'Oeuvre Regroupement ***
            strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_OEUV_REGR_TITR  ELSE  CASE WHEN RECV_ORIG ='A' THEN  CAST(AFF_OEUVRE.OEUV_REGR AS VARCHAR)  ");
            strSQL.Append(" ELSE  CAST(OEU_OEUVRE.OEUV_REGR AS VARCHAR)  END  END as RECV_OEUV_REGR_TITR ");

            //'Commentaire CV
            strSQL.Append(", RECV_COMM  , ");
            //'Commentaire Oeuvre
            strSQL.Append(" CASE WHEN RECV_ORIG ='S' THEN '' ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_TEXT_LIBR   ");
            strSQL.Append(" ELSE  OEU_OEUVRE.OEUV_TEXT_LIBR  END  END as OEUV_TEXT_LIBE ");

            strSQL.Append(", RECV_FIN,REFERENCE_CV.ACTI_CODE,RECV_DATE_RAFR,RECV_DATE_IMPR,RECV_OEUV_REGR_TITR,RECV_DATE_WEB,RECV_COMM,RECV_DATE_CREA,RECV_DATE_MODI,RECV_OPER_CODE,REFERENCE_CV.TALE_ID,REFERENCE_CV.CHAP_CODE,RECV_ORIG,");
            strSQL.Append(" CASE WHEN RECV_ORIG ='S' THEN  null  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFFAIRE.OEUV_ID  ELSE  REFERENCE_CV.OEUV_ID ");
            strSQL.Append(" END  END as OEUV_ID  ,REFERENCE_CV.SOCI_CODE,RECV_REAL,RECV_METT,RECV_ADAP,");
            strSQL.Append(" RECV_SCEN,RECV_DIAL,RECV_AUTE,RECV_EDIT,REFERENCE_CV.CHAI_CODE, REFERENCE_CV.AFFA_ID,RECV_TITR,SECTEUR_ACTIVITE.SEAC_LIBE,ACTIVITE.ACTI_LIBE,");
            strSQL.Append(" CATEGORIE_OEUVRE.CATE_OEUV_LIBE,RECV_LIEU,RECV_REPR");

            strSQL.Append(" from REFERENCE_CV  LEFT JOIN CHAPITRE ON REFERENCE_CV.CHAP_CODE =CHAPITRE.CHAP_CODE ");
            strSQL.Append(" LEFT JOIN SECTEUR_ACTIVITE ON REFERENCE_CV.SEAC_CODE =SECTEUR_ACTIVITE.SEAC_CODE ");
            strSQL.Append(" LEFT JOIN ACTIVITE ON REFERENCE_CV.ACTI_CODE =ACTIVITE.ACTI_CODE ");
            strSQL.Append(" LEFT JOIN CATEGORIE_OEUVRE ON REFERENCE_CV.CATE_OEUV_CODE =CATEGORIE_OEUVRE.CATE_OEUV_CODE ");
            strSQL.Append(" LEFT JOIN OEUVRE AS OEU_OEUVRE ON REFERENCE_CV.OEUV_ID =OEU_OEUVRE.OEUV_ID ");
            strSQL.Append(" LEFT JOIN AFFAIRE ON REFERENCE_CV.AFFA_ID =AFFAIRE.AFFA_ID AND AFFAIRE.SOCI_CODE = REFERENCE_CV.SOCI_CODE ");
            strSQL.Append(" LEFT JOIN OEUVRE AS AFF_OEUVRE ON AFFAIRE.OEUV_ID =AFF_OEUVRE.OEUV_ID ");
            strSQL.Append(" LEFT JOIN CHAINE AS ChaineSaisie ON ChaineSaisie.CHAI_CODE = REFERENCE_CV.CHAI_CODE  ");
            strSQL.Append(" LEFT JOIN CHAINE AS ChaineOeuvre ON ChaineOeuvre.CHAI_CODE = OEU_OEUVRE.CHAI_CODE  ");
            strSQL.Append(" LEFT JOIN CHAINE AS ChaineAffaire ON ChaineAffaire.CHAI_CODE = AFF_OEUVRE.CHAI_CODE  ");
            // 'strSQL = strSQL & "LEFT JOIN OEUVRE AS OEUVREREGR ON OEU_OEUVRE.OEUV_REGR =  OEUVREREGR.OEUV_ID"
            //YTR tri par reference tri chapitre et secteur activite
            if (!PramAdvIsCheked)
            {
                strSQL.Append(" LEFT JOIN Reference_CV_Tri_Chapitre triChap on REFERENCE_CV.TALE_ID=triChap.TALE_ID and REFERENCE_CV.CHAP_CODE=triChap.CHAP_CODE  ");
                strSQL.Append(" LEFT JOIN Reference_CV_Tri_Secteur trisec on REFERENCE_CV.TALE_ID=trisec.TALE_ID and REFERENCE_CV.SEAC_CODE=trisec.SEAC_CODE and trisec.CHAP_CODE=triChap.CHAP_CODE ");
            }
            else
                strSQL.Append(" LEFT JOIN Reference_CV_Tri_Secteur_Chapitre trisecchap on REFERENCE_CV.TALE_ID=trisecchap.TALE_ID and REFERENCE_CV.SEAC_CODE=trisecchap.SEAC_CODE and REFERENCE_CV.CHAP_CODE=trisecchap.CHAP_CODE");

            strSQL.Append($" WHERE REFERENCE_CV.SOCI_CODE = { strSociete } AND REFERENCE_CV.TALE_ID = { IdTalent}");

            if (strFiltre != "")
                strSQL.Append($" AND ({ strRecherche })");
            //strSQL.Append(" ORDER BY CHAP_RANG,SEAC_RANG,CATE_OEUV_RANG,RECV_ANNE DESC,RECV_RANG ");
            //YTR 10/07/2018: ajout de tri selon Reference_CV_Tri_Chapitre et Reference_CV_Tri_Secteur
            if (!PramAdvIsCheked)
                strSQL.Append(" ORDER BY triChap.SORT,trisec.SORT,CATE_OEUV_RANG,RECV_ANNE DESC,RECV_RANG");
            else
                strSQL.Append(" ORDER BY trisecchap.SORT,CATE_OEUV_RANG,RECV_ANNE DESC,RECV_RANG");

            // 'strSQL = strSQL & " ORDER BY CHAP_RANG,SEAC_RANG,CATE_OEUV_RANG,REFERENCE_CV.ACTI_CODE,RECV_ANNE DESC,RECV_RANG "
            string strDb = strSQL.ToString();
            List<VMReference_CV> vmRecReference = _context.Database.SqlQuery<VMReference_CV>(strDb).ToList();
            //  List<VMReference_CV> vmRecReference = _mappingContextList.GetListViewModel<Reference_CV, VMReference_CV>(recReference);
            strSQL.Clear();
            strSQL.Append(" SELECT MAX(RECV_DATE_RAFR) as DateRafr FROM REFERENCE_CV ");
            strSQL.Append($" WHERE REFERENCE_CV.SOCI_CODE = { strSociete} AND REFERENCE_CV.TALE_ID = { IdTalent}");
            DateTime? maxDate = _context.Database.SqlQuery<DateTime?>(strSQL.ToString())?.FirstOrDefault();
            Rafraichissement = maxDate != null;
            //*********************

            Repris = GetCvRepis(_context, IdTalent, strSociete);
            return vmRecReference;
        }
        //ajout 
        public List<VMSyncCVTalent> GetListCVTalent(decimal idTalent)
        {
            List<VMSyncCVTalent> listReferenceCVTalent = null;
            bool PramAdvIsCheked = GetTalentCVPramAdv(idTalent);
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT REFERENCE_CV.TALE_ID,TALE_ARCH_ID,Talent.TALE_PSEU_NOM,Talent.TALE_PSEU_PREN,");
                strSQL.AppendLine(" CASE TALE_SEXE WHEN 'F' THEN 1 WHEN 'H' THEN 2 ELSE 3 END as TALE_SEXE,");
                strSQL.AppendLine(" REFERENCE_CV.AFFA_ID, REFERENCE_CV.OEUV_ID,");
                //Correction recv_titre 22/11/2018
                strSQL.Append($" CASE WHEN RECV_ORIG ='S' THEN ");
                strSQL.Append($" RECV_TITR  ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_TITR  ELSE ");
                strSQL.Append($" OEU_OEUVRE.OEUV_TITR  END  END as RECV_TITR,");

                strSQL.AppendLine(" RECV_ANNE, REFERENCE_CV.SEAC_CODE,SEAC_LIBE ,REFERENCE_CV.CATE_OEUV_CODE,CATE_OEUV_LIBE, ");
                strSQL.AppendLine(" REFERENCE_CV.ACTI_CODE ,ACTI_LIBE, CV_SUPP ,");

                //28/11/2018 ajout nouveau attribut
                strSQL.AppendLine(" Talent.TALE_PARC_PROF,Talent.TALE_SIGN_LIBR ,");

                //RECV_REAL
                strSQL.Append($" CASE WHEN RECV_ORIG ='S' THEN ");
                strSQL.Append($" RECV_REAL  ELSE ");
                strSQL.Append($" CASE WHEN RECV_ORIG ='A' THEN");
                strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{CST_Oeuvres.STI_CODE_FICIN }' THEN AFF_OEUVRE.OEUV_REAL ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{CST_Oeuvres.STI_CODE_FITV }' THEN AFF_OEUVRE.OEUV_REAL ");
                strSQL.Append($" ELSE '' ");
                strSQL.Append($" END ");
                strSQL.Append($" ELSE ");
                strSQL.Append($"CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN OEU_OEUVRE.OEUV_REAL ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN OEU_OEUVRE.OEUV_REAL ");
                strSQL.Append($" ELSE '' ");
                strSQL.Append($" END ");
                strSQL.Append($" END ");
                strSQL.Append($" END as RECV_REAL ");
                //
                //   'SCENARISTE
                strSQL.Append(" , CASE WHEN RECV_ORIG ='S' THEN  RECV_SCEN  ELSE  CASE WHEN RECV_ORIG ='A' THEN ");
                strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN AFF_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN AFF_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" ELSE  ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FICIN }' THEN OEU_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_FITV }' THEN OEU_OEUVRE.OEUV_AUTE ");
                strSQL.Append(" ELSE  ''  END  END  END as RECV_SCEN ");
                //
                //'METTEUR EN SCENE

                strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_METT  ELSE ");
                strSQL.Append(" CASE WHEN RECV_ORIG ='A' THEN ");
                strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN ");
                strSQL.Append($" AFF_OEUVRE.OEUV_REAL  ELSE ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN ");
                strSQL.Append(" OEU_OEUVRE.OEUV_REAL  ELSE ''  END  END  END as RECV_METT ");
                //   'AUTEUR
                strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN  RECV_AUTE  ELSE  CASE WHEN RECV_ORIG ='A' THEN ");
                strSQL.Append($" CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN AFF_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_LIVRE }' THEN AFF_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" ELSE ''  END  ELSE  CASE WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_THEA }'  THEN OEU_OEUVRE.OEUV_AUTE ");
                strSQL.Append($" WHEN CATE_OEUV_TYPE = '{ CST_Oeuvres.STI_CODE_LIVRE }' THEN OEU_OEUVRE.OEUV_AUTE ");
                strSQL.Append(" ELSE ''  END  END END as RECV_AUTE, ");

                //27/11/2018: ajout des props oeuvre et chaine 'Commentaire Oeuvre
                strSQL.Append(" CASE WHEN RECV_ORIG ='S' THEN '' ELSE  CASE WHEN RECV_ORIG ='A' THEN  AFF_OEUVRE.OEUV_TEXT_LIBR   ");
                strSQL.Append(" ELSE  OEU_OEUVRE.OEUV_TEXT_LIBR  END  END as OEUV_TEXT_LIBE ");

                //'CHAINE Libelle
                strSQL.Append(", CASE WHEN RECV_ORIG ='S' THEN ChaineSaisie.CHAI_LIBE ELSE  CASE WHEN RECV_ORIG ='A' THEN  ChaineAffaire.CHAI_LIBE ");
                strSQL.Append(" ELSE  ChaineOeuvre.CHAI_LIBE  END  END as CHAI_LIBE ");

                strSQL.AppendLine(" from REFERENCE_CV ");
                strSQL.AppendLine(" LEFT JOIN Talent ON REFERENCE_CV.TALE_ID =Talent.TALE_ID ");
                strSQL.AppendLine(" LEFT JOIN Talent_Archive ON REFERENCE_CV.TALE_ID =Talent_Archive.TALE_ID ");

                //Correction recv_titre 22/11/2018
                strSQL.Append(" LEFT JOIN AFFAIRE ON REFERENCE_CV.AFFA_ID =AFFAIRE.AFFA_ID AND AFFAIRE.SOCI_CODE = REFERENCE_CV.SOCI_CODE ");
                strSQL.Append(" LEFT JOIN OEUVRE AS AFF_OEUVRE ON AFFAIRE.OEUV_ID =AFF_OEUVRE.OEUV_ID ");
                strSQL.Append(" LEFT JOIN OEUVRE AS OEU_OEUVRE ON REFERENCE_CV.OEUV_ID =OEU_OEUVRE.OEUV_ID ");


                strSQL.Append(" LEFT JOIN Secteur_Activite sec ON REFERENCE_CV.SEAC_CODE =sec.SEAC_CODE ");
                strSQL.Append(" LEFT JOIN Activite ON REFERENCE_CV.ACTI_CODE =Activite.ACTI_CODE ");

                strSQL.Append(" LEFT JOIN CATEGORIE_OEUVRE ON REFERENCE_CV.CATE_OEUV_CODE =CATEGORIE_OEUVRE.CATE_OEUV_CODE ");
                if (!PramAdvIsCheked)
                {
                    strSQL.Append(" LEFT JOIN Reference_CV_Tri_Chapitre triChap on REFERENCE_CV.TALE_ID=triChap.TALE_ID and REFERENCE_CV.CHAP_CODE=triChap.CHAP_CODE  ");
                    strSQL.Append(" LEFT JOIN Reference_CV_Tri_Secteur trisec on REFERENCE_CV.TALE_ID=trisec.TALE_ID and REFERENCE_CV.SEAC_CODE=trisec.SEAC_CODE and trisec.CHAP_CODE=triChap.CHAP_CODE ");
                }
                else
                {
                    strSQL.Append(" LEFT JOIN Reference_CV_Tri_Secteur_Chapitre trisecchap on REFERENCE_CV.TALE_ID=trisecchap.TALE_ID and REFERENCE_CV.SEAC_CODE=trisecchap.SEAC_CODE and REFERENCE_CV.CHAP_CODE=trisecchap.CHAP_CODE");
                }
                strSQL.Append(" LEFT JOIN CHAINE AS ChaineSaisie ON ChaineSaisie.CHAI_CODE = REFERENCE_CV.CHAI_CODE  ");
                strSQL.Append(" LEFT JOIN CHAINE AS ChaineOeuvre ON ChaineOeuvre.CHAI_CODE = OEU_OEUVRE.CHAI_CODE  ");
                strSQL.Append(" LEFT JOIN CHAINE AS ChaineAffaire ON ChaineAffaire.CHAI_CODE = AFF_OEUVRE.CHAI_CODE  ");

                strSQL.AppendLine($"  where Reference_CV.TALE_ID ={idTalent}  ");
                strSQL.AppendLine($"  and  REFERENCE_CV.SOCI_CODE ='{SocieteCode}'");
                if (!PramAdvIsCheked)

                    strSQL.Append(" ORDER BY triChap.SORT,trisec.SORT,CATE_OEUV_RANG,RECV_ANNE DESC,RECV_RANG");

                else
                    strSQL.Append(" ORDER BY trisecchap.SORT,CATE_OEUV_RANG,RECV_ANNE DESC,RECV_RANG");
                //Seulement les affaires
                //strSQL.AppendLine($"  and  ISNULL(REFERENCE_CV.AFFA_ID, '') != ''  ");
                listReferenceCVTalent = _context.Database.SqlQuery<VMSyncCVTalent>(strSQL.ToString())?.ToList();
                return listReferenceCVTalent;
            }
        }
        public VMSyncCVApiExchange GetApiSyncCVObjectExchange(decimal idTalent)
        {
            VMSyncCVApiExchange item = new VMSyncCVApiExchange();
            List<VMSyncCVTalent> ListCvTalent = GetListCVTalent(idTalent);
            VMSyncCVTalent firstItem = ListCvTalent.FirstOrDefault();
            if (firstItem != null)
            {
                item.talent = new VMApiTalent
                {
                    gdm_id = firstItem.TALE_ID.GetIntValue(),
                    archive_id = firstItem.TALE_ARCH_ID.GetIntValue(),
                    nom = firstItem.TALE_PSEU_NOM.GetStringValue(),
                    prenom = firstItem.TALE_PSEU_PREN.GetStringValue(),
                    genre = firstItem.TALE_SEXE.GetIntValue(),
                    cv_supprime = firstItem.CV_SUPP.ToIntBool(),
                    distinction_pro = GetDistinctionLibTalentBytype(idTalent, CST_CvsDistinctions.STI_DIST_ROLE)?.ToArray(),
                    distinction_perso = GetDistinctionLibTalentBytype(idTalent, CST_CvsDistinctions.STI_DIST_PERSO)?.ToArray(),
                    renseig_compl = firstItem.TALE_SIGN_LIBR.GetStringValue(),
                    parcours_pro = firstItem.TALE_PARC_PROF.GetStringValue(),
                };
                item.affaires = new List<VMApiAffaire>();
                foreach (VMSyncCVTalent vm in ListCvTalent)
                {
                    VMApiAffaire apiAffaire = new VMApiAffaire
                    {
                        //pour affecter l'affaire à gdm_id
                        //gdm_id = vm.AFFA_ID.GetStringValue(),

                        //pour affecter l'id de l'oeuvre  à gdm_id
                        gdm_id = vm.OEUV_ID.GetInt64Value(),
                        titre = vm.RECV_TITR.GetStringValue(),
                        annee = vm.RECV_ANNE.GetIntValue(),
                        secteur = vm.SEAC_CODE.GetStringValue(),
                        secteur_libelle = vm.SEAC_LIBE.GetStringValue(),
                        categorie = vm.CATE_OEUV_CODE.GetStringValue(),
                        categorie_libelle = vm.CATE_OEUV_LIBE.GetStringValue(),
                        activite_code = vm.ACTI_CODE.GetStringValue(),
                        activite_libelle = vm.ACTI_LIBE.GetStringValue(),
                        oeuv_text_libr = vm.OEUV_TEXT_LIBE.GetStringValue(),
                        chaine = vm.CHAI_LIBE.GetStringValue(),
                        POI = new VMApiPOI
                        {
                            REA = vm.RECV_REAL.GetStringValue(),
                            SCE = vm.RECV_SCEN.GetStringValue(),
                            MST = vm.RECV_METT.GetStringValue(),
                            AUT = vm.RECV_AUTE.GetStringValue()
                        }
                    };
                    item.affaires.Add(apiAffaire);
                }
            }
            return item;
        }

        public List<string> GetDistinctionLibTalentBytype(decimal idTalent, string type)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" select  Distinction.DIST_LIBE + ' ' + cast(Distinction.DIST_ANNE as varchar) ");
                strSQL.AppendLine(" from Distinction  ");
                strSQL.AppendLine($" where TALE_ID={idTalent} and DIST_TYPE='{type}'  ");
                List<string> listDistinction = _context.Database.SqlQuery<string>(strSQL.ToString())?.ToList();
                return listDistinction;
            }

        }
        public async Task SaveTraceTalentCVSynchro(VMTalent_CV_Synchro viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                Talent_CV_Synchro model = null;
                model = GetModelForInsert<VMTalent_CV_Synchro, Talent_CV_Synchro>(_context, viewModel);
                model.SynchCvDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }


        public List<VMTalent_CV_Synchro> ListeCVSynchro()
        {
            using (EFDbContext _context = new EFDbContext())
            {
                List<Talent_CV_Synchro> listModel = _context.Talent_CV_Synchro.OrderByDescending(m => m.SynchCvDate).ToList();
                List<VMTalent_CV_Synchro> listVM = _mappingContextList.GetListViewModel<Talent_CV_Synchro, VMTalent_CV_Synchro>(listModel);
                return listVM;
            }
        }

        public bool GetCvRepis(decimal? idTalent, string strSociete)
        {
            if (idTalent == null)
                return false;
            using (EFDbContext _context = new EFDbContext())
            {
                return GetCvRepis(_context, idTalent, strSociete);
            }
        }
        public bool GetCvRepis(EFDbContext _context, decimal? idTalent, string strSociete)
        {
            if (idTalent == null)
                return false;

            StringBuilder strSQL = new StringBuilder();
            strSQL.Append($" SELECT count(*) FROM REFERENCE_CV  WHERE REFERENCE_CV.SOCI_CODE = { strSociete }");
            strSQL.Append($" AND REFERENCE_CV.TALE_ID = { idTalent } ");
            strSQL.Append(" AND RECV_REPR = 'O'");
            int? RecordCount = _context.Database.SqlQuery<int>(strSQL.ToString())?.FirstOrDefault();
            return (RecordCount != null) && (RecordCount > 0);

        }

        public void Delete(decimal idRefCv, decimal idTalent = 0, decimal? idOeuvre = 0, string refCvType = "", decimal? idAffaire = 0)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        Delete(_context, idRefCv, idTalent, idOeuvre, refCvType, idAffaire);
                        dbContextTransaction.Commit();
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
        /// <summary>
        /// SST : 06/09/2021 - Nouvelle méthode pour correction crash 
        /// car il ne faut pas faire un delete 
        /// de qque chose et ensuite un update
        /// sur un row qui n'existe pss
        /// </summary>
        /// <param name="_context"></param>
        /// <param name="idRefCv"></param>
        public void Delete(EFDbContext _context, decimal idRefCv)
        {
            Reference_CV item = _context.Set<Reference_CV>().FirstOrDefault(c => c.RECV_ID == idRefCv);
            _context.Reference_CV.Remove(item);
            _context.SaveChanges();
        }
        public void Delete(EFDbContext _context, decimal idRefCv, decimal idTalent = 0, decimal? idOeuvre = 0, string refCvType = "", decimal? idAffaire = 0)
        {
            string szSQL = $"DELETE FROM REFERENCE_CV WHERE RECV_ID ={idRefCv}";
            _context.Database.ExecuteSqlCommand(szSQL);
            refCvType = refCvType?.Trim();
            if (refCvType == "A" && idAffaire != 0)
            {
                szSQL = "UPDATE AFFAIRE SET AFFA_TRAN_WEB = 'N', AFFA_TRAN_DATE_DEMA = NULL , AFFA_TRAN_DATE_EFFE = getdate()";
                szSQL += $" Where AFFA_ID = {idAffaire } AND SOCI_CODE ='{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(szSQL);
            }

            MAJDateRafraichissement(_context, DateTime.Now, talentId: idTalent, oeuvreId: idOeuvre);

            _context.SaveChanges();
        }
        public VMReference_CV Save(VMReference_CV item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {//'NBA Fiche le 08/06/2015 supprimer la derniere lettre du commentaire pour iviter des lignes vides dans le CV
                        item.RECV_COMM = item.RECV_COMM?.Trim();
                        if (item.RECV_ORIG == "A")
                        {
                            MAJDateWebAffaire(_context, DateTime.Now, item.AFFA_ID);
                        }
                        Reference_CV model = null;
                        if (item.RECV_ID == 0)
                        {
                            model = GetModelForInsert<VMReference_CV, Reference_CV>(_context, item);
                            model.RECV_DATE_CREA = DateTime.Now;
                            model.RECV_DATE_RAFR = DateTime.Now;
                            model.RECV_DATE_MODI = DateTime.Now;
                            model.RECV_OPER_CODE = CurrentUser.UserLogin;
                        }
                        else
                        {
                            model = GetModelForUpdate<VMReference_CV, Reference_CV>(_context, item, m => m.RECV_ID == item.RECV_ID && m.SOCI_CODE == item.SOCI_CODE);
                            model.RECV_DATE_CREA = DateTime.Now;
                            model.RECV_DATE_MODI = DateTime.Now;
                            model.RECV_DATE_RAFR = DateTime.Now;
                            model.RECV_OPER_CODE = CurrentUser.UserLogin;
                        }
                        _context.SaveChanges();

                        // YTR 08/2018 : Créer PS_INIT_TRI_CV à partir de cv_tri_simple.sql
                        // A la création d'une ref cv, si les tables Reference_CV_Tri_Secteur 
                        // et Reference_CV_Tri_Chapitre sont pour ce talent
                        CheckAndInitialiseTrieTalent(_context, item.TALE_ID.GetDecimalValue());

                        dbContextTransaction.Commit();
                        item = _mappingContextList.GetViewModel<Reference_CV, VMReference_CV>(model);
                        //pour afficher le titre du chapitre aprés le save
                        if (!string.IsNullOrEmpty(item.CHAP_CODE))
                        {
                            item.CHAP_LIBE = _context.Database.SqlQuery<string>($"SELECT CHAP_LIBE FROM CHAPITRE where CHAP_CODE='{item.CHAP_CODE}' ")?.FirstOrDefault();
                        }
                        return item;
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

        //Appelé lors d'ajout d'une nouvelle affaire
        public void Save(EFDbContext _context, VMReference_CV item)
        {
            item.RECV_COMM = item.RECV_COMM?.Trim();
            if (item.RECV_ORIG == "A")
            {
                MAJDateWebAffaire(_context, DateTime.Now, item.AFFA_ID);
            }
            Reference_CV model = null;
            if (item.RECV_ID == 0)
            {
                model = GetModelForInsert<VMReference_CV, Reference_CV>(_context, item);
                model.RECV_DATE_CREA = DateTime.Now;
                model.RECV_DATE_MODI = DateTime.Now;
                model.RECV_OPER_CODE = CurrentUser.UserLogin;
            }
            else
            {
                model = GetModelForUpdate<VMReference_CV, Reference_CV>(_context, item, m => m.RECV_ID == item.RECV_ID && m.SOCI_CODE == item.SOCI_CODE);
                model.RECV_DATE_CREA = DateTime.Now;
                model.RECV_DATE_MODI = DateTime.Now;
                model.RECV_OPER_CODE = CurrentUser.UserLogin;
            }
            _context.SaveChanges();

            // YTR 08/2018 : Créer PS_INIT_TRI_CV à partir de cv_tri_simple.sql
            // A la création d'une ref cv, si les tables Reference_CV_Tri_Secteur 
            // et Reference_CV_Tri_Chapitre sont pour ce talent
            CheckAndInitialiseTrieTalent(_context, item.TALE_ID.GetDecimalValue());
            
        }
        public void CheckAndInitialiseTrieTalent(EFDbContext _context, decimal idTalent)
        {
            //YTR:13/08/2018
            //En cas de creation reference_cv du talent pour la premiere fois
            //Appeler la procedure[PS_INIT_TRI_CV] pour initiliser les tries par chapitre et secteur Activite du talent
            if (_context.Reference_CV_Tri_Chapitre.Any(m => m.TALE_ID == idTalent) == false ||
            _context.Reference_CV_Tri_Secteur.Any(m => m.TALE_ID == idTalent) == false
            || _context.Reference_CV_Tri_Secteur_Chapitre.Any(m => m.TALE_ID == idTalent) == false)
            {
                _context.PS_INIT_TRI_CV(idTalent, SocieteCode);
            }
        }
        public void MAJDateWebAffaire(EFDbContext _context, DateTime dateMAJ, decimal? affaireId)
        {
            StringBuilder szSQL = new StringBuilder($"UPDATE AFFAIRE SET AFFA_TRAN_DATE_EFFE ={dateMAJ.ToSqlValue()}");
            szSQL.AppendLine($" WHERE AFFA_ID ='{affaireId}'");
            szSQL.AppendLine($" AND SOCI_CODE ='{SocieteCode}'");
            _context.Database.ExecuteSqlCommand(szSQL.ToString());
        }

        public void MAJDateRafraichissement(EFDbContext _context, DateTime dateMAJ, decimal? talentId = 0, decimal? oeuvreId = 0, decimal? affaireId = 0, decimal? activiteId = 0, string categorieOeuvre = "")
        {
            StringBuilder szSQL = new StringBuilder($"UPDATE REFERENCE_CV SET RECV_DATE_RAFR ='{dateMAJ}'");
            if (talentId != null && talentId != 0)
            {
                szSQL.AppendLine($" WHERE TALE_ID ={ talentId}");
            }
            else if (oeuvreId != null && oeuvreId != 0)
            {
                szSQL.AppendLine($" WHERE OEUV_ID ='{oeuvreId}'");
                szSQL.AppendLine($" OR AFFA_ID IN ");
                szSQL.AppendLine($" (SELECT REFERENCE_CV.AFFA_ID FROM REFERENCE_CV ");
                szSQL.AppendLine($" LEFT JOIN AFFAIRE ON AFFAIRE.AFFA_ID = REFERENCE_CV.AFFA_ID AND AFFAIRE.SOCI_CODE = REFERENCE_CV.SOCI_CODE ");
                szSQL.AppendLine($" WHERE AFFAIRE.OEUV_ID='{oeuvreId}')");
            }
            else if (affaireId != null && affaireId != 0)
                szSQL.AppendLine($" WHERE AFFA_ID ='{affaireId}'");
            else if (categorieOeuvre != "")
                szSQL.AppendLine($" WHERE CATE_OEUV_CODE ='{ categorieOeuvre }'");
            else
                szSQL.AppendLine($" WHERE ACTI_CODE ='{ activiteId }'");

            szSQL.AppendLine($" AND SOCI_CODE ='{SocieteCode}'");
            _context.Database.ExecuteSqlCommand(szSQL.ToString());
        }

        private string Filtre(string strTexte)
        {
            //' prend une chaine au format "critere=texte;critere=texte ..." et la transforme en requete SQL
            StringBuilder strFind = new StringBuilder();
            Dictionary<string, string> criteres = new Dictionary<string, string>();
            string[] tabRecherche = null;
            if (string.IsNullOrEmpty(strTexte) == false)
                tabRecherche = strTexte?.Trim().Split(';');

            if (tabRecherche != null && tabRecherche.Any())
            {
                foreach (string elm in tabRecherche)
                {
                    if (string.IsNullOrEmpty(elm) == false)
                    {
                        string[] dicVals = elm.Split('=');
                        criteres.Add(dicVals?[0], dicVals?[1]);
                    }
                }
                foreach (KeyValuePair<string, string> dic in criteres)
                {
                    switch (dic.Key.ToLower())
                    {
                        case "chapitre":
                            strFind.Append($" ( REFERENCE_CV.CHAP_CODE = '{ dic.Value }' ) AND ");
                            break;
                        case "anneedeb":
                            strFind.Append($" ( REFERENCE_CV.RECV_ANNE >= {dic.Value} ) AND ");
                            break;
                        case "anneefin":
                            strFind.Append($" ( REFERENCE_CV.RECV_ANNE <= {dic.Value} ) AND ");
                            break;
                    }
                }
            }
            string lastFindString = strFind.ToString();
            if (lastFindString.Length >= 4)
            {
                lastFindString = lastFindString.Remove(lastFindString.Length - 4);
            }
            return lastFindString;
        }

        internal void ReferenceTransfereCV(EFDbContext _context, VMReference_CV tReference)
        {
            //La table Reference_CV n'a aucune PK.
            string strSql = $"SELECT * FROM reference_CV WHERE tale_id='{ tReference.TALE_ID }' AND recv_titr = '{StringSqlExtension.FormatSql(tReference.RECV_TITR) }' AND ACTI_CODE='{tReference.ACTI_CODE }'";
            Reference_CV refCV = _context.Reference_CV.SqlQuery(strSql)?.ToList()?.FirstOrDefault();
            bool ajout = false;
            if (refCV == null)
            {
                ajout = true;
                refCV = new Reference_CV();
            }
            refCV.ACTI_CODE = tReference.ACTI_CODE;
            refCV.RECV_ADAP = tReference.RECV_ADAP;
            refCV.AFFA_ID = tReference.AFFA_ID;
            refCV.RECV_ANNE = tReference.RECV_ANNE;
            refCV.RECV_FIN = tReference.RECV_FIN;
            refCV.RECV_AUTE = tReference.RECV_AUTE;
            refCV.CATE_OEUV_CODE = tReference.CATE_OEUV_CODE;
            refCV.CHAI_CODE = tReference.CHAI_CODE;
            refCV.CHAP_CODE = tReference.CHAP_CODE;
            refCV.RECV_COMM = tReference.RECV_COMM;
            // refCV.RECV_DATE_CREA = Date;
            refCV.RECV_DATE_MODI = DateTime.Now;
            refCV.RECV_DATE_RAFR = tReference.RECV_DATE_RAFR;
            refCV.RECV_DIAL = tReference.RECV_DIAL;
            refCV.RECV_EDIT = tReference.RECV_EDIT;
            refCV.RECV_LIEU = tReference.RECV_LIEU;
            refCV.RECV_METT = tReference.RECV_METT;
            refCV.OEUV_ID = tReference.OEUV_ID;
            refCV.RECV_OEUV_REGR_TITR = tReference.RECV_OEUV_REGR_TITR;
            refCV.RECV_OPER_CODE = tReference.RECV_OPER_CODE;
            refCV.RECV_ORIG = tReference.RECV_ORIG?.Trim();
            refCV.RECV_RANG = tReference.RECV_RANG;
            refCV.RECV_REAL = tReference.RECV_REAL;
            refCV.RECV_REPR = tReference.RECV_REPR;
            refCV.RECV_SCEN = tReference.RECV_SCEN;
            refCV.SEAC_CODE = tReference.SEAC_CODE;
            refCV.SOCI_CODE = tReference.SOCI_CODE;
            refCV.TALE_ID = tReference.TALE_ID;
            refCV.RECV_TITR = tReference.RECV_TITR;
            if (ajout)
            {
                refCV.RECV_DATE_CREA = DateTime.Now;
                _context.Reference_CV.Add(refCV);
            }
            else
            {
                _context.Entry(refCV).State = System.Data.Entity.EntityState.Modified;
            }

        }

        internal void DistinctionTransfereCV(EFDbContext _context, VMDistinction tDistinction)
        {
            string strSQL = $"SELECT * FROM Distinction WHERE SOCI_CODE='{ tDistinction.SOCI_CODE }' AND tale_id='{tDistinction.TALE_ID}' AND DIST_ANNE='{ tDistinction.DIST_ANNE}'";
            Distinction distinction = _context.Distinction.SqlQuery(strSQL)?.AsNoTracking().ToList()?.FirstOrDefault();
            bool ajout = false;
            if (distinction == null)
            {
                ajout = true;
                distinction = new Distinction();
            }
            if (ajout)
            {
                strSQL = "BEGIN TRANSACTION INSERT DISTINCTION (soci_code, dist_anne, dist_rang, dist_libe, dist_type, oeuv_id, tale_id, dist_date_crea, dist_date_modi, dist_oper_code) ";
                strSQL += $"SELECT '{ tDistinction.SOCI_CODE }', '{ tDistinction.DIST_ANNE }', count(*)+1, '{ tDistinction.DIST_LIBE.FormatSql()}', '{ tDistinction.DIST_TYPE } ', { tDistinction.OEUV_ID },{ tDistinction.TALE_ID }, convert(varchar,getdate(),3), convert(varchar,getdate(),3), '{tDistinction.DIST_OPER_CODE }' FROM Distinction ";
                strSQL += $"WHERE soci_code='{ tDistinction.SOCI_CODE }' and dist_anne='{ tDistinction.DIST_ANNE }' AND DISTINCTION.TALE_ID='{ tDistinction.TALE_ID }' COMMIT TRANSACTION";
                _context.Database.ExecuteSqlCommand(strSQL);
            }
            else
            {
                distinction.SOCI_CODE = tDistinction.SOCI_CODE;
                distinction.DIST_ANNE = tDistinction.DIST_ANNE;
                distinction.DIST_LIBE = tDistinction.DIST_LIBE.FormatSql();
                distinction.DIST_TYPE = tDistinction.DIST_TYPE;
                distinction.OEUV_ID = tDistinction.OEUV_ID;
                distinction.TALE_ID = tDistinction.TALE_ID;
                distinction.DIST_DATE_MODI = DateTime.Now;
                distinction.DIST_OPER_CODE = tDistinction.DIST_OPER_CODE;
                _context.Entry(distinction).State = System.Data.Entity.EntityState.Modified;
            }
        }

        public string RecupChapitre(EFDbContext _context, string Activite, string Metier, ref string codeChap)
        {
            // string codeChap = null;
            string valeurRetoure = null;
            if (Activite == "REA")
            {
                codeChap = Activite;
                valeurRetoure = "Réalisateur";
            }
            else
            {


                _serviceService.RecupLibeChapPourMetier(_context, Metier, ref codeChap);


            }
            return valeurRetoure;
        }

        public decimal RecupRangMaxi(string ChapitreCode, string SectActiCode, string CateOeuvreCode, decimal? Annee, decimal? IdTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                decimal MAX_RANG = 0;
                List<VMChapitre> listChapitre = new List<VMChapitre>();
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");

                strSQLSelect.AppendLine("SELECT MAX(RECV_RANG) ");

                strSQLFrom.AppendLine("FROM REFERENCE_CV ");
                strSQLWhere.AppendLine($" AND CHAP_CODE ={ChapitreCode.ToSqlValue()}");
                strSQLWhere.AppendLine($" AND SEAC_CODE ={SectActiCode.ToSqlValue()}");
                strSQLWhere.AppendLine($" AND CATE_OEUV_CODE ={CateOeuvreCode.ToSqlValue()}");
                strSQLWhere.AppendLine($" AND RECV_ANNE ={Annee.ToSqlValue()}");
                strSQLWhere.AppendLine($" AND TALE_ID ={IdTalent.ToSqlValue()}");

                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                MAX_RANG = _context.Database.SqlQuery<decimal?>(sqlDb).ToList().FirstOrDefault().GetDecimalValue();
                //if (MAX_RANG == null)
                //{
                //    return MAX_RANG;
                //}
                //else { return 0; }
                return MAX_RANG;
            }

        }
        public VMReference_CV UneReference(EFDbContext _context, decimal Id)
        {
            VMReference_CV viewModel = new VMReference_CV();

            string strSql = $"SELECT * FROM Reference_CV WHERE RECV_ID='{Id}'";
            viewModel = _context.Database.SqlQuery<VMReference_CV>(strSql).FirstOrDefault();
            return viewModel;
        }

        public void ModifReference(EFDbContext _context, VMReference_CV tReference)
        {

            Reference_CV rec = null;

            rec = GetModelForUpdate<VMReference_CV, Reference_CV>(_context, tReference, i => i.RECV_ID == tReference.RECV_ID);

            rec.RECV_ORIG = tReference.RECV_ORIG.Trim();


            if (tReference.RECV_ORIG.Trim() == "O")
            {
                if (string.IsNullOrEmpty((tReference.OEUV_ID.ToString())))
                {
                    rec.OEUV_ID = null;
                }

            }
            else
            {
                rec.OEUV_ID = null;
            }
            if (string.IsNullOrEmpty((tReference.AFFA_ID.ToString())))
            {
                rec.AFFA_ID = null;
            }
            //.Fields("CHAI_CODE") = TesterChaineVide(tReference.Chaine, Null)
            if (string.IsNullOrEmpty((tReference.CHAI_CODE)))
            {
                rec.AFFA_ID = null;
            }

            string sCommentaire = "";
            //    If Not IsNull(tReference.CommentaireCV) Then sCommentaire = tReference.CommentaireCV
            if (!string.IsNullOrEmpty(tReference.RECV_COMM))
            {
                //NBA Fiche le 20/07/2021 supprimer la derniere lettre du commentaire pour iviter des lignes vides dans le CV

                sCommentaire = tReference.RECV_COMM.TrimEnd('\r', '\n');

            }
            rec.RECV_COMM = sCommentaire.Trim();
            rec.RECV_DATE_CREA = DateTime.Now;
            rec.RECV_DATE_MODI = DateTime.Now;

        }
        public Tuple<string, string> GetChapitreAndSecteur(string codeActivite, string categorieOeuvre)
        {
            // MMA 25.4.2017 : au lieu de recupérer LIBE je recupère le CODE du chapitre
            using (EFDbContext _context = new EFDbContext())
            {
                //Chapitre
                string chapitre = "";
                if (string.IsNullOrEmpty(codeActivite) == false)
                {
                    string szSQL = $"SELECT METI_CODE FROM ACTIVITE WHERE ACTI_CODE='{codeActivite}'";
                    string metier = _context.Database.SqlQuery<string>(szSQL).FirstOrDefault();
                    szSQL = "SELECT CHAP_CODE FROM CHAPITRE ";
                    if (string.IsNullOrEmpty(metier) == false)
                    {
                        szSQL += $" WHERE METI_CODE = '{metier}'";
                    }
                    chapitre = _context.Database.SqlQuery<string>(szSQL)?.FirstOrDefault();
                }

                //Secteur
                string secteur = "";
                if (string.IsNullOrEmpty(categorieOeuvre) == false)
                {
                    secteur = _context.Categorie_Oeuvre.Where(c => c.CATE_OEUV_CODE == categorieOeuvre)?.FirstOrDefault()?.SEAC_CODE;
                }
                return Tuple.Create(chapitre, secteur);
            }
        }

        //Parametrage
        //Liste VMReference_CV_Tri_Chapitre pour trier les  Chapitre selon idtalent
        public List<VMReference_CV_Tri_Chapitre> GetListCVTalentChapitre(decimal idTalent)
        {
            List<VMReference_CV_Tri_Chapitre> listChapitreCVTalent = new List<VMReference_CV_Tri_Chapitre>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" SELECT reftri.CHAP_CODE,chap.CHAP_LIBE,reftri.Id,reftri.SORT,reftri.SOCI_CODE ");
                strSQL.AppendLine(" FROM Reference_CV_Tri_Chapitre reftri ");
                strSQL.AppendLine(" LEFT JOIN Chapitre chap on reftri.CHAP_CODE =chap.CHAP_CODE ");
                strSQL.AppendLine($" WHERE reftri.TALE_ID={idTalent.ToSqlValue()} ");
                strSQL.AppendLine($" AND reftri.SOCI_CODE={SocieteCode.ToSqlValue()} ");
                strSQL.AppendLine($" ORDER BY SORT ");
                listChapitreCVTalent = _context.Database.SqlQuery<VMReference_CV_Tri_Chapitre>(strSQL.ToString())?.ToList();
                return listChapitreCVTalent;
            }
        }

        //Liste Reference_CV_Tri_Secteur pour trier les  Secteur_Activite selon idtalent est le chapitre code
        public List<VMReference_CV_Tri_Secteur> GetListCVTalentSecteurActiv(VMSearchCritere critere)
        {
            List<VMReference_CV_Tri_Secteur> listChapitreCVTalent = new List<VMReference_CV_Tri_Secteur>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" select TALE_ID,CHAP_CODE,refsec.SEAC_CODE,sec.SEAC_LIBE,SORT,SOCI_CODE,id");
                strSQL.AppendLine(" FROM Reference_CV_Tri_Secteur refsec ");
                strSQL.AppendLine(" LEFT JOIN Secteur_Activite sec on refsec.SEAC_CODE=sec.SEAC_CODE ");
                strSQL.AppendLine($" WHERE refsec.TALE_ID={critere.CritereItemId.ToSqlValue()} ");
                strSQL.AppendLine($" AND refsec.CHAP_CODE={critere.CritereSelection.ToSqlValue()} ");
                strSQL.AppendLine($" AND refsec.SOCI_CODE={SocieteCode.ToSqlValue()} ");
                strSQL.AppendLine($" ORDER BY SORT ");
                listChapitreCVTalent = _context.Database.SqlQuery<VMReference_CV_Tri_Secteur>(strSQL.ToString())?.ToList();
                return listChapitreCVTalent;
            }
        }
        public List<VMReference_CV_Tri_Secteur_Chapitre> GetListCVTalentChapitreSecteurActiv(VMSearchCritere critere)
        {
            List<VMReference_CV_Tri_Secteur_Chapitre> listParamsAvancesCVTalent = new List<VMReference_CV_Tri_Secteur_Chapitre>();
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine(" select TALE_ID,refsecchap.CHAP_CODE,refsecchap.SEAC_CODE,sec.SEAC_LIBE,chap.CHAP_LIBE,SORT,SOCI_CODE,id");
                strSQL.AppendLine(" FROM Reference_CV_Tri_Secteur_Chapitre refsecchap ");
                strSQL.AppendLine(" LEFT JOIN Secteur_Activite sec on refsecchap.SEAC_CODE=sec.SEAC_CODE ");
                strSQL.AppendLine(" LEFT JOIN Chapitre chap on refsecchap.CHAP_CODE=chap.CHAP_CODE ");
                strSQL.AppendLine($" WHERE refsecchap.TALE_ID={critere.CritereItemId.ToSqlValue()} ");
                strSQL.AppendLine($" AND refsecchap.SOCI_CODE={SocieteCode.ToSqlValue()} ");
                strSQL.AppendLine($" ORDER BY SORT ");
                listParamsAvancesCVTalent = _context.Database.SqlQuery<VMReference_CV_Tri_Secteur_Chapitre>(strSQL.ToString())?.ToList();
                return listParamsAvancesCVTalent;
            }
        }
        //Liste Categorie Oeuvre 
        public List<VMCategorie_Oeuvre> GetListCVTalentCateOeuvre(decimal idTalent)
        {
            List<VMCategorie_Oeuvre> listCateOeuvreCVTalent = null;
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine("    select CATE_OEUV_CODE,cat.CATE_OEUV_ID,CATE_OEUV_LIBE ");

                strSQL.AppendLine(" FROM Categorie_Oeuvre cat ");
                strSQL.AppendLine(" left join Reference_CV_Tri_CategOeuvre cattri ");
                strSQL.AppendLine(" ON  cat.CATE_OEUV_ID=cattri.CATE_OEUV_ID ");

                // strSQL.AppendLine(" WHERE ");

                strSQL.AppendLine(" ORDER BY SORT ");
                listCateOeuvreCVTalent = _context.Database.SqlQuery<VMCategorie_Oeuvre>(strSQL.ToString())?.ToList();
                return listCateOeuvreCVTalent;
            }
        }

        public bool SuppressionLogiqueTalentCV(decimal talentId, bool supp)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine($" Update Talent set CV_SUPP={supp.ToIntBool()} ");
                strSQL.AppendLine($" where tale_ID={talentId.GetDecimalValue()} ");

                int nbrLigne = _context.Database.ExecuteSqlCommand(strSQL.ToString());
            }
            return true;
        }
        public bool ParametrageAvanceTalentCV(decimal talentId, bool pradv)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                strSQL.AppendLine($" Update Talent set CV_PARAM_ADV={pradv.ToIntBool()} ");
                strSQL.AppendLine($" where tale_ID={talentId.GetDecimalValue()} ");

                _context.Database.ExecuteSqlCommand(strSQL.ToString());
            }
            return true;
        }
        public bool GetTalentCVSupp(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = $"select CV_SUPP from Talent where TALE_ID={idTalent} ";
                bool result = _context.Database.SqlQuery<bool>(strSQL).FirstOrDefault();
                return result;
            }
        }
        [Obsolete("Sofiane 03/03/202 : On en se base plus sur la date de synchroCv du batch vers API Karl mais en comparant RECV_DATE_RAFR et RECV_DATE_WEB")]
        public bool GetTalentCVIsSynchronised(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQLDateModif = $"select TALE_DATE_MODI from Talent where TALE_ID={idTalent}";
                string strSQLDateSynchro = $"select SynchCvDate from Talent_CV_Synchro where SynchCvTaleId={idTalent}";
                DateTime dateModif = _context.Database.SqlQuery<DateTime>(strSQLDateModif).LastOrDefault();
                DateTime dateSynchro = _context.Database.SqlQuery<DateTime>(strSQLDateSynchro).LastOrDefault();
                if (dateModif != null && dateSynchro != null)
                    return dateModif > dateSynchro;
                else
                    return false;
            }
        }
        public CheckTransfertCVWeb TalentCvDoitEtreMisAjourSurLeWeb(decimal idTalent)
        {
            CheckTransfertCVWeb retValue = new CheckTransfertCVWeb() { TALE_ID = idTalent };

            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder szSQL = new StringBuilder("");
                szSQL.AppendLine(" SELECT TALENT.TALE_ID, TALENT.TALE_TRAN_WEB, STAT_TALE_CODE, ");
                szSQL.AppendLine(" MAX(RECV_DATE_RAFR) as DateRafr, MAX(RECV_DATE_WEB) as DateMAJWeb ");
                szSQL.AppendLine(" FROM REFERENCE_CV LEFT JOIN TALENT ON TALENT.TALE_ID = REFERENCE_CV.TALE_ID AND TALENT.SOCI_CODE = REFERENCE_CV.SOCI_CODE");
                szSQL.AppendLine($" WHERE REFERENCE_CV.SOCI_CODE ='{CurrentSociete.SOCI_CODE}'");
                szSQL.AppendLine($" AND TALENT.TALE_ID={idTalent}");
                //szSQL.AppendLine(" AND (NOT RECV_DATE_RAFR IS NULL ) ");
                //szSQL.AppendLine($" AND TALENT.TALE_TRAN_WEB = '{CST_Common.STI_OUI}'");
                //szSQL.AppendLine($" AND TALENT.TALE_REPR = '{CST_Common.STI_OUI}' ");
                //szSQL.AppendLine($" OR TALENT.STAT_TALE_CODE='{CST_Talents.STI_STATUT_TALENT_ESSAI}')");
                szSQL.AppendLine(" GROUP BY TALENT.TALE_ID, TALE_TRAN_WEB, STAT_TALE_CODE");

                List<VMTalent> listDistinction = _context.Database.SqlQuery<VMTalent>(szSQL.ToString())?.ToList();

                VMTalent item = listDistinction.FirstOrDefault();
                if (item == null)
                {
                    retValue.DoitEtreMisAjourSurLeWeb = false;
                    retValue.Message = "Ce talent n'existe pas ou n'a pas de référénces CV.";
                    return retValue;
                }

                // SST remplacépar Linq les 3 lignes suivantes

                //szSQL.AppendLine($" AND TALENT.TALE_TRAN_WEB = '{CST_Common.STI_OUI}'");
                //szSQL.AppendLine($" AND TALENT.STAT_TALE_CODE = '{CST_Talents.STI_STATUT_TALENT_EFFECTIF}' ");
                // szSQL.AppendLine(" AND NOT RECV_DATE_RAFR IS NULL");

                // Etape 1 : Si le talent n'est pas transférable ne pas autoriser la Synchro Web
                if (item.TALE_TRAN_WEB != CST_Common.STI_OUI)
                {
                    retValue.DoitEtreMisAjourSurLeWeb = false;
                    retValue.Message = "Attention : Ce talent n'est pas transférable sur le Web.";
                    return retValue;
                }
                // Etape 2 : Si le talent n'est pas à l'effectif ne pas autoriser la Synchro Web
                if (item.STAT_TALE_CODE != CST_Talents.STI_STATUT_TALENT_EFFECTIF)
                {
                    retValue.DoitEtreMisAjourSurLeWeb = false;
                    retValue.Message = "Attention : Ce talent n'est pas à l'effectif.";
                    return retValue;
                }

                // Etape 3 : Si aucune date de Maj Web, ALORS autoriser la Synchro Web
                if (item.DateMAJWeb == null)
                {
                    retValue.Message = "Pour info : Ce talent n'a jamais été synchronisé sur le Web.";
                    retValue.DoitEtreMisAjourSurLeWeb = true;
                    return retValue;
                }

                // Ici on est forcémen dans le cas ou la référénce a été synchronisée
                // car item.DateMAJWeb != null
                // Etape 4 : Si aucune date de refresh, ALORS ne pas autoriser la Synchro Web
                if (item.DateRafr == null)
                {
                    retValue.Message = $"Pour info : Dernière MAJ sur le Web : {item.DateMAJWeb.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}";
                    retValue.DoitEtreMisAjourSurLeWeb = false;
                    return retValue;
                }

                // Etape 5 : Si la date de refresh (data base gdm table cv si récemment modif cv, add ou delete) 
                // est antérieure (<) à la dernière date de maj Web, ALORS autoriser la Synchro Web
                if (item.DateMAJWeb >= item.DateRafr)
                {
                    retValue.DoitEtreMisAjourSurLeWeb = false;
                    retValue.Message = $"La date de mise à jour web est bien récente : {item.DateMAJWeb.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}  >= {item.DateRafr.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}";
                    return retValue;
                }
                else
                {
                    retValue.DoitEtreMisAjourSurLeWeb = true;
                    retValue.Message = $"Ce talnt doit être synchronisé  : La date de mise à jour web est expirée : {item.DateMAJWeb.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}  < {item.DateRafr.Value.ToString(CST_Core.NEO_SHORT_DATE_FORMAT)}";
                }


                return retValue;
            }
        }
        public bool GetTalentCVPramAdv(decimal idTalent)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strSQL = $"select CV_PARAM_ADV from Talent where TALE_ID={idTalent} ";
                bool result = _context.Database.SqlQuery<bool>(strSQL).FirstOrDefault();
                return result;
            }
        }

        //NBA 22/06/2021 mise a jour de categorie oeuvre dans l'affaire ET DANS REFERENCE CV
        public void MAJCategorieOeuvre(EFDbContext _context, decimal idOeuvre, string cateOeuvCode)
        {
            string sql = "";
            sql = $" UPDATE Reference_CV SET Reference_CV.CATE_OEUV_CODE={cateOeuvCode.ToSqlValue()} ";
            sql += $" FROM Oeuvre WHERE Reference_CV.OEUV_ID={idOeuvre} ";
            sql += $"and Oeuvre.Oeuv_ID={idOeuvre} ";
            _context.Database.ExecuteSqlCommand(sql);
        }


        public bool SetReferenceCVRang(decimal itemToMoveId, decimal itemToReplaceId, EnumListRowUpDown direction)
        {
            if (itemToMoveId == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Reference_CV modelToMove = _context.Reference_CV.FirstOrDefault(t => t.RECV_ID == itemToMoveId && t.SOCI_CODE == SocieteCode);
                if (modelToMove == null)
                    return false;

                int rank = modelToMove.RECV_RANG.GetIntValue();
                Reference_CV modelToReplace = null;
                modelToReplace = _context.Reference_CV.FirstOrDefault(t => t.RECV_ID == itemToReplaceId && t.SOCI_CODE == SocieteCode);
                //il faut que les deux referencecv soient de même CHAP_CODE,SEAC_CODE,CATE_OEUV_CODE,RECV_ANNE avant de modifier le rang
                if (modelToMove.CHAP_CODE != modelToReplace.CHAP_CODE || modelToMove.SEAC_CODE != modelToReplace.SEAC_CODE
                    || modelToMove.CATE_OEUV_CODE != modelToReplace.CATE_OEUV_CODE || modelToMove.RECV_ANNE != modelToReplace.RECV_ANNE)
                {
                    return false;
                }
                //YTR:Pour bug des numereotation des rangs dans vb6 on modifie les rangs selon les id d'items à modifier
                //Reference_CV modelPrevious = null;
                //Reference_CV modelNext = null;
                //int rankPrevious = rank - 1;
                //int rankNext = rank + 1;
                //if (modelToMove.TALE_ID != null && modelToMove.CHAP_CODE != null && modelToMove.SEAC_CODE != null
                //    && modelToMove.CATE_OEUV_CODE != null && modelToMove.RECV_ANNE != null)
                //{
                //    if (direction == EnumListRowUpDown.UP)
                //    {
                //        modelPrevious = _context.Reference_CV.FirstOrDefault(d => d.TALE_ID == modelToMove.TALE_ID
                //        && d.CHAP_CODE == modelToMove.CHAP_CODE && d.SEAC_CODE == modelToMove.SEAC_CODE
                //        && d.CATE_OEUV_CODE == modelToMove.CATE_OEUV_CODE && d.RECV_ANNE == modelToMove.RECV_ANNE
                //        && d.SOCI_CODE == SocieteCode && d.RECV_RANG == rankPrevious);
                //    }
                //    if (direction == EnumListRowUpDown.DOWN)
                //    {
                //        modelNext = _context.Reference_CV.FirstOrDefault(d => d.TALE_ID == modelToMove.TALE_ID
                //    && d.CHAP_CODE == modelToMove.CHAP_CODE && d.SEAC_CODE == modelToMove.SEAC_CODE
                //    && d.CATE_OEUV_CODE == modelToMove.CATE_OEUV_CODE && d.RECV_ANNE == modelToMove.RECV_ANNE
                //    && d.SOCI_CODE == SocieteCode && d.RECV_RANG == rankNext);
                //    }
                //}
                //else
                //{
                //    return false;
                //}

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelToReplace != null)
                        {
                            //En cas d'égalité des rangs des deux items
                            if (modelToMove.RECV_RANG == modelToReplace.RECV_RANG)
                            {
                                if (rank == 1)
                                    modelToReplace.RECV_RANG++;
                                else
                                    modelToMove.RECV_RANG--;
                            }
                            else
                            {
                                modelToMove.RECV_RANG = modelToReplace.RECV_RANG;
                                modelToReplace.RECV_RANG = rank;
                            }
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelToReplace != null)
                        {
                            //En cas d'égalité des rangs des deux items
                            if (modelToMove.RECV_RANG == modelToReplace.RECV_RANG)
                            {
                                modelToMove.RECV_RANG++;
                            }
                            else
                            {
                                modelToMove.RECV_RANG = modelToReplace.RECV_RANG;
                                modelToReplace.RECV_RANG = rank;
                            }
                        }
                        break;
                }
                _context.SaveChanges();
                return true;
            }
        }

        public bool SetChapitreRang(int idChap, EnumListRowUpDown direction)
        {
            if (idChap == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Reference_CV_Tri_Chapitre modelToMove = _context.Reference_CV_Tri_Chapitre.FirstOrDefault(t => t.Id == idChap && t.SOCI_CODE == SocieteCode);
                if (modelToMove == null)
                    return false;

                List<Reference_CV_Tri_Chapitre> listChapitre = _context.Reference_CV_Tri_Chapitre.Where(t => t.TALE_ID == modelToMove.TALE_ID && t.SOCI_CODE == SocieteCode)?.OrderBy(t => t.SORT).ToList();
                int nbrChapTalentCv = listChapitre.Count();
                int indexModelToMove = listChapitre.FindIndex(m => m.Id == modelToMove.Id);

                int rank = modelToMove.SORT;
                int rankPrevious = rank - 1;
                int rankNext = rank + 1;


                Reference_CV_Tri_Chapitre modelPrevious = listChapitre.Where(m => m.SORT == rankPrevious)?.FirstOrDefault();

                Reference_CV_Tri_Chapitre modelNext = listChapitre.Where(m => m.SORT == rankNext)?.FirstOrDefault();

                //Reference_CV_Tri_Chapitre modelPrevious = _context.Reference_CV_Tri_Chapitre.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                //t.SORT == rankPrevious && t.SOCI_CODE == SocieteCode);

                //Reference_CV_Tri_Chapitre modelNext = _context.Reference_CV_Tri_Chapitre.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                //t.SORT == rankNext && t.SOCI_CODE == SocieteCode);

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelPrevious != null)
                        {
                            modelToMove.SORT = rankPrevious;
                            modelPrevious.SORT = rank;
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelNext != null)
                        {
                            modelToMove.SORT = rankNext;
                            modelNext.SORT = rank;
                        }
                        break;
                    case EnumListRowUpDown.TOP:

                        if (listChapitre.Any())
                        {
                            //model.SORT = 1;
                            for (int i = 0; i < indexModelToMove; i++)
                            {
                                listChapitre[i].SORT++;
                            }
                            modelToMove.SORT = 1;
                        }
                        break;
                    case EnumListRowUpDown.BOTTOM:

                        if (listChapitre.Any())
                        {
                            for (int i = indexModelToMove + 1; i < nbrChapTalentCv; i++)
                            {
                                listChapitre[i].SORT--;
                            }
                            modelToMove.SORT = nbrChapTalentCv;
                        }
                        break;
                }
                _context.SaveChanges();

                return true;
            }

        }


        public bool SetSecteurRang(int idSecAc, EnumListRowUpDown direction)
        {
            if (idSecAc == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Reference_CV_Tri_Secteur modelToMove = _context.Reference_CV_Tri_Secteur.FirstOrDefault(t => t.Id == idSecAc && t.SOCI_CODE == SocieteCode);
                if (modelToMove == null)
                    return false;
                List<Reference_CV_Tri_Secteur> listSecteurAcByTalentAndChap = _context.Reference_CV_Tri_Secteur.Where(t => t.TALE_ID == modelToMove.TALE_ID
                && t.CHAP_CODE == modelToMove.CHAP_CODE && t.SOCI_CODE == SocieteCode)?.OrderBy(t => t.SORT).ToList();

                int nbrSecteurAct = listSecteurAcByTalentAndChap.Count();
                int indexModelToMove = listSecteurAcByTalentAndChap.FindIndex(m => m.Id == modelToMove.Id);

                int rank = modelToMove.SORT;
                int rankPrevious = rank - 1;
                int rankNext = rank + 1;

                Reference_CV_Tri_Secteur modelPrevious = listSecteurAcByTalentAndChap.Where(m => m.SORT == rankPrevious)?.FirstOrDefault();

                Reference_CV_Tri_Secteur modelNext = listSecteurAcByTalentAndChap.Where(m => m.SORT == rankNext)?.FirstOrDefault();
                //Reference_CV_Tri_Secteur modelPrevious = _context.Reference_CV_Tri_Secteur.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                //t.CHAP_CODE == model.CHAP_CODE && t.SORT == rankPrevious && t.SOCI_CODE == SocieteCode);

                //Reference_CV_Tri_Secteur modelNext = _context.Reference_CV_Tri_Secteur.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                // t.CHAP_CODE == model.CHAP_CODE && t.SORT == rankNext && t.SOCI_CODE == SocieteCode);

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelPrevious != null)
                        {
                            modelToMove.SORT = rankPrevious;
                            modelPrevious.SORT = rank;
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelNext != null)
                        {
                            modelToMove.SORT = rankNext;
                            modelNext.SORT = rank;
                        }
                        break;

                    case EnumListRowUpDown.TOP:

                        if (listSecteurAcByTalentAndChap.Any())
                        {
                            //model.SORT = 1;
                            for (int i = 0; i < indexModelToMove; i++)
                            {
                                listSecteurAcByTalentAndChap[i].SORT++;
                            }
                            modelToMove.SORT = 1;
                        }
                        break;
                    case EnumListRowUpDown.BOTTOM:

                        if (listSecteurAcByTalentAndChap.Any())
                        {
                            for (int i = indexModelToMove + 1; i < nbrSecteurAct; i++)
                            {
                                listSecteurAcByTalentAndChap[i].SORT--;
                            }
                            modelToMove.SORT = nbrSecteurAct;
                        }
                        break;
                }
                _context.SaveChanges();

                return true;
            }

        }
        public bool SetParamsAvanceRang(int idParams, EnumListRowUpDown direction)
        {
            if (idParams == 0)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                Reference_CV_Tri_Secteur_Chapitre modelToMove = _context.Reference_CV_Tri_Secteur_Chapitre.FirstOrDefault(t => t.Id == idParams && t.SOCI_CODE == SocieteCode);
                if (modelToMove == null)
                    return false;
                List<Reference_CV_Tri_Secteur_Chapitre> listParamsByTalentAndChapAndSec = _context.Reference_CV_Tri_Secteur_Chapitre.Where(t => t.TALE_ID == modelToMove.TALE_ID
                && t.SOCI_CODE == SocieteCode)?.OrderBy(t => t.SORT).ToList();

                int nbrParams = listParamsByTalentAndChapAndSec.Count();
                int indexModelToMove = listParamsByTalentAndChapAndSec.FindIndex(m => m.Id == modelToMove.Id);

                int rank = modelToMove.SORT;
                int rankPrevious = rank - 1;
                int rankNext = rank + 1;

                Reference_CV_Tri_Secteur_Chapitre modelPrevious = listParamsByTalentAndChapAndSec.Where(m => m.SORT == rankPrevious)?.FirstOrDefault();

                Reference_CV_Tri_Secteur_Chapitre modelNext = listParamsByTalentAndChapAndSec.Where(m => m.SORT == rankNext)?.FirstOrDefault();
                //Reference_CV_Tri_Secteur modelPrevious = _context.Reference_CV_Tri_Secteur.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                //t.CHAP_CODE == model.CHAP_CODE && t.SORT == rankPrevious && t.SOCI_CODE == SocieteCode);

                //Reference_CV_Tri_Secteur modelNext = _context.Reference_CV_Tri_Secteur.FirstOrDefault(t => t.TALE_ID == model.TALE_ID &&
                // t.CHAP_CODE == model.CHAP_CODE && t.SORT == rankNext && t.SOCI_CODE == SocieteCode);

                switch (direction)
                {
                    case EnumListRowUpDown.UP:

                        if (modelPrevious != null)
                        {
                            modelToMove.SORT = rankPrevious;
                            modelPrevious.SORT = rank;
                        }
                        break;

                    case EnumListRowUpDown.DOWN:

                        if (modelNext != null)
                        {
                            modelToMove.SORT = rankNext;
                            modelNext.SORT = rank;
                        }
                        break;

                    case EnumListRowUpDown.TOP:

                        if (listParamsByTalentAndChapAndSec.Any())
                        {
                            //model.SORT = 1;
                            for (int i = 0; i < indexModelToMove; i++)
                            {
                                listParamsByTalentAndChapAndSec[i].SORT++;
                            }
                            modelToMove.SORT = 1;
                        }
                        break;
                    case EnumListRowUpDown.BOTTOM:

                        if (listParamsByTalentAndChapAndSec.Any())
                        {
                            for (int i = indexModelToMove + 1; i < nbrParams; i++)
                            {
                                listParamsByTalentAndChapAndSec[i].SORT--;
                            }
                            modelToMove.SORT = nbrParams;
                        }
                        break;
                }
                _context.SaveChanges();

                return true;
            }

        }
    }
}
