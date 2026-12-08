using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Business.Talents;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Business;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Base;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.ViewModels.Reports;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Ngdm.App.Enums.EnumParametrage;


namespace Ngdm.App.Business.GDA
{
    public class ServiceGDABoite : ServiceBase
    {
        MappingContext<AutoMapperGDAConfig> _mappingContext = null;
        public ServiceGDABoite(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }
        /// <summary>
        ///  YTR
        /// </summary>
        /// <typeparam name="VM"></typeparam>
        /// <param name="idBoite"></param>
        /// <param name="typeBoite"></param>
        /// <returns></returns>
        public List<VMBoiteArchive> ListeBoiteArchive(string typeBoite)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                List<VMBoiteArchive> lstViewModel = new List<VMBoiteArchive>();
                // List<VMBoite_Mandat> lstViewModelMandat = new List<VMBoite_Mandat>();
                string sqlDb = "";
                if (typeBoite == CST_Archives.STI_ARCHIVE_MANDAT_CODE)
                {
                    /*
                 strSQL = "SELECT BOIT_MAND_CODE AS CODE,Boite_MANDAT.CART_MAND_CODE,CONVERT(char(10),BOIT_DATE_CART,103),BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI,CART_LIEU_STOC,Boite_MANDAT.SOCI_CODE,BOIT_DATE_CART" _
            & " FROM Boite_Mandat " _
            & " LEFT JOIN CARTON_Mandat ON CARTON_MANDAT.CART_MAND_CODE = Boite_MANDAT.CART_MAND_CODE and CARTON_MANDAT.SOCI_CODE = Boite_MANDAT.SOCI_CODE " _
            & " Where Boite_MANDAT.SOCI_CODE = '" & strSociete & "'"    
                 */
                    strSQLSelect.AppendLine("SELECT BOIT_MAND_CODE as BOIT_CODE ,Boite_MANDAT.CART_MAND_CODE as CART_CODE,BOIT_DATE_CART,");
                    strSQLSelect.AppendLine(" BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI, ");
                    strSQLSelect.AppendLine("CART_LIEU_STOC,Boite_MANDAT.SOCI_CODE ");
                    strSQLFrom.AppendLine(" FROM Boite_Mandat ");
                    strSQLFrom.AppendLine("LEFT JOIN CARTON_Mandat ON CARTON_MANDAT.CART_MAND_CODE = Boite_MANDAT.CART_MAND_CODE and CARTON_MANDAT.SOCI_CODE = Boite_MANDAT.SOCI_CODE");
                    strSQLWhere.AppendLine($" and Boite_MANDAT.SOCI_CODE ='{SocieteCode}'");
                    //lstViewModelMandat = _context.Database.SqlQuery<VMBoite_Mandat>(sqlDb).ToList();
                    //return lstViewModelMandat;
                }
                else
                {
                    strSQLSelect.AppendLine("SELECT BOIT_ID,BOIT_CODE ,Boite.CART_CODE,BOIT_DATE_CART,");
                    strSQLSelect.AppendLine(" BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI,");
                    strSQLSelect.AppendLine("CART_LIEU_STOC,BOITE.SOCI_CODE");
                    strSQLFrom.AppendLine(" FROM Boite ");
                    strSQLFrom.AppendLine("LEFT JOIN CARTON ON CARTON.CART_CODE = Boite.CART_CODE and CARTON.SOCI_CODE = Boite.SOCI_CODE");
                    strSQLWhere.AppendLine($" and Boite.SOCI_CODE ='{SocieteCode}'");

                }
                sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMBoiteArchive>(sqlDb).ToList();
                return lstViewModel;
            }
        }


        public List<VM> Liste<VM>(ISearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                List<VM> lstViewModel = new List<VM>();
                // List<VMBoite_Mandat> lstViewModelMandat = new List<VMBoite_Mandat>();
                string sqlDb = "";
                if (critere.callingPage == "TabGDABoiteMandat")
                {
                    /*
                 strSQL = "SELECT BOIT_MAND_CODE AS CODE,Boite_MANDAT.CART_MAND_CODE,CONVERT(char(10),BOIT_DATE_CART,103),BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI,CART_LIEU_STOC,Boite_MANDAT.SOCI_CODE,BOIT_DATE_CART" _
            & " FROM Boite_Mandat " _
            & " LEFT JOIN CARTON_Mandat ON CARTON_MANDAT.CART_MAND_CODE = Boite_MANDAT.CART_MAND_CODE and CARTON_MANDAT.SOCI_CODE = Boite_MANDAT.SOCI_CODE " _
            & " Where Boite_MANDAT.SOCI_CODE = '" & strSociete & "'"    
                 */
                    strSQLSelect.AppendLine("SELECT BOIT_MAND_CODE ,Boite_MANDAT.CART_MAND_CODE,BOIT_DATE_CART,");
                    strSQLSelect.AppendLine(" BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI, ");
                    strSQLSelect.AppendLine("CART_LIEU_STOC,Boite_MANDAT.SOCI_CODE");
                    strSQLFrom.AppendLine(" FROM Boite_Mandat ");
                    strSQLFrom.AppendLine("LEFT JOIN CARTON_Mandat ON CARTON_MANDAT.CART_MAND_CODE = Boite_MANDAT.CART_MAND_CODE and CARTON_MANDAT.SOCI_CODE = Boite_MANDAT.SOCI_CODE");
                    strSQLWhere.AppendLine($" and Boite_MANDAT.SOCI_CODE ='{SocieteCode}'");


                    //lstViewModelMandat = _context.Database.SqlQuery<VMBoite_Mandat>(sqlDb).ToList();
                    //return lstViewModelMandat;
                }
                else
                {
                    strSQLSelect.AppendLine("SELECT BOIT_ID,BOIT_CODE ,Boite.CART_CODE,BOIT_DATE_CART,");
                    strSQLSelect.AppendLine(" BOIT_COMM,BOIT_OPER_CODE,BOIT_DATE_CREA,BOIT_DATE_MODI,");
                    strSQLSelect.AppendLine("CART_LIEU_STOC,BOITE.SOCI_CODE   ");
                    strSQLFrom.AppendLine(" FROM Boite ");
                    strSQLFrom.AppendLine("LEFT JOIN CARTON ON CARTON.CART_CODE = Boite.CART_CODE and CARTON.SOCI_CODE = Boite.SOCI_CODE");
                    strSQLWhere.AppendLine($" and Boite.SOCI_CODE ='{SocieteCode}'");

                }
                sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VM>(sqlDb).ToList();
                return lstViewModel;

            }
        }

        public VMBoite Delete(VMBoite item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = " DELETE FROM Boite  ";
                ChaineSQL += $" WHERE BOIT_CODE= '{item.BOIT_CODE}'";
                ChaineSQL += $" AND SOCI_CODE  = '{SocieteCode}'";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }
        public VMBoite SaveBoite(VMBoite viewModel)
        {
            using (EFDbContext _context = new EFDbContext())
            {

                Boite model = null;
                if (viewModel.BOIT_ID == 0)
                {
                    model = GetModelForInsert<VMBoite, Boite>(_context, viewModel);
                    model.BOIT_DATE_CREA = DateTime.Now;
                }
                else
                {
                    model = GetModelForUpdate<VMBoite, Boite>(_context, viewModel, item => item.BOIT_CODE == viewModel.BOIT_CODE);

                }
                model.BOIT_DATE_MODI = DateTime.Now;
                model.BOIT_OPER_CODE = CurrentUser.UserLogin;
                _context.SaveChanges();
                _mappingContext.SetViewModel<Boite, VMBoite>(model, viewModel);
                return viewModel;
            }
        }
     
        public VMBoiteArchive GetBoiteArchive(int? idBoite, string typeBoite)
        {
            if (idBoite == null)
                return new VMBoiteArchive();

            List<VMBoiteArchive> listeBoite = ListeBoiteArchive(typeBoite);
            VMBoiteArchive boite = listeBoite.FirstOrDefault(t => t.BOIT_CODE == idBoite);
            if (boite == null)
                return new VMBoiteArchive();
            return boite;
            // pas besoin du if car fait avec alias SQL dans  ListeBoiteArchive
            //if (typeBoite == "Mandat")
            //    boite.CART_CODE = boite.CART_MAND_CODE;
            //else
            //    boite.CART_CODE = boite.CART_CODE;


            // recBoiteArchive consommé service  ListeBoiteArchive
            // firstOrDefault de la liste retournée
            #region
            /*
                Public Function UnBoite(ByVal IdBoite As String, ByVal typeBoite As String) As Boite
                    Dim strSQL As String
                    On Error GoTo Gestion_Err
                    If recBoiteArchive.RecordCount > 0 Then
                        recBoiteArchive.MoveFirst
                        recBoiteArchive.Find "CODE = '" & IdBoite & "'"
                    End If
                    With recBoiteArchive
                        If .RecordCount > 0 And Not .EOF Then
                            UnBoite.societe = !Soci_Code
                            UnBoite.Code = !Code
                            If typeBoite = "Mandat" Then
                                UnBoite.Carton = !CART_MAND_CODE
                            Else
                                UnBoite.Carton = !CART_CODE
                            End If
                            UnBoite.LieuStokage = !CART_LIEU_STOC
                            UnBoite.DateMiseEnCarton = !BOIT_DATE_CART
                            UnBoite.Commentaire = !BOIT_COMM
                            UnBoite.Operateur = !BOIT_OPER_CODE
                            UnBoite.DateCreation = !BOIT_DATE_CREA
                            UnBoite.DateModification = !BOIT_DATE_MODI
                        End If
                    End With
                Gestion_fin:
                    On Error GoTo 0
                    Err.Clear
                    Exit Function
                    Resume
                Gestion_Err:
                    Select Case Err.Number
                        Case sti_erreur To sti_erreur_max
                            Err.Raise Err.Number, Err.Source, Err.Description
                        Case Else
                            RaiseError 9999, "STIBoite.UnBoite" & vbLf & Err.Description & vbLf & Err.Number
                    End Select
                End Function              
             */
            #endregion
        }
    }
}
