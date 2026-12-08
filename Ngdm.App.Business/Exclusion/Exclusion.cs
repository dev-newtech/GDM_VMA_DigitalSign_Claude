using Microsoft.VisualBasic;
using Ngdm.App.Business.Base;
using Ngdm.App.Enums.Constants;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;

using System;
using System.Data;
using System.Data.SqlClient;
namespace Ngdm.App.Business.Exclusion
{
    public class ServiceExclusion : ServiceBase
    {


        //                                     CLASS STIExclusion
        //
        //       Cette classe fournit les services relatifs à la pose de verrous sur une table.
        //       Permet de controler le fait que certaine fonctionnalités de l'application ne seront accessibles que
        //       par 1 utilisateur à la fois pour certains travaux
        //
        //       Méthodes :
        //
        //               prend : pose un verrou de type lecture ou écriture sur une table Mutex_...
        //                       Il existe 2 types de verrou :
        //                           - LECTEUR : n verrous peuvent être posés, mais à l'exclusion du verrou REDACTEUR
        //                           - REDACTEUR : 1 seul verrou peut être posé et exclue la pose de tout verrou LECTEUR
        //                       Si l'on récupère une erreur, c'est que la pose du verrou spécifié n'est pas possible
        //
        //               Libere : supprime le verrou
        //
        //
        //       Attention : ne gère pas des verrous multiples dans une même instance,
        //                   si besoin il faut instancier plusieurs fois cette classe pour poser d'autres verrous
        //
        //

        private SqlConnection cnVerrou = null;
        private SqlConnection cnVerrouAll = null;
        private DataSet recVerrou = null;
        private DataSet recVerrouAll = null;
        private string Verrou = "";
        private string VerrouAll = "";
        private int TransactionVerrouEnCours = 0;
        private int TransactionVerrouEnCoursAll = 0;

        private SqlTransaction transactionVerrou;
        private SqlTransaction transactionVerrouAll;

        public ServiceExclusion(VMUserProfile currentUser) : base(currentUser){}

        public bool Prend(string TypeVerrou, string Ressource, bool bsociete = true)
        {
            bool result = false;
            string szSQL = "";
            // verrou par société
            if (bsociete)
            {
                Ressource = Ressource + "_" + SocieteCode;
            }
            try
            {
                // test existence de la table
                // la créer avec les droits opérateurs si elle n'existe pas
                szSQL = "if not exists (select * from sysobjects where id = object_id(N'[" + Ressource + "]') " + " and OBJECTPROPERTY(id, N'IsUserTable') = 1)" + " BEGIN" + " CREATE TABLE [" + Ressource + "] (" 
                    + " [MUEC_ID] [numeric](18, 0) IDENTITY (1, 1) NOT NULL" + " ) ON [PRIMARY]" 
                    + " GRANT  SELECT ,  INSERT ,  DELETE ,  UPDATE  ON [" + Ressource
                    + "]  TO [" + CST_Operateurs.STI_ROLE_OPERATEUR + "]" 
                    + " EXEC sp_changeobjectowner '" + Ressource + "', 'dbo'" + " End" + " ";

                SqlCommand TempCommand = null;
                TempCommand = gdmSqlConnection.CreateCommand();
                TempCommand.CommandText = szSQL;
                TempCommand.ExecuteNonQuery();
                // pose du verrou toutes socéiétés
                if (!bsociete)
                {
                    if (TransactionVerrouEnCoursAll == 0)
                    {
                        //version sql2005
                        //szSQL = "SELECT * FROM " & Ressource & " TABLOCKX HOLDLOCK"
                        //version sql2014
                        //szSQL = "SELECT * FROM " & Ressource & " with(TABLOCKX, HOLDLOCK)"
                        szSQL = "SELECT * FROM " + Ressource + " with(TABLOCK, HOLDLOCK)";
                        VerrouAll = TypeVerrou;
                        if (recVerrouAll == null)
                        {
                            recVerrouAll = new DataSet();
                        }
                        //voir avec sst ***********
                        SqlCommand commandVerrouAll = new SqlCommand(szSQL, cnVerrouAll);
                        transactionVerrouAll = cnVerrouAll.BeginTransaction();
                        //UPGRADE_ISSUE: (2064) ADODB.Connection property cnVerrouAll.CommandTimeout was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
                        commandVerrouAll.CommandTimeout = 2;
                        //cnVerrouAll.setTimeout(2);
                        //*************
                        if (TypeVerrou == CST_Common.STI_LECTEUR)
                        {
                            SqlDataAdapter adap = new SqlDataAdapter(szSQL, cnVerrouAll);
                            recVerrouAll.Tables.Clear();
                            adap.Fill(recVerrouAll);
                        }
                        else
                        {
                            SqlDataAdapter adap_2 = new SqlDataAdapter(szSQL, cnVerrouAll);
                            recVerrouAll.Tables.Clear();
                            adap_2.Fill(recVerrouAll);
                        }

                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                }

                // pose du verrou par société
                if (bsociete)
                {
                    if (TransactionVerrouEnCours == 0 && bsociete)
                    {
                        szSQL = "SELECT * FROM " + Ressource + " with(TABLOCK, HOLDLOCK)";
                        Verrou = TypeVerrou;
                        if (recVerrou == null)
                        {
                            recVerrou = new DataSet();
                        }
                        //voir avec sst
                        transactionVerrou = cnVerrou.BeginTransaction();
                        SqlCommand commandVerrou = new SqlCommand(szSQL, cnVerrou);
                        //UPGRADE_ISSUE: (2064) ADODB.Connection property cnVerrou.CommandTimeout was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx

                        commandVerrou.CommandTimeout = 2;
                        if (TypeVerrou == CST_Common.STI_LECTEUR)
                        {
                            SqlDataAdapter adap_3 = new SqlDataAdapter(szSQL, cnVerrou);
                            recVerrou.Tables.Clear();
                            adap_3.Fill(recVerrou);
                        }
                        else
                        {
                            SqlDataAdapter adap_4 = new SqlDataAdapter(szSQL, cnVerrou);
                            recVerrou.Tables.Clear();
                            adap_4.Fill(recVerrou);
                        }

                        result = true;
                    }
                    else
                    {
                        result = false;
                    }
                }
                return result;
            }
            catch
            {
                if (TransactionVerrouEnCours == 1)
                {
                    //voir avec sst 02/102017
                    //UPGRADE_ISSUE: (2064) ADODB.Connection method cnVerrou.RollbackTrans was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
                    //cnVerrou.RollbackTrans();
                    //voir avec sst 

                    transactionVerrou.Rollback();
                }
                if (TransactionVerrouEnCoursAll == 1)
                {
                    //UPGRADE_ISSUE: (2064) ADODB.Connection method cnVerrouAll.RollbackTrans was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
                    transactionVerrouAll.Rollback();
                }
                //UPGRADE_WARNING: (2081) Err.Number has a new behavior. More Information: http://www.vbtonet.com/ewis/ewi2081.aspx
                result = false;
                return result;
            }

        
        }


        public bool Libere()
        {

            bool result = false;
            if (TransactionVerrouEnCours == 1)
            {
                //UPGRADE_ISSUE: (2064) ADODB.Connection method cnVerrou.RollbackTrans was not upgraded. More Information: http://www.vbtonet.com/ewis/ewi2064.aspx
                //voir avec sst 
                //cnVerrou.RollbackTrans();
                transactionVerrou.Rollback();
                result = true;
            }
            else
            {
                result = false;
            }

            if (TransactionVerrouEnCoursAll == 1)
            {
                transactionVerrouAll.Rollback();
            }
            else
            {
                result = false;
            }
            return result;
        }

        ~ServiceExclusion()
        {
            cnVerrou = null;
            recVerrou = null;
        }
    }
}