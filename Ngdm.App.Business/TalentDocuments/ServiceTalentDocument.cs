using Ngdm.App.Business.Adresses;
using Ngdm.App.Business.Agents;
using Ngdm.App.Business.Base;
using Ngdm.App.Business.Compteurs;
using Ngdm.App.Business.Cv;
using Ngdm.App.Business.Distinctions;
using Ngdm.App.Business.GDA;
using Ngdm.App.Business.Identifications;
using Ngdm.App.Business.Mandats;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Oeuvres;
using Ngdm.App.Business.RefEntities;
using Ngdm.App.Business.Services;
using Ngdm.App.Business.TabRef;
using Ngdm.App.ConvertHtmlToPDF;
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
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using Ngdm.App.ViewModels.Search;

namespace Ngdm.App.Business.TalentDocuments
{
    public class ServiceTalentDocument : ServiceBase
    {
        MappingContext<AutoMapperTalentConfig> _mappingContext = null;


        public ServiceTalentDocument(VMUserProfile currentUser) : base(currentUser)
        {
            _mappingContext = new MappingContext<AutoMapperTalentConfig>(SocieteCode);

        }

        public List<VMTalentDocument> Liste(VMSearchCritere critere)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                StringBuilder strSQLSelect = new StringBuilder();
                StringBuilder strSQLFrom = new StringBuilder();
                StringBuilder strSQLWhere = new StringBuilder(" WHERE 1=1 ");
                List<VMTalentDocument> lstViewModel = new List<VMTalentDocument>();

                strSQLSelect.AppendLine(" SELECT TaleDoc_ID, TaleDoc_Nom, TalentDocument.TDTY_CODE, Type_Talent_Document.TDTY_LIBE,  TaleDoc_Type, TaleDoc_ContentType, ");
                strSQLSelect.AppendLine(" TaleDoc_ContentLength, TaleDoc_OPER_CODE, TaleDoc_DATE_CREA, ");
                strSQLSelect.AppendLine(" TaleDoc_DATE_MODI, TaleDoc_DATE_SUPP, TalentDocument.AFFA_ID, Affaire.AFFA_Libe, TalentDocument.SOCI_CODE, ");
                strSQLSelect.AppendLine(" TalentDocument.TALE_ID, TalentDocument.SOCI_CODE ");
                strSQLFrom.AppendLine(" FROM TalentDocument ");
                strSQLFrom.AppendLine(" LEFT JOIN Type_Talent_Document ON TalentDocument.TDTY_CODE = Type_Talent_Document.TDTY_CODE ");
                strSQLFrom.AppendLine(" LEFT JOIN Affaire ON TalentDocument.AFFA_ID = Affaire.AFFA_ID AND  TalentDocument.SOCI_CODE = Affaire.SOCI_CODE ");


                strSQLWhere.AppendLine($" and TalentDocument.SOCI_CODE ='{SocieteCode}'");

                if (critere.CritereItemId != null)
                {
                    switch (critere.ListMode)
                    {
                        case EnumListMode.ListTalentDocument:
                            strSQLWhere.AppendLine($" and TalentDocument.TALE_ID ={critere.CritereItemId.ToSqlValue()}");
                            break;
                    }
                }
                string sqlDb = $"{strSQLSelect.ToString()} {strSQLFrom.ToString()} {strSQLWhere.ToString()}";
                lstViewModel = _context.Database.SqlQuery<VMTalentDocument>(sqlDb).ToList();
                foreach (VMTalentDocument tdoc in lstViewModel)
                { tdoc.TailleUnite = SetTailleUnite(tdoc.TaleDoc_ContentLength); }
                return lstViewModel;
            }
        }

        public VMTalentDocument SaveTalentDocument(VMTalentDocument item)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                item.TailleUnite = SetTailleUnite(item.TaleDoc_ContentLength);
                TalentDocument model = null;
                if (item.TaleDoc_ID == 0)
                {
                    model = GetModelForInsert<VMTalentDocument, TalentDocument>(_context, item);
                    model.TaleDoc_DATE_CREA = DateTime.Now;
                }
                else
                {
                    model = GetModelForUpdate<VMTalentDocument, TalentDocument>(_context, item, tdoc => tdoc.TaleDoc_ID == item.TaleDoc_ID);
                }

                model.TaleDoc_DATE_MODI = DateTime.Now;
                model.TaleDoc_OPER_CODE = CurrentUser.UserLogin;

                // Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();
                _mappingContext.SetViewModel<TalentDocument, VMTalentDocument>(model, item);

                return item;

            }
        }

        public TalentDocument GetTalentDocument(decimal idTalentDocs)
        {
            using (EFDbContext _context = new EFDbContext())
            {
                TalentDocument vmTaleDoc = _context.TalentDocuments.FirstOrDefault(id => id.TaleDoc_ID == idTalentDocs);
                return vmTaleDoc;
            }
        }

        public VMTalentDocument Delete(VMTalentDocument item)
        {

            using (EFDbContext _context = new EFDbContext())
            {
                string ChaineSQL = "DELETE FROM TalentDocument  ";
                ChaineSQL += $"WHERE TaleDoc_ID   = {item.TaleDoc_ID.ToSqlValue()}";
                _context.Database.ExecuteSqlCommand(ChaineSQL);
            }
            return item;
        }

        public VMTalentDocument SendMailTalentDocument(VMTalentDocument item)
        {
            throw new NotImplementedException();
        }

        public String SetTailleUnite(decimal? contentLength)
        {
            string final_size = String.Empty;
            if (contentLength == null)
                return "0 Octets (O)";

            if (contentLength < 1024)
            {
                return final_size = Convert.ToString(contentLength) + " O";
            }
            if ((contentLength / 1024) > 1)
            {
                // 1024 octets = 1 Ko
                return final_size = Convert.ToString(Math.Round((contentLength.GetDecimalValue() / 1024), 2)) + " Ko";
            }
            if ((contentLength / 1024) >= 1024)
            {
                // 1048576 octets = 1 Mo
                return final_size = Convert.ToString(Math.Round((contentLength.GetDecimalValue() / 1048576), 2)) + " Mo";
            }
            if ((contentLength / 1024) >= 1048576)
            {
                // 1073741824 octets = 1 Go
                return final_size = Convert.ToString(Math.Round((contentLength.GetDecimalValue() / 1073741824), 2)) + " Go";
            }

            return final_size = "0 Octets (O)";

        }
        /// <summary>
        /// Ajout de type document talent depuis la combo type document
        /// </summary>
        /// <param name="typeDocLibe"></param>
        /// <returns></returns>
        public VMType_Talent_Document AjoutTypeDocument(string typeDocLibe)
        {
            // SST : 13/01/2020
            // Ils veulent que ça soit une liste déroulante contenant
            // les types des documents talent
            using (EFDbContext _context = new EFDbContext())
            {
                VMType_Talent_Document viewModel = new VMType_Talent_Document();
                decimal maxCodeSaisieManual = 0;
                List<Type_Talent_Document> lstModel = _context.Type_Talent_Document.Where(a => a.TDTY_OPER_CODE == "SYS").ToList();
                if (lstModel != null)
                {
                    // find max des coty_code pour l'incrémnter
                    string cotyMAx = lstModel.Max(a => a.TDTY_CODE);
                    maxCodeSaisieManual = cotyMAx.GetDecimalValue();
                    maxCodeSaisieManual++;
                }
                //COTY_CODE sous FOrme "###"
                viewModel.TDTY_CODE = maxCodeSaisieManual.ToString().CompleteSaisie(3);
                viewModel.TDTY_LIBE = typeDocLibe;
                Type_Talent_Document model = null;

                model = GetModelForInsert<VMType_Talent_Document, Type_Talent_Document>(_context, viewModel);
                //SYS ==> ajout des contrat à partir du combo (pour différentier les ajout manuelle)
                model.TDTY_OPER_CODE = "SYS";
                model.TDTY_DATE_CREA = DateTime.Now;
                model.TDTY_DATE_MODI = DateTime.Now;
                // Sauvegarde finale dans la base de donnéers
                _context.SaveChanges();
                _mappingContext.SetViewModel<Type_Talent_Document, VMType_Talent_Document>(model, viewModel);
                return viewModel;
            }
        }
    }
}
