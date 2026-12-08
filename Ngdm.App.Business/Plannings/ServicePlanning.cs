using LinqKit;
using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Ngdm.App.Business.Plannings
{
    public class ServicePlanning : ServiceBase
    {
        MappingContext<AutoMapperPlanningConfig> _mappingContext = null;

        public ServicePlanning(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperPlanningConfig>(SocieteCode);
        }

        public VMPlanning Save(VMPlanning viewModelPlanning, EFDbContext _context = null)
        {
            if (viewModelPlanning == null)
                return null;

            if (_context == null)
            {
                _context = new EFDbContext();
            }

            // Save model
            Planning model = null;
            if (viewModelPlanning.PLAN_ID == 0)
            {
                // Si on est en cas de création
                model = GetModelForInsert<VMPlanning, Planning>(_context, viewModelPlanning);
                model.PLAN_DATE_CREA = DateTime.Now;
                model.PLAN_DATE_MODI = DateTime.Now;
                model.PLAN_OPER_CODE = CurrentUser.UserLogin;
            }
            else
            {
                model = GetModelForUpdate<VMPlanning, Planning>(_context, viewModelPlanning, i => i.PLAN_ID == viewModelPlanning.PLAN_ID && i.SOCI_CODE == SocieteCode);
                model.PLAN_DATE_MODI = DateTime.Now;
                model.PLAN_OPER_CODE = CurrentUser.UserLogin;
            }

            // Ecriture dans la base de données Sql server
            _context.SaveChanges();

            // Rafraîchir le viewModel à partir du model(Récupérer entre autre le ID aprés insertion)
            _mappingContext.SetViewModel(model, viewModelPlanning);
            return viewModelPlanning;
        }

        public void Delete(decimal idPlanning)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string strSQLDeleteItemDetails = $"DELETE FROM Detail_Planning WHERE PLAN_ID={idPlanning}";
                        string strSQLDeleteItem = $" DELETE FROM Planning WHERE PLAN_ID={idPlanning}";

                        // Suppression des détails du planning
                        _context.Database.ExecuteSqlCommand(strSQLDeleteItemDetails);

                        // Suppression du planning
                        _context.Database.ExecuteSqlCommand(strSQLDeleteItem);

                        //Commit de la transaction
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

        public bool PlanningHasEngagements(decimal? idPlanning)
        {
            if (idPlanning == null)
                return false;

            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Planning.Any(p => p.PLAN_ID == idPlanning);
            }

        }
        public decimal? GetAffaireIdPlanning(decimal IdAffaire, string CodeSTE)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                return _context.Planning.FirstOrDefault(p => p.AFFA_ID == IdAffaire && p.SOCI_CODE == CodeSTE && p.TYPL_CODE == CST_Plannings.STI_TYPE_PLANNING_AFFAIRE)?.PLAN_ID;
            }
        }

        public VMPlanning GetPlanning(decimal idPlanning, string CodeSTE, decimal IdAffaire = 0)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string strQry;
                VMPlanning unPlanning = new VMPlanning();
                if (IdAffaire == 0)
                {
                    strQry = $"SELECT * FROM Planning WHERE PLAN_ID={idPlanning} AND SOCI_CODE='{CodeSTE}'";

                }
                else
                {
                    //        'Modif le 25/01/2007
                    //'le TYPL_CODE est le type du planning (Affaire, Evenement ou projet)
                    //'le PLAN_ORIG est le code qui définie où a été créé le planning (depuis l'affaire 'A' ou deouis le Talent 'S')
                    //'Ici on veut récupérer les planning liés à l'affaire donc on prend TYPL_CODE
                    strQry = $"SELECT * FROM Planning WHERE AFFA_ID={IdAffaire} AND SOCI_CODE='{CodeSTE}' AND TYPL_CODE='{CST_Plannings.STI_TYPE_PLANNING_AFFAIRE}'";
                }
                unPlanning = _context.Database.SqlQuery<VMPlanning>(strQry).ToList().FirstOrDefault();
                return unPlanning;
            }
        }
        public List<VMPlanning> ListePlanning(ISearchCritere critere, bool bFicheComplete = false)
        {
            using (EFDbContext _context = new EFDbContext())
            {

                List<VMPlanning> viewModels = new List<VMPlanning>();

                StringBuilder strSQL = new StringBuilder();
                StringBuilder strSelectTalent = new StringBuilder();
                StringBuilder strSelectTalent_Affaire = new StringBuilder();
                StringBuilder strSelectOeuvre = new StringBuilder();
                StringBuilder strSelectoeuvre_Affaire = new StringBuilder();
                StringBuilder strSelectAgent = new StringBuilder();
                StringBuilder strSelectagent_Affaire = new StringBuilder();
                StringBuilder strSelectID = new StringBuilder("SELECT Detail_Planning.PLAN_ID");


                //  Dim strRechercheGTD As String 'modif GTD
                // ' clauses SELECT

                strSelectTalent.AppendLine("SELECT Null as TALE_FULL_NAME,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE ,");
                strSelectTalent.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU ,  Planning.PLAN_TITR ,");
                strSelectTalent.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectTalent.AppendLine(" Planning.PLAN_PROD ,Planning.PLAN_REAL , Planning.CATE_OEUV_CODE,");
                strSelectTalent.AppendLine(" Planning.ACTI_CODE , Planning.PLAN_AUTE , Planning.CHAI_CODE ,");
                strSelectTalent.AppendLine(" Planning.PLAN_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM ");

                strSelectTalent_Affaire.AppendLine("SELECT Null as TALE_FULL_NAME,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE, ");
                strSelectTalent_Affaire.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU , Planning.PLAN_TITR,");
                strSelectTalent_Affaire.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectTalent_Affaire.AppendLine(" Contractant.CONT_NOM ,Oeuvre.OEUV_REAL , Oeuvre.CATE_OEUV_CODE ,");
                strSelectTalent_Affaire.AppendLine(" Affaire.ACTI_CODE , Oeuvre.OEUV_AUTE , Oeuvre.CHAI_CODE ,");
                strSelectTalent_Affaire.AppendLine(" Oeuvre.OEUV_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM  ");

                strSelectOeuvre.AppendLine("SELECT Talent.TALE_PSEU_NOM +' '+ Talent.TALE_PSEU_PREN as TALE_FULL_NAME,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE ,");
                strSelectOeuvre.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU , Planning.PLAN_TITR ,");
                strSelectOeuvre.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectOeuvre.AppendLine(" Planning.PLAN_PROD ,Planning.PLAN_REAL , Planning.CATE_OEUV_CODE ,");
                strSelectOeuvre.AppendLine(" Planning.ACTI_CODE , Planning.PLAN_AUTE , Planning.CHAI_CODE ,");
                strSelectOeuvre.AppendLine(" Planning.PLAN_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM  ");

                strSelectoeuvre_Affaire.AppendLine("SELECT Talent.TALE_PSEU_NOM +' '+ Talent.TALE_PSEU_PREN as TALE_FULL_NAME ,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE , ");
                strSelectoeuvre_Affaire.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU ,  Planning.PLAN_TITR , ");
                strSelectoeuvre_Affaire.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectoeuvre_Affaire.AppendLine(" Contractant.CONT_NOM ,Oeuvre.OEUV_REAL , Oeuvre.CATE_OEUV_CODE ,");
                strSelectoeuvre_Affaire.AppendLine(" Affaire.ACTI_CODE , Oeuvre.OEUV_AUTE , Oeuvre.CHAI_CODE ,");
                strSelectoeuvre_Affaire.AppendLine(" Oeuvre.OEUV_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM  ");

                strSelectAgent.AppendLine("SELECT Talent.TALE_PSEU_NOM +' '+ Talent.TALE_PSEU_PREN as TALE_FULL_NAME ,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE ,");
                strSelectAgent.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU ,Planning.PLAN_TITR ,");
                strSelectAgent.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectAgent.AppendLine(" Planning.PLAN_PROD ,Planning.PLAN_REAL , Planning.CATE_OEUV_CODE ,");
                strSelectAgent.AppendLine(" Planning.ACTI_CODE , Planning.PLAN_AUTE , Planning.CHAI_CODE ,");
                strSelectAgent.AppendLine(" Planning.PLAN_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM  ");

                strSelectagent_Affaire.AppendLine("SELECT Talent.TALE_PSEU_NOM +' '+ Talent.TALE_PSEU_PREN as TALE_FULL_NAME,Detail_Planning.ENGA_LIBE ,Detail_Planning.ENGA_DATE , ");
                strSelectagent_Affaire.AppendLine(" Detail_Planning.ENGA_PLAG ,Detail_Planning.ENGA_LIEU , Affaire.AFFA_LIBE  AS PLAN_TITR,");
                strSelectagent_Affaire.AppendLine(" Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID, Planning.TYPL_CODE, ");
                strSelectagent_Affaire.AppendLine(" Contractant.CONT_NOM ,Oeuvre.OEUV_REAL , Oeuvre.CATE_OEUV_CODE ,");
                strSelectagent_Affaire.AppendLine(" Affaire.ACTI_CODE , Oeuvre.OEUV_AUTE , Oeuvre.CHAI_CODE ,");
                strSelectagent_Affaire.AppendLine(" Oeuvre.OEUV_DATE_SORT , Planning.PLAN_ID, ENGA_DATE_DEBU, PLAN_OPER_CODE,PLAN_ORIG, CAST(PLAN_COMM AS VARCHAR) AS PLAN_COMM  ");

                // DEB :  à cause d'une erreur j'ai ajouté dans le EF, j'ai ajouté le SOCI_CODE
                /*  string strSqlToAdd = ", Planning.SOCI_CODE, Planning.TALE_ID, Planning.AFFA_ID,Planning.TYPL_CODE";
                  strSelectTalent.AppendLine(strSqlToAdd);
                  strSelectTalent_Affaire.AppendLine(strSqlToAdd);
                  strSelectOeuvre.AppendLine(strSqlToAdd);
                  strSelectoeuvre_Affaire.AppendLine(strSqlToAdd);
                  strSelectAgent.AppendLine(strSqlToAdd);
                  strSelectagent_Affaire.AppendLine(strSqlToAdd);
                  // FIN.*/
                // ' clauses jointure
                // ' sélection des plannings de type <> Affaire
                StringBuilder strJointure = new StringBuilder();
                StringBuilder strJointure_Affaire = new StringBuilder();

                strJointure.AppendLine(" FROM Planning LEFT JOIN Detail_Planning ON Planning.PLAN_ID = Detail_Planning.PLAN_ID ");
                strJointure.AppendLine(" LEFT JOIN TALENT ON PLANNING.TALE_ID=TALENT.TALE_ID AND PLANNING.SOCI_CODE=TALENT.SOCI_CODE");
                strJointure.AppendLine(" LEFT JOIN Affaire on Planning.AFFA_ID=Affaire.AFFA_ID ");
                strJointure.AppendLine(" LEFT JOIN AGENT ON TALENT.AGEN_CODE = AGENT.AGEN_CODE AND AGENT.SOCI_CODE = TALENT.SOCI_CODE ");
                strJointure.AppendLine($" Where TYPL_CODE<>'{ CST_Plannings.STI_TYPE_PLANNING_AFFAIRE }'");
                // ' sélection des plannings de type = affaire

                strJointure_Affaire.AppendLine(" FROM Affaire LEFT OUTER JOIN Oeuvre ON Oeuvre.OEUV_ID = Affaire.OEUV_ID RIGHT OUTER JOIN Planning");
                strJointure_Affaire.AppendLine(" ON Affaire.SOCI_CODE = Planning.SOCI_CODE AND Affaire.AFFA_ID = Planning.AFFA_ID LEFT OUTER JOIN");
                strJointure_Affaire.AppendLine(" Detail_Planning ON Planning.PLAN_ID = Detail_Planning.PLAN_ID ");
                strJointure_Affaire.AppendLine(" LEFT JOIN TALENT ON PLANNING.TALE_ID=TALENT.TALE_ID AND PLANNING.SOCI_CODE=TALENT.SOCI_CODE");
                strJointure_Affaire.AppendLine(" LEFT JOIN Contractant ON Affaire.AFFA_CONT_COUR_ID = Contractant.CONT_ID");
                strJointure_Affaire.AppendLine(" LEFT JOIN AGENT ON TALENT.AGEN_CODE = AGENT.AGEN_CODE AND AGENT.SOCI_CODE = TALENT.SOCI_CODE ");
                strJointure_Affaire.AppendLine($" Where TYPL_CODE='{ CST_Plannings.STI_TYPE_PLANNING_AFFAIRE }'");

                // Filtre par dates:
                string strDateFilter = $"AND Planning.SOCI_CODE = '{SocieteCode}' AND ENGA_DATE_DEBU >='{critere.CritereDateStart.ToShortDateString()}' AND ENGA_DATE_FIN <='{critere.CritereDateEnd.ToShortDateString()}'";
                strJointure.AppendLine(strDateFilter);
                strJointure_Affaire.AppendLine(strDateFilter);


                // '& " LEFT JOIN Contractant ON Oeuvre.OEUV_PROD_DROI = Contractant.CONT_ID"
                if (critere.CritereItemId != null)
                {
                    if (bFicheComplete)
                    {
                        switch (critere.ListMode)
                        {
                            case EnumListMode.ListPlanningTalent:
                                strSQL.AppendLine($"{strSelectTalent} {strJointure} AND Planning.PLAN_ID IN ({ strSelectID } { strJointure } AND ENGA_PLAG <> '0' AND Planning.TALE_ID={ critere.CritereItemId })");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectTalent_Affaire} { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($"{strSelectID } {strJointure_Affaire } AND ENGA_PLAG <> '0' AND Planning.TALE_ID={ critere.CritereItemId})");
                                strSQL.AppendLine($" UNION { strSelectTalent } { strJointure } AND Planning.PLAN_ID IN ({ strSelectID }");
                                strSQL.AppendLine($"{strJointure } AND ENGA_PLAG = '0' AND Planning.TALE_ID={ critere.CritereItemId })");
                                strSQL.AppendLine($" UNION ");
                                strSQL.AppendLine($" {strSelectTalent_Affaire } { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($" {strSelectID } { strJointure_Affaire } AND ENGA_PLAG = '0' AND Planning.TALE_ID={ critere.CritereItemId })");
                                break;
                            case EnumListMode.ListPlanningOeuvre:
                                strSQL.AppendLine($"{strSelectOeuvre} {strJointure} AND Planning.PLAN_ID IN ({ strSelectID } { strJointure } AND ENGA_PLAG <> '0' AND Affaire.OEUV_ID={ critere.CritereItemId })");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectoeuvre_Affaire} { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($"{strSelectID } {strJointure_Affaire } AND ENGA_PLAG <> '0' AND Affaire.OEUV_ID={ critere.CritereItemId})");
                                strSQL.AppendLine($" UNION { strSelectOeuvre } { strJointure } AND Planning.PLAN_ID IN ({ strSelectID }");
                                strSQL.AppendLine($"{strJointure } AND ENGA_PLAG = '0' AND Affaire.OEUV_ID={ critere.CritereItemId })");
                                strSQL.AppendLine($" UNION ");
                                strSQL.AppendLine($" {strSelectoeuvre_Affaire } { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($" {strSelectID } { strJointure_Affaire } AND ENGA_PLAG = '0' AND Affaire.OEUV_ID={ critere.CritereItemId })");
                                break;
                        }
                    }
                    else
                    {
                        switch (critere.ListMode)
                        {
                            case EnumListMode.ListPlanningTalent:
                                strSQL.AppendLine($"{strSelectTalent } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND Planning.TALE_ID={ critere.CritereItemId }");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectTalent_Affaire } { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND Planning.TALE_ID={ critere.CritereItemId }");
                                strSQL.AppendLine($" UNION { strSelectTalent } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND Planning.TALE_ID={ critere.CritereItemId }");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectTalent_Affaire} { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND Planning.TALE_ID={ critere.CritereItemId}");
                                break;
                            case EnumListMode.ListPlanningOeuvre:
                                strSQL.AppendLine($"{strSelectOeuvre } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND Affaire.OEUV_ID={ critere.CritereItemId }");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectoeuvre_Affaire } { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND Affaire.OEUV_ID={ critere.CritereItemId }");
                                strSQL.AppendLine($" UNION { strSelectOeuvre } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND Affaire.OEUV_ID={ critere.CritereItemId }");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectoeuvre_Affaire} { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND Affaire.OEUV_ID={ critere.CritereItemId}");
                                break;
                        }
                    }
                }
                else if (string.IsNullOrEmpty(critere.CritereItemCode) == false)
                {
                    if (bFicheComplete)
                    {
                        switch (critere.ListMode)
                        {
                            case EnumListMode.ListPlanningAgent:
                                strSQL.AppendLine($"{strSelectAgent} {strJointure} AND Planning.PLAN_ID IN ({ strSelectID } { strJointure } AND ENGA_PLAG <> '0' AND Talent.AGEN_CODE={ critere.CritereItemCode })");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectTalent_Affaire} { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($"{strSelectID } {strJointure_Affaire } AND ENGA_PLAG <> '0' AND Talent.AGEN_CODE={ critere.CritereItemCode})");
                                strSQL.AppendLine($" UNION { strSelectAgent } { strJointure } AND Planning.PLAN_ID IN ({ strSelectID }");
                                strSQL.AppendLine($"{strJointure } AND ENGA_PLAG = '0' AND Talent.AGEN_CODE={ critere.CritereItemCode })");
                                strSQL.AppendLine($" UNION ");
                                strSQL.AppendLine($" {strSelectagent_Affaire } { strJointure_Affaire } AND Planning.PLAN_ID IN (");
                                strSQL.AppendLine($" {strSelectID } { strJointure_Affaire } AND ENGA_PLAG = '0' AND Talent.AGEN_CODE={ critere.CritereItemCode })");
                                break;
                        }
                    }
                    else
                    {
                        switch (critere.ListMode)
                        {
                            case EnumListMode.ListPlanningAgent:
                                strSQL.AppendLine($"{strSelectAgent } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND (Talent.AGEN_CODE='{ critere.CritereItemCode }'  OR Talent.TALE_AGEN_AUT1='{critere.CritereItemCode }' OR Talent.TALE_AGEN_AUT2='{ critere.CritereItemCode }')");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectagent_Affaire } { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG <> '0' AND (Talent.AGEN_CODE='{ critere.CritereItemCode }'  OR Talent.TALE_AGEN_AUT1='{ critere.CritereItemCode }' OR Talent.TALE_AGEN_AUT2='{ critere.CritereItemCode }')");
                                strSQL.AppendLine($" UNION { strSelectAgent } { strJointure}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND (Talent.AGEN_CODE='{ critere.CritereItemCode }'  OR Talent.TALE_AGEN_AUT1='{ critere.CritereItemCode }' OR Talent.TALE_AGEN_AUT2='{ critere.CritereItemCode }')");
                                strSQL.AppendLine(" UNION ");
                                strSQL.AppendLine($"{strSelectagent_Affaire} { strJointure_Affaire}");
                                strSQL.AppendLine($" AND ENGA_PLAG = '0' AND (Talent.AGEN_CODE='{ critere.CritereItemCode}'  OR Talent.TALE_AGEN_AUT1='{ critere.CritereItemCode }' OR Talent.TALE_AGEN_AUT2='{ critere.CritereItemCode }')");
                                break;
                        }
                    }
                }
                else
                {
                    return viewModels;
                }

                //' modification des ordres de tri pour les champs transformés
                // MMA: Je viens d'ajouter un tri par défaut.
                strSQL.AppendLine(" ORDER BY ENGA_DATE_DEBU ASC");
                //List<Planning> models = _context.Planning.SqlQuery(strSQL.ToString()).ToList();//sq.SqlQuery(strSQL.ToString()).ToList();
                //List<VMPlanning> viewModels = _mappingListContext.GetListViewModel<Planning, VMPlanning>(models);
                string sqlDb = strSQL.ToString();
                viewModels = _context.Database.SqlQuery<VMPlanning>(sqlDb).ToList();
                return viewModels;
            }
        }


        public bool PurgePlanning(DateTime dateDebut)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                using (var dbContextTransaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        string tableTemp = $"#purgePlanning_{CurrentUser.UserLogin}";

                        string strSQLSelect = $"SELECT det.PLAN_ID INTO {tableTemp}";
                        strSQLSelect += " FROM detail_planning det";
                        strSQLSelect += " GROUP BY PLAN_ID";
                        strSQLSelect += $" HAVING NOT MAX(convert(DATETIME, det.ENGA_DATE_FIN, 103)) > convert(DATETIME, {dateDebut.ToSqlValue()}, 103)";
                        _context.Database.ExecuteSqlCommand(strSQLSelect);

                        // Suppression des détails du planning
                        string sqlDeleteDetail = "DELETE det FROM Detail_Planning det ";
                        sqlDeleteDetail += $" INNER JOIN {tableTemp} pur on pur.PLAN_ID = det.PLAN_ID";
                        int nbDeletedDetail = _context.Database.ExecuteSqlCommand(sqlDeleteDetail);

                        // Suppression des planning
                        string sqlDeletePlanning = "DELETE pla FROM Planning pla ";
                        sqlDeletePlanning += $" INNER JOIN {tableTemp} pur on pur.PLAN_ID = pla.PLAN_ID";
                        int nbDeletedPlanning = _context.Database.ExecuteSqlCommand(sqlDeletePlanning);

                       _context.Database.ExecuteSqlCommand($" DROP TABLE {tableTemp}");
                        //Commit de la transaction
                        dbContextTransaction.Commit();
                        return true;
                    }
                    catch (System.Exception ex)
                    {
                        string str = ex.Message;
                        dbContextTransaction.Rollback();
                        return false;
                        throw;
                    }
                }
            }
        }
    }
}
