using Ngdm.App.Business.Base;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.GDA
{
    public class ServiceGDACarton : ServiceBase
    {

        MappingContext<AutoMapperGDAConfig> _mappingContext = null;
        public ServiceGDACarton(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperGDAConfig>(SocieteCode);
        }


        public VMCartonArchive GetCartonArchive(string idCarton, string typeCarton)
        {
            if (idCarton == null)
                return new VMCartonArchive();
            List<VMCartonArchive> _listCartonArchMandat = ListCartonArchive(typeCarton);
            VMCartonArchive cartonVM = _listCartonArchMandat.FirstOrDefault(m => m.CART_CODE == idCarton);
            if (cartonVM == null)
                return new VMCartonArchive();
            return cartonVM;
            #region
            /*
Public Function recListeCartonArchive(ByVal typeCarton As String, ByVal strSociete As String, _
                                Optional ByVal strFiltre As String = "", _
                                Optional ByVal strCritere As String = "", _
                                Optional ByVal strTri As String = "1", _
                                Optional ByVal strSens As String = "ASC" _
                                ) As ADODB.Recordset

    Dim strSQL As String
    Dim strRecherche As String
    On Error GoTo recListeCartonsArchive_err
    
    strSQL = ""
    strRecherche = Filtre(strFiltre)
    'NBA Fiche le 16/11/2015
    If typeCarton <> "Mandat" Then
        strSQL = "SELECT CART_CODE AS CODE,CART_LIEU_STOC,CONVERT(char(10),CART_DATE_STOC,103),CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,Carton.SOCI_CODE" _
            & " FROM Carton " _
            & " Where Carton.SOCI_CODE = '" & strSociete & "'"
    Else
        strSQL = "SELECT CART_MAND_CODE AS CODE,CART_LIEU_STOC,CONVERT(char(10),CART_DATE_STOC,103),CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,Carton_Mandat.SOCI_CODE" _
            & " FROM Carton_Mandat " _
            & " Where Carton_Mandat.SOCI_CODE = '" & strSociete & "'"
    End If
         
    If strRecherche <> "" Then
       strSQL = strSQL & " AND " & strRecherche
    End If
    
    strTri = Replace(strTri, " 3 ", " CART_DATE_STOC ")
    
    strSQL = strSQL & " ORDER BY " & strTri
    strSQL = strSQL & " " & strSens
    With recCartonArchive
        If Not (.State = adStateClosed) Then
            .Close
        End If
        'PAD 22102010
           .CursorLocation = adUseClient
           .Properties("Update Criteria").Value = adCriteriaTimeStamp
        'PAD 22102010
        .Open strSQL, cn, adOpenStatic, adLockOptimistic, adCmdText
    End With
    * 
             * 
             * 
Public Function UnCarton(ByVal IdCarton As String) As Carton

    Dim strSQL As String
    On Error GoTo Gestion_Err
    If recCartonArchive.RecordCount > 0 Then
        recCartonArchive.MoveFirst
        recCartonArchive.Find "CODE = '" & IdCarton & "'"
    End If
    With recCartonArchive
        If .RecordCount > 0 And Not .EOF Then
            UnCarton.societe = !Soci_Code
            UnCarton.Code = !Code
            UnCarton.LieuStokage = !CART_LIEU_STOC
            UnCarton.DateStockage = !CART_DATE_STOC
            UnCarton.Commentaire = !CART_COMM
            UnCarton.Operateur = !CART_OPER_CODE
            UnCarton.DateCreation = !CART_DATE_CREA
            UnCarton.DateModification = !CART_DATE_MODI
        End If
    End With
End Function
             */
            #endregion


        }
        public List<VMCartonArchive> ListCartonArchive(string typeCarton)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQL = new StringBuilder();
                List<VMCartonArchive> lstViewModel = new List<VMCartonArchive>();
                string sqlDb = "";

                if (typeCarton != CST_Archives.STI_ARCHIVE_MANDAT_CODE)
                {
                    strSQL.AppendLine("SELECT CART_CODE,CART_LIEU_STOC ,CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,SOCI_CODE");
                    strSQL.AppendLine("FROM Carton");
                    strSQL.AppendLine($"Where Carton.SOCI_CODE='{SocieteCode}'");
                }
                else
                {
                    strSQL.AppendLine("SELECT CART_MAND_CODE as CART_CODE,CART_LIEU_STOC ,CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,SOCI_CODE");
                    strSQL.AppendLine("FROM Carton_Mandat");
                    strSQL.AppendLine($"Where Carton_Mandat.SOCI_CODE='{SocieteCode}'");
                }
                sqlDb = strSQL.ToString();
                lstViewModel = _context.Database.SqlQuery<VMCartonArchive>(sqlDb).ToList();
                return lstViewModel;

                #region
                //strSQL = "SELECT CART_CODE AS CODE,CART_LIEU_STOC,CONVERT(char(10),CART_DATE_STOC,103),CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,Carton.SOCI_CODE" _
                //    & " FROM Carton " _
                //    & " Where Carton.SOCI_CODE = '" & strSociete & "'"                     
                //             */
                //}
                //    else
                //    {
                // strSQLSelect.AppendLine("SELECT BOIT_ID,BOIT_CODE ,Boite.CART_CODE,BOIT_DATE_CART,");
                /*
                strSQL = "SELECT CART_MAND_CODE AS CODE,CART_LIEU_STOC,CONVERT(char(10),CART_DATE_STOC,103),CART_DATE_STOC,CART_COMM,CART_OPER_CODE,CART_DATE_CREA,CART_DATE_MODI,Carton_Mandat.SOCI_CODE" _
      & " FROM Carton_Mandat " _
      & " Where Carton_Mandat.SOCI_CODE = '" & strSociete & "'"
      */

                #endregion

            }

        }
    }
}
