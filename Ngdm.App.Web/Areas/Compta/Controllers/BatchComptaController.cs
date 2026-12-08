using Ngdm.App.Business.Comptabilite;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Compta.Controllers
{
    public class BatchComptaController : NeoController
    {
        private ServiceBatchCompta _serviceBatchCompta = null;

        public BatchComptaController()
        {
            _serviceBatchCompta = new ServiceBatchCompta(CurrentUser);
        }

        public ActionResult EcrituresComptables()
        {
            VMBatchEcritureCompta viewModel = new VMBatchEcritureCompta()
            {
                sociCode = CurrentUser.UserSocieteLoginCode,
                COMPTA_U2000_ACTIF = ConfigurationManager.AppSettings["COMPTA_U2000_ACTIF"].IsTrue(),
                COMPTA_LOUMA_ACTIF = ConfigurationManager.AppSettings["COMPTA_LOUMA_ACTIF"].IsTrue(),
                COMPTA_CSV_ACTIF = ConfigurationManager.AppSettings["COMPTA_CSV_ACTIF"].IsTrue()
            };
            return PartialView("EcrituresComptables", viewModel);
        }

        [HttpPost]
        public JsonResult PreparationDesEcritures(VMBatchEcritureCompta viewModel)
        {
            viewModel = _serviceBatchCompta.PreparationDesEcritures(viewModel);
            return Json(viewModel);
        }

        [HttpGet]
        public FileContentResult DownloadCsvFile(string csvFileName)
        {
            // dnnées csv à envoyer au browser
            string csvData = "";
            // Dossier des import csv sur le serveur
            string comptaCsvFolder = @ConfigurationManager.AppSettings["ComptaCsvFolder"];
            // Chemin complet du fichier à télécharger
            string fullCsvFilePath = Path.Combine(comptaCsvFolder, csvFileName);
            
                    using (TextReader csvReader = System.IO.File.OpenText(fullCsvFilePath))
                    {
                        csvData = csvReader.ReadToEnd();
                        Encoding utf8WithoutBom = new UTF8Encoding(false);
                        var data = utf8WithoutBom.GetBytes(csvData);
                        var result = utf8WithoutBom.GetPreamble().ToList().Concat(data).ToArray();
                        return File(result, "application/csv", csvFileName);
                    }
           
        }

        [HttpGet]
        public FileContentResult DownloadExcelFile(string excelFileName)
        {
            // Dossier des import csv sur le serveur
            string comptaCsvFolder = ConfigurationManager.AppSettings["ComptaCsvFolder"];
            // Chemin complet du fichier à télécharger
            string fullExcelFilePath = Path.Combine(comptaCsvFolder, excelFileName);
            //Write it back to the client
            byte[] result = ExcelTools.GetExcelFileBytes(fullExcelFilePath);
            return File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelFileName);
        }


        [HttpGet]
        public FileContentResult DownloadRotFile()
        {
            string RepertoireDeTravail = ConfigurationManager.AppSettings["Univers2000Folder"];
            string fileNameRotWeb = ConfigurationManager.AppSettings["Univers2000FileWeb"];
            string fileImportPath = Path.Combine(RepertoireDeTravail, fileNameRotWeb);

            // dnnées csv à envoyer au browser
            string u2000Data = "";
            using (TextReader csvReader = System.IO.File.OpenText(fileImportPath))
            {
                u2000Data = csvReader.ReadToEnd();
            }
            return File(new System.Text.UTF8Encoding().GetBytes(u2000Data), "text/plain", fileNameRotWeb);
        }

        [HttpPost]
        public JsonResult AnnulationLot(decimal numeroLot)
        {
            int numLignes = _serviceBatchCompta.AnnulationLot(numeroLot);
            return Json(new { nbLignes = numLignes });
        }

        //[HttpPost]
        //public JsonResult ComptabilisationU2000(VMBatchEcritureCompta viewModel)
        //{
        //    viewModel = _serviceBatchCompta.ComptabilisationU2000(viewModel);
        //    return Json(viewModel);
        //}
        [HttpPost]
        public JsonResult ComptabilisationCSV(VMBatchEcritureCompta viewModel)
        {
            viewModel = _serviceBatchCompta.ComptabilisationCSV(viewModel);
            return Json(viewModel);
        }
        //[HttpPost]
        //public JsonResult Comptabilisation_LOUMA(VMBatchEcritureCompta viewModel)
        //{
        //    viewModel = _serviceBatchCompta.Comptabilisation_LOUMA(viewModel);
        //    return Json(viewModel);
        //}
        [HttpPost]
        public JsonResult ValidationDesEcritures(VMBatchEcritureCompta viewModel)
        {
            viewModel = _serviceBatchCompta.ValidationDesEcritures(CurrentSociete, viewModel);
            return Json(viewModel);
        }

    }
}