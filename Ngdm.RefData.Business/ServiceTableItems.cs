using Ngdm.RefData.ViewModels;
using Ngdm.RefData.ViewModels.Core;
using Ngdm.RefData.ViewModels.Enums;
using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using Ngdm.App.Entities;
using System.Linq.Expressions;
using System.Data.Entity;
using System.Diagnostics;
using Ngdm.App.Core.RefData;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Mapping;
using Ngdm.App.ViewModels.Core;
using Ngdm.App.Business.Base;
using System.Globalization;
using Ngdm.App.ViewModels;

namespace Ngdm.RefData.Business
{
    public class ServiceTableItems : ServiceBase
    {
        MappingContext<AutoMapperRefDataConfig> _mappingContext = null;
        public ServiceTableItems(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperRefDataConfig>(SocieteCode);
        }

        /// <summary>
        /// récupérer le VMTableWrapper
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public VMTableWrapper GetTableData(string tableName)
        {
            // Récupérer les données brutes de SQL Server
            DataTable dtItems = GetDataTable(tableName);
            VMTableWrapper tableWrapper = new VMTableWrapper() { TableName = tableName };

            tableWrapper.Items = new List<VMTableItem>();
           
            // Récupérer le descipteur;tableDesc
            ServiceTableDesc serviceTableDesc = new Business.ServiceTableDesc();
            VMTableDesc tableDesc = serviceTableDesc.GetTableConfig(tableName);
            tableWrapper.Table_Title = tableDesc.Table_Title;
           // Récupérer les columnDesc de type CodeRef
           List <VMColumnDesc> lstColDescCodeRef = GetColumnDescByType(tableDesc, EnumColDict.CodeRef);
            tableWrapper.CodeRefColumnDesc = lstColDescCodeRef;

            // Récupérer les columnDesc de type Libelle
            List<VMColumnDesc> lstColDescLibelle = GetColumnDescByType(tableDesc, EnumColDict.Libelle);
            tableWrapper.LibelleColumnDesc = lstColDescLibelle;

            // Récupérer les columnDesc de type Bool
            // DONE Marwa
            List<VMColumnDesc> lstColDescBool = GetColumnDescByType(tableDesc, EnumColDict.Boolean);
            tableWrapper.BooleanColumnDesc = lstColDescBool;

            //dictionnaire pour transformer les bool en string
            List<VMColumnDesc> lstColDescBoolTostring = GetColumnDescByType(tableDesc, EnumColDict.Boolean);
            tableWrapper.BooleanToStringColumnDesc = lstColDescBoolTostring;

            //dictionnaire pour les libelles int 

            List<VMColumnDesc> lstColDescNumeric = GetColumnDescByType(tableDesc, EnumColDict.Numeric);
            tableWrapper.NumericColumnDesc = lstColDescNumeric;

            // Récupérer les columnDesc de type Date
            // DONE Marwa
            List<VMColumnDesc> lstColDescDate = GetColumnDescByType(tableDesc, EnumColDict.Date);
            tableWrapper.DateColumnDesc = lstColDescDate;

            // Récupérer les columnDesc de type Radio
            // DONE Marwa
            List<VMColumnDesc> lstColDescRadioBtn = GetColumnDescByType(tableDesc, EnumColDict.RadioBtn);
            tableWrapper.RadioBtnColumnDesc = lstColDescRadioBtn;

            List<VMColumnDesc> lstColDescBooleanRadioToString = GetColumnDescByType(tableDesc, EnumColDict.RadioBtn);
            tableWrapper.BooleanRadioToStringColumnDesc = lstColDescBooleanRadioToString;

            // Parcourir des rows
            foreach (DataRow itemRow in dtItems.Rows)
            {
                // Initialiser un item
                VMTableItem item = new VMTableItem();
                #region fillMainPro
                if (tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == "SocieteMain") != null)
                {
                    string colNameSocieteMain = GetTableColumnDesc(tableDesc, EnumColMain.SocieteMain).ModelAttri;
                    // Identifiant la societé en cours 
                    item.SocieteMain = itemRow[colNameSocieteMain].GetStringValue();
                }
                string colNameId = GetTableColumnDesc(tableDesc, EnumColMain.Id).ModelAttri;
                string colNameCodeMain = GetTableColumnDesc(tableDesc, EnumColMain.CodeMain).ModelAttri;
                string colNameLibelleMain = GetTableColumnDesc(tableDesc, EnumColMain.LibelleMain).ModelAttri;
                string colNameIsDeleted = "";
                string colNameDeleteDate = "";
                if (tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == "IsDeleted") != null)
                {

                    colNameIsDeleted = GetTableColumnDesc(tableDesc, EnumColMain.IsDeleted).ModelAttri;
                    colNameDeleteDate = GetTableColumnDesc(tableDesc, EnumColMain.DeleteDate).ModelAttri;
                    // Item supprimé (Oui ou Non)
                    item.IsDeletedStr = itemRow[colNameIsDeleted].GetStringValue();
                    item.IsDeleted = item.IsDeletedStr.IsTrue();
                    // Date de suppression de l'item
                    item.DeleteDate = itemRow[colNameDeleteDate].GetDateValue();

                }
                else
                {
                    colNameIsDeleted = null;
                    colNameDeleteDate = null;

                }
                string colNameCreateDate = GetTableColumnDesc(tableDesc, EnumColMain.CreateDate).ModelAttri;
                string colNameUpdateDate = GetTableColumnDesc(tableDesc, EnumColMain.UpdateDate).ModelAttri;
                string colNameUpdateUser = GetTableColumnDesc(tableDesc, EnumColMain.UpdateUser).ModelAttri;

                // Identifiant de l'item (PK)
                item.id = itemRow[colNameId].GetIntValue();

                // Code de l'item
                item.CodeMain = itemRow[colNameCodeMain].GetStringValue();
                // Libelé principal de l'item
                item.LibelleMain = itemRow[colNameLibelleMain].GetStringValue();

                // Date de création de l'item
                item.CreateDate = itemRow[colNameCreateDate].GetDateValue();

                // Date de mise à jour de l'item
                item.UpdateDate = itemRow[colNameUpdateDate].GetDateValue();
                // Utilisateur de mise à jour de l'item
                item.UpdateUser = itemRow[colNameUpdateUser].GetStringValue();
                #endregion
                #region colDictionnary
                // CodeRefValues 
                item.CodeRefValues = new Dictionary<string, string>();

                // Parcourir les liste des colonnes desc (Dictionnaire)
                foreach (VMColumnDesc columnDesc in lstColDescCodeRef)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    string columnValue = itemRow[propName].GetStringValue();

                    // Compléter les propriétés du colDesc qu'on peut récupérer via le catalog SQl Server AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    item.CodeRefValues.Add(propName, columnValue);

                }

                // LibelleValues 
                item.LibelleValues = new Dictionary<string, string>();

                // Parcourir les liste des colonnes desc (Dictionnaire)
                foreach (VMColumnDesc columnDesc in lstColDescLibelle)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    string columnValue = itemRow[propName].GetStringValue();

                    // Compléter les propriétés du colDesc qu'on peut récupérer via le catalog SQl Server  AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    item.LibelleValues.Add(propName, columnValue);
                }
                // NumericValues 
                item.NumericValues = new Dictionary<string, decimal?>();

                // Parcourir les liste des colonnes desc (Dictionnaire)
                foreach (VMColumnDesc columnDesc in lstColDescNumeric)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    decimal? columnValue = itemRow[propName].GetNullableDecimalValue();

                    // Compléter les propriétés du colDesc qu'on peut récupérer via le catalog SQl Server  AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    item.NumericValues.Add(propName, columnValue);
                }


                // BooleanValues 
                // DONE Marwa
                item.BooleanValues = new Dictionary<string, bool>();

                //sert dans l'affichge de la liste (true => 'O')
                item.BooleanToStringValues = new Dictionary<string, string>();
                // Récupérer les columnDesc de type Boolean
                foreach (VMColumnDesc columnDesc in lstColDescBool)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    bool columnValue = itemRow[propName].GetBoolValue();
                    item.BooleanToStringValues.Add(propName, columnValue.ToStrBool());
                    // Compléter les propriétés du colDesc qu'on peut récupérer via le catalog SQl Server AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    //AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    item.BooleanValues.Add(propName, columnValue);
                }

                // DateValues 
                // DONE Marwa
                item.DateValues = new Dictionary<string, DateTime?>();
                // Récupérer les columnDesc de type Dates
                foreach (VMColumnDesc columnDesc in lstColDescDate)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    DateTime? columnValue = itemRow[propName].GetDateValue();

                    // Compléter les propriétés du colDesc qu'on peut récupérer via le catalog SQl Server
                    // AppendColDescFromCatalog(columnDesc, propName, dtItems);
                    item.DateValues.Add(propName, columnValue);
                }
                // RadioValues 
                // DONE Marwa
                item.RadioBtnValues = new Dictionary<string, bool>();
                item.BooleanRadioToStringValues = new Dictionary<string, string>();

                foreach (VMColumnDesc columnDesc in lstColDescRadioBtn)
                {
                    // Nom de la colonne
                    string propName = columnDesc.ModelAttri;

                    // Récupérer la valeur de la dataRow
                    bool columnValue = itemRow[propName].GetBoolValue();
                    item.BooleanRadioToStringValues.Add(propName, columnValue.ToStrBool());

                    item.RadioBtnValues.Add(propName, columnValue);
                }

                #endregion

                // Juste avant l'ajout, renseigner le tableName
                item.TableName = tableName;

                // Ajout du Item à la liste
                tableWrapper.Items.Add(item);
            }
            return tableWrapper;
        }
        /// <summary>
        /// compter le nombre des elements que l'écran va contenir 
        /// selon ce nombre , la taille de popup varie.
        /// </summary>
        /// <param name="tableWrapper"></param>
        /// <param name="tableDesc"></param>
        /// <returns></returns>
        public int GetNombreDesElements(VMTableWrapper tableWrapper, VMTableDesc tableDesc)
        {
            int nbreElmntDictCodeRef = tableWrapper.CodeRefColumnDesc.Count();
            int nbreElmntDictLibelle = tableWrapper.LibelleColumnDesc.Count();
            int nbreElmntDictBoolean = tableWrapper.BooleanColumnDesc.Count();
            int nbreElmntDictNumeric = tableWrapper.NumericColumnDesc.Count();
            int nbreElmntDictDate = tableWrapper.DateColumnDesc.Count();
            int nbreElmntDictRadioBtn = tableWrapper.RadioBtnColumnDesc.Count();
            VMColumnDesc ExistSupp =   tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == "IsDeleted");
            VMColumnDesc ExistDateSupp = tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == "DeleteDate");

            int elmntSupp = ExistSupp.ObjectToIntValue();
            int elmntDate = ExistDateSupp.ObjectToIntValue();

            // ajout 5 car le code , le libellé , l'opérateur, la date de modification, et 
            //la date de création sont toujours présents dans l'ecran
            int somme = nbreElmntDictCodeRef
                      + nbreElmntDictLibelle
                      + nbreElmntDictBoolean
                      + nbreElmntDictNumeric
                      + nbreElmntDictDate
                      + nbreElmntDictRadioBtn + elmntSupp + elmntDate + 5;

            if (somme < 9)
            {
                somme++;
            }
            else if (somme > 13)
            {
                somme--;
            }
            return somme;
        }

        public void DeleteRefData(VMTableItem tableItem)
        {
            ServiceTableDesc serviceTableDesc = new Business.ServiceTableDesc();
            VMTableDesc tableDesc = serviceTableDesc.GetTableConfig(tableItem.TableName);

            string colNameCodeMain = GetTableColumnDesc(tableDesc, EnumColMain.CodeMain).ModelAttri;
            string colNameId = GetTableColumnDesc(tableDesc, EnumColMain.Id).ModelAttri;

            if (tableItem.id != 0)
            {
                string sqlDelete = $"DELETE {tableItem.TableName} WHERE {colNameId} = {tableItem.id}";
                using (EFDbContext _context = new EFDbContext())
                {
                    int nbrDelete = _context.Database.ExecuteSqlCommand(sqlDelete);
                    RefDataUI.DropDataCache(tableItem.TableName);
                }
            }
            else
                return;
        }

        /// <summary>
        /// Enregistrer le nouveau tableItem ! 
        /// </summary>
        /// <param name="viewModelTableItem"></param>
        public VMTableItem SaveRefData(VMTableItem viewModelTableItem)
        {
            if (viewModelTableItem == null)
                return null;

            // Renseigner isDeletedStr
            viewModelTableItem.IsDeletedStr = viewModelTableItem.IsDeleted.ToStrBool();

            if (string.IsNullOrEmpty(viewModelTableItem.TableName))
                return null;
            ServiceTableDesc serviceTableDesc = new Business.ServiceTableDesc();
            VMTableDesc tableDesc = serviceTableDesc.GetTableConfig(viewModelTableItem.TableName);
            using (EFDbContext _context = new EFDbContext())
            {
                var connection = ConfigurationManager.ConnectionStrings["EFDbContext"].ConnectionString;
                connection = connection.ToSqlConnection();
                SqlConnection connexion = new SqlConnection(connection);
                connexion.Open();
                int CurrentID = 0;
                if (viewModelTableItem.id == 0)
                {
                    string sqlInsert = getInsertFieldValues(tableDesc, viewModelTableItem);
                    //SCOPE_IDENTITY() : get the last id inserted
                    string sqlInsertC = sqlInsert + ";SELECT SCOPE_IDENTITY();";
                    using (SqlCommand sqlcommand = new SqlCommand(sqlInsertC, connexion))
                    {
                        //int nbrInsert = _context.Database.ExecuteSqlCommand(sqlInsert);
                        //Récupérer le ID aprés insertion
                        CurrentID = Convert.ToInt32(sqlcommand.ExecuteScalar());
                        RefDataUI.DropDataCache(viewModelTableItem.TableName);
                        //Récupérer le ID aprés insertion
                        viewModelTableItem.id = CurrentID;

                    }

                }
                else
                {
                    string sqlUpdate = getUpdateFieldValues(tableDesc, viewModelTableItem);
                    int nbrUpdate = _context.Database.ExecuteSqlCommand(sqlUpdate);
                    //25/04/2017 -Correction BUG: date de modification ne change pas 
                    DateTime? today = DateTime.Now;
                    viewModelTableItem.UpdateDate = today;
                    RefDataUI.DropDataCache(viewModelTableItem.TableName);
                }
                _context.SaveChanges();
            }
            return viewModelTableItem;
        }


        private string getInsertFieldValues(VMTableDesc tableDesc, VMTableItem viewModelTableItem)
        {
            StringBuilder strFieldValues = new StringBuilder();
            string filedPart = "{0},";
            string filedValuePart = "'{0}',";
            string filedValuePartDecimal = "{0},";
            string filedPartEnd = "{0}";
            string filedValuePartEnd = "'{0}'";
            #region remplir strField par les noms champs 
            //contient les nom des champs tels que dans la base concatiné! 
            StringBuilder strField = new StringBuilder();


            string colNameId = GetTableColumnDesc(tableDesc, EnumColMain.Id).ModelAttri;

            string colNameCodeMain = GetTableColumnDesc(tableDesc, EnumColMain.CodeMain).ModelAttri;
            string colNameLibelleMain = GetTableColumnDesc(tableDesc, EnumColMain.LibelleMain).ModelAttri;
            string colNameCreateDate = GetTableColumnDesc(tableDesc, EnumColMain.CreateDate).ModelAttri;
            string colNameUpdateDate = GetTableColumnDesc(tableDesc, EnumColMain.UpdateDate).ModelAttri;
            string colNameUpdateUser = GetTableColumnDesc(tableDesc, EnumColMain.UpdateUser).ModelAttri;
            string colNameSocieteCode = "";
            if (GetTableColumnDesc(tableDesc, EnumColMain.SocieteMain) != null)
            {
                colNameSocieteCode = GetTableColumnDesc(tableDesc, EnumColMain.SocieteMain).ModelAttri;
            }
            else
            {
                colNameSocieteCode = null;
            }
            // Récupérer les columnDesc de type CodeRef
            List<VMColumnDesc> lstColDescCodeRef = GetColumnDescByType(tableDesc, EnumColDict.CodeRef);
            // Récupérer les columnDesc de type Libelle
            List<VMColumnDesc> lstColDescLibelle = GetColumnDescByType(tableDesc, EnumColDict.Libelle);
            // Récupérer les columnDesc de type Bool
            List<VMColumnDesc> lstColDescBool = GetColumnDescByType(tableDesc, EnumColDict.Boolean);
            // Récupérer les columnDesc de type int
            List<VMColumnDesc> lstColDescNumeric = GetColumnDescByType(tableDesc, EnumColDict.Numeric);

            // Récupérer les columnDesc de type Date
            List<VMColumnDesc> lstColDescDate = GetColumnDescByType(tableDesc, EnumColDict.Date);

            // Récupérer les columnDesc de type radio
            List<VMColumnDesc> lstColDescRadioBtn = GetColumnDescByType(tableDesc, EnumColDict.RadioBtn);


            // Remplissage de l'objet - dict combobox
            strField.AppendFormat(filedPart, colNameCodeMain);
            strFieldValues.AppendFormat(filedValuePart, StringSqlExtension.FormatSql(viewModelTableItem.CodeMain));
            strField.AppendFormat(filedPart, colNameLibelleMain);
            strFieldValues.AppendFormat(filedValuePart, StringSqlExtension.FormatSql(viewModelTableItem.LibelleMain));
            string colNameIsDeleted = "";
            string colNameDeleteDate = "";
            if (GetTableColumnDesc(tableDesc, EnumColMain.IsDeleted) != null)
            {
                colNameIsDeleted = GetTableColumnDesc(tableDesc, EnumColMain.IsDeleted).ModelAttri;
                colNameDeleteDate = GetTableColumnDesc(tableDesc, EnumColMain.DeleteDate).ModelAttri;
                strField.AppendFormat(filedPart, colNameIsDeleted);
                strFieldValues.AppendFormat(filedValuePart, viewModelTableItem.IsDeleted.ToStrBool());
                strField.AppendFormat(filedPart, colNameDeleteDate);
                strFieldValues.AppendFormat(filedValuePart, viewModelTableItem.DeleteDate.ToSqlDate());

            }
            else
            {
                colNameIsDeleted = null;
                colNameDeleteDate = null;
            }

            //affecter la date du jour de modification !
            DateTime? today = DateTime.Now;
            strField.AppendFormat(filedPart, colNameUpdateDate);
            strFieldValues.AppendFormat(filedValuePart, today.ToSqlDate());
            strField.AppendFormat(filedPart, colNameCreateDate);
            strFieldValues.AppendFormat(filedValuePart, today.ToSqlDate());

            foreach (VMColumnDesc refDataColDesc in lstColDescCodeRef)
            {

                string propName = refDataColDesc.ModelAttri;

                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.CodeRefValues[propName].GetStringValue(true); // true envoyé GetStringValue pour ne pas générer '' sur les FK
                strFieldValues.AppendFormat(filedValuePart, columnValue);
            }
            // Remplissage de l'objet - dict boolean qui sont des chars dans la base et non pas des bool
            foreach (VMColumnDesc refDataColDesc in lstColDescBool)
            {
                string propName = refDataColDesc.ModelAttri;
                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.BooleanValues[propName]./*GetBoolValue().*/ToStrBool();
                //Mise à jour du dictionnaire boolean pour l'affichage dans le grid 
                viewModelTableItem.BooleanToStringValues[propName] = columnValue;

                strFieldValues.AppendFormat(filedValuePart, columnValue);

            }
            // Remplissage de l'objet - dict Radio
            foreach (VMColumnDesc refDataColDesc in lstColDescRadioBtn)
            {
                string propName = refDataColDesc.ModelAttri;
                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.RadioBtnValues[propName]./*GetBoolValue().*/ToStrBool();
                viewModelTableItem.BooleanRadioToStringValues[propName] = columnValue;

                strFieldValues.AppendFormat(filedValuePart, columnValue);

            }
            // Remplissage de l'objet - dict Libelle
            foreach (VMColumnDesc refDataColDesc in lstColDescLibelle)
            {
                string propName = refDataColDesc.ModelAttri;

                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.LibelleValues[propName].GetStringValue(true);//// true envoyé GetStringValue pour ne pas générer '' 

                //tester le type de propname si il est decimal ou varchar 
                //selon ce test on va enlever ou laisser les '' .
                //pour cela ajouter une colonne datatype qui définie 
                //le datatype de viewModelAttri dont la valeur est libellée
                // test => string a= refDataColDesc.DataType;
                //if(a!="varchar"){
                //int columnValueToInt = columnValue.ToIntValue();
                //strFieldValues.AppendFormat(filedValuePart, columnValueToInt);
                //}
                //else
                strFieldValues.AppendFormat(filedValuePart, columnValue);
            }
            //lstColDescLibelleInt
            foreach (VMColumnDesc refDataColDesc in lstColDescNumeric)
            {
                string propName = refDataColDesc.ModelAttri;
                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.NumericValues[propName].GetNullableDecimalValue().ToSqlValue();

                strFieldValues.AppendFormat(filedValuePartDecimal, columnValue);
            }
            // Remplissage de l'objet - dict Libelle
            foreach (VMColumnDesc refDataColDesc in lstColDescDate)
            {
                string propName = refDataColDesc.ModelAttri;
                strField.AppendFormat(filedPart, propName);
                string columnValue = viewModelTableItem.DateValues[propName].ToSqlDate();
                strFieldValues.AppendFormat(filedValuePart, columnValue);
            }
            #endregion

            string sqlInsert = "";
            if (colNameSocieteCode != null)
            {
                strField.AppendFormat(filedPart, colNameSocieteCode);
                strFieldValues.AppendFormat(filedValuePart, SocieteCode);
            }
            
            //la dernière sans virgule !
            strField.AppendFormat(filedPartEnd, colNameUpdateUser);
            strFieldValues.AppendFormat(filedValuePartEnd, viewModelTableItem.UpdateUser);
            string strFieldResultat = strField.ToString();

            string strFieldValuesResult = strFieldValues.ToString();
            strFieldValuesResult = strFieldValuesResult.Replace("'null'", "null");
            //lorsque les numeric values sont vides alors la valeur dans la requete
            //insert est ",," c'est pourquoi on la remplace par ,NULL,
            //
            strFieldValuesResult = strFieldValuesResult.Replace(",,", ",NULL,");
            strFieldValuesResult = strFieldValuesResult.Replace(",,", ",NULL,");

            sqlInsert = $"INSERT INTO {viewModelTableItem.TableName} ({strField}) VALUES ({strFieldValuesResult})";

            return sqlInsert;
        }
        private string getUpdateFieldValues(VMTableDesc tableDesc, VMTableItem viewModelTableItem)
        {

            StringBuilder strFieldValues = new StringBuilder();
            string filedValuePart = " {0} = '{1}', ";
            string filedValuePartEnd = " {0} = '{1}' ";
            string filedValuePartDecimal = " {0} = {1}, ";


            string colNameId = GetTableColumnDesc(tableDesc, EnumColMain.Id).ModelAttri;
            string colNameCodeMain = GetTableColumnDesc(tableDesc, EnumColMain.CodeMain).ModelAttri;
            string colNameLibelleMain = GetTableColumnDesc(tableDesc, EnumColMain.LibelleMain).ModelAttri;

            string colNameCreateDate = GetTableColumnDesc(tableDesc, EnumColMain.CreateDate).ModelAttri;
            string colNameUpdateDate = GetTableColumnDesc(tableDesc, EnumColMain.UpdateDate).ModelAttri;
            string colNameUpdateUser = GetTableColumnDesc(tableDesc, EnumColMain.UpdateUser).ModelAttri;

            // Récupérer les columnDesc de type CodeRef
            List<VMColumnDesc> lstColDescCodeRef = GetColumnDescByType(tableDesc, EnumColDict.CodeRef);
            // Récupérer les columnDesc de type Libelle
            List<VMColumnDesc> lstColDescLibelle = GetColumnDescByType(tableDesc, EnumColDict.Libelle);
            // Récupérer les columnDesc de type int
            List<VMColumnDesc> lstColDescNumeric = GetColumnDescByType(tableDesc, EnumColDict.Numeric);

            // Récupérer les columnDesc de type Bool
            List<VMColumnDesc> lstColDescBool = GetColumnDescByType(tableDesc, EnumColDict.Boolean);
            // Récupérer les columnDesc de type Date
            List<VMColumnDesc> lstColDescDate = GetColumnDescByType(tableDesc, EnumColDict.Date);

            // Récupérer les columnDesc de type Radio
            List<VMColumnDesc> lstColDescRadio = GetColumnDescByType(tableDesc, EnumColDict.RadioBtn);

            strFieldValues.AppendFormat(filedValuePart, colNameCodeMain, StringSqlExtension.FormatSql(viewModelTableItem.CodeMain));
            strFieldValues.AppendFormat(filedValuePart, colNameLibelleMain, StringSqlExtension.FormatSql(viewModelTableItem.LibelleMain));
            string colNameIsDeleted = "";
            string colNameDeleteDate = "";
            if (GetTableColumnDesc(tableDesc, EnumColMain.IsDeleted) != null)
            {
                colNameIsDeleted = GetTableColumnDesc(tableDesc, EnumColMain.IsDeleted).ModelAttri;
                colNameDeleteDate = GetTableColumnDesc(tableDesc, EnumColMain.DeleteDate).ModelAttri;
                strFieldValues.AppendFormat(filedValuePart, colNameIsDeleted, viewModelTableItem.IsDeleted.ToStrBool());
                strFieldValues.AppendFormat(filedValuePart, colNameDeleteDate, viewModelTableItem.DeleteDate.ToSqlDate());

            }
            else
            {
                colNameIsDeleted = null;
                colNameDeleteDate = null;
            }

            //affecter la date du jour de modification !
            DateTime? today = DateTime.Now;
            strFieldValues.AppendFormat(filedValuePart, colNameUpdateDate, today.ToSqlDate());

            strFieldValues.AppendFormat(filedValuePart, colNameCreateDate, viewModelTableItem.CreateDate.ToSqlDate());
            // Remplissage de l'objet - dict combobox
            foreach (VMColumnDesc refDataColDesc in lstColDescCodeRef)
            {

                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.CodeRefValues[propName].GetStringValue(true);
                strFieldValues.AppendFormat(filedValuePart, propName, columnValue);

            }

            // Remplissage de l'objet - dict boolean qui sont des chars dans la base et non pas des bool
            foreach (VMColumnDesc refDataColDesc in lstColDescBool)
            {

                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.BooleanValues[propName]/*.GetBoolValue()*/.ToStrBool();
                //Mise à jour du dictionnaire pour l'affichage dans le grid 'O' 'N'
                viewModelTableItem.BooleanToStringValues[propName] = columnValue;

                strFieldValues.AppendFormat(filedValuePart, propName, columnValue);

            }
            //remplissage de l'objet Radio
            foreach (VMColumnDesc refDataColDesc in lstColDescRadio)
            {

                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.RadioBtnValues[propName]/*.GetBoolValue()*/.ToStrBool();
                //Mise à jour du dictionnaire pour l'affichage dans le grid 
                viewModelTableItem.BooleanRadioToStringValues[propName] = columnValue;
                strFieldValues.AppendFormat(filedValuePart, propName, columnValue);

            }

            // Remplissage de l'objet - dict Libelle
            foreach (VMColumnDesc refDataColDesc in lstColDescLibelle)
            {
                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.LibelleValues[propName].GetStringValue();
                strFieldValues.AppendFormat(filedValuePart, propName, columnValue);
            }
            foreach (VMColumnDesc refDataColDesc in lstColDescNumeric)
            {
                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.NumericValues[propName].GetNullableDecimalValue().ToSqlValue();
                strFieldValues.AppendFormat(filedValuePartDecimal, propName, columnValue);
            }
            // Remplissage de l'objet - dict date
            foreach (VMColumnDesc refDataColDesc in lstColDescDate)
            {
                string propName = refDataColDesc.ModelAttri;
                string columnValue = viewModelTableItem.DateValues[propName].ToSqlDate();
                strFieldValues.AppendFormat(filedValuePart, propName, columnValue);
            }


            //la dernière sans virgule !
            strFieldValues.AppendFormat(filedValuePartEnd, colNameUpdateUser, viewModelTableItem.UpdateUser);

            string strFieldValuesResult = strFieldValues.ToString();


            strFieldValuesResult = strFieldValuesResult.Replace("'null'", "null");
            //lorsque les numeric values sont vides alors la valeur dans la requete
            //update est "=," c'est pourquoi on la remplace par ,NULL,
          
            strFieldValuesResult = strFieldValuesResult.Replace("= ,", "=NULL,");
            // en cas de modification de type numeric 
            //si on vide le champs correspondant il devient < = '',>
            strFieldValuesResult = strFieldValuesResult.Replace("= '',", "=NULL,");
            string sqlUpdate = $"UPDATE {viewModelTableItem.TableName} SET {strFieldValuesResult} WHERE {colNameCodeMain} = '{viewModelTableItem.CodeMain}'";

            return sqlUpdate;
        }

        /// <summary>
        /// récupérer la table VMColumnDesc
        /// </summary>
        /// <param name="tableDesc"></param>
        /// <param name="colMain"></param>
        /// <returns></returns>
        private VMColumnDesc GetTableColumnDesc(VMTableDesc tableDesc, EnumColMain colMain)
        {
            return tableDesc.ColumnDesc.FirstOrDefault(c => c.ViewModelAttri == colMain.ToString());
        }

        private void AppendColDescFromCatalog(VMColumnDesc columnDesc, string propName, DataTable dtItems)
        {
            // Compléter les propriété propCatalog - DataType
            columnDesc.DataType = dtItems.Columns[propName].DataType.Name;

            // Compléter les propriété propCatalog - Required
            columnDesc.Required = !dtItems.Columns[propName].AllowDBNull;

            // Compléter les propriété propCatalog - MaxLength
            columnDesc.MaxLength = dtItems.Columns[propName].MaxLength;
        }

        /// <summary>
        /// récupérer la liste de VMColumnDesc en fonction de tableDesc et viewModelAttri
        /// </summary>
        /// <param name="tableDesc"></param>
        /// <param name="viewModelAttri"></param>
        /// <returns></returns>
        private List<VMColumnDesc> GetColumnDescByType(VMTableDesc tableDesc, EnumColDict viewModelAttri)
        {
            return tableDesc.ColumnDesc.Where(columnDesc => columnDesc.ViewModelAttri == viewModelAttri.ToString()).ToList();
        }
        /// <summary>
        /// récupérer la table du catalog SQl Server
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        private DataTable GetDataTable(string tableName)
        {
            var connection = ConfigurationManager.ConnectionStrings["EFDbContext"].ConnectionString;

            connection = connection.ToSqlConnection();

            using (var dataAdapter = new SqlDataAdapter($"SELECT * from {tableName}", connection))
            {
                var dataTable = new DataTable();

                dataAdapter.Fill(dataTable);
                dataAdapter.FillSchema(dataTable, SchemaType.Mapped);
                //get table data where soci_code == current_soci_code

                switch (tableName)
                {
                    case "Armoire":
                        using (var dataAdapterArmoire = new SqlDataAdapter($"SELECT * from {tableName} inner join Operateur on  Operateur.OPER_CODE =  Armoire.ARMO_OPER_CODE and Operateur.SOCI_CODE ={SocieteCode}", connection))
                        {
                            var dataTableArmoire = new DataTable();

                            dataAdapterArmoire.Fill(dataTableArmoire);
                            dataAdapterArmoire.FillSchema(dataTableArmoire, SchemaType.Mapped);
                            return dataTableArmoire;
                        }
                }
                if (dataTable.Columns.Contains("SOCI_CODE"))
                {
                    using (var dataAdapterSOCI_CODE = new SqlDataAdapter($"SELECT * from {tableName} where SOCI_CODE={SocieteCode}", connection))
                    {
                        var dataTableSOCI_CODE = new DataTable();

                        dataAdapterSOCI_CODE.Fill(dataTableSOCI_CODE);
                        dataAdapterSOCI_CODE.FillSchema(dataTableSOCI_CODE, SchemaType.Mapped);


                        return dataTableSOCI_CODE;
                    }
                }
              
                else return dataTable;
            }

        }

    }
}