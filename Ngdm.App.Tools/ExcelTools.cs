using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class ExcelTools
    {
        public static void CreateExcelFileFromCsv(string wsName, int nbRows, int nbCols, string csvContent, char separator, string filePath, bool firstRowIsHeader)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add(wsName);

                ExcelTextFormat eF = new ExcelTextFormat();
                eF.Culture = System.Globalization.CultureInfo.GetCultureInfo("fr-FR");
                eF.Delimiter = separator;
                eF.Encoding = System.Text.Encoding.GetEncoding("utf-8");

                //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                ws.Cells["A1"].LoadFromText(csvContent, eF, OfficeOpenXml.Table.TableStyles.Custom, firstRowIsHeader);

                #region epplus-number-format
                // https://stackoverflow.com/questions/40209636/epplus-number-format/40214134
                //integer (not really needed unless you need to round numbers, Excel with use default cell properties)
                /*
                ws.Cells["A1:A25"].Style.Numberformat.Format = "0";

                //integer without displaying the number 0 in the cell
                ws.Cells["A1:A25"].Style.Numberformat.Format = "#";

                //number with 1 decimal place
                ws.Cells["A1:A25"].Style.Numberformat.Format = "0.0";

                //number with 2 decimal places
                ws.Cells["A1:A25"].Style.Numberformat.Format = "0.00";

                //number with 2 decimal places and thousand separator
                ws.Cells["A1:A25"].Style.Numberformat.Format = "#,##0.00";

                //number with 2 decimal places and thousand separator and money symbol
                ws.Cells["A1:A25"].Style.Numberformat.Format = "€#,##0.00";

                //percentage (1 = 100%, 0.01 = 1%)
                ws.Cells["A1:A25"].Style.Numberformat.Format = "0%";

                //default DateTime pattern
                worksheet.Cells["A1:A25"].Style.Numberformat.Format = DateTimeFormatInfo.CurrentInfo.ShortDatePattern;

                //custom DateTime pattern
                worksheet.Cells["A1:A25"].Style.Numberformat.Format = "dd-MM-yyyy HH:mm";
                */
                #endregion

                //// Largeuir auto des columns pour s'adapter au contenu
                //ws.Cells[1, 1, nbRows + 2, nbCols].AutoFitColumns();

                ws.Column(1).Width = 20;
                ws.Column(2).Width = 20;
                ws.Column(3).Width = 40;
                ws.Column(4).Width = 20;
                ws.Column(7).Width = 20;
                ws.Column(8).Width = 30;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 25;
                ws.Column(11).Width = 25;


                //Format Column 1 (WsDat) as Date
                using (ExcelRange col = ws.Cells[2, 1, nbRows, 1])
                {
                    col.Style.Numberformat.Format = "dd/MM/yyyy";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                using (ExcelRange col = ws.Cells[2, 4, nbRows, 4])
                {
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }

                //Format Column 10 (WsMont DEBIT) as Currency
                using (ExcelRange col = ws.Cells[2, 10, nbRows, 10])
                {
                    col.Style.Numberformat.Format = "# ##0.00 €";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }

                //Format Column 11 (WsMont DEBIT) as Currency
                using (ExcelRange col = ws.Cells[2, 11, nbRows, 11])
                {
                    col.Style.Numberformat.Format = "# ##0.00 €";
                    col.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }

                // Sauvegharder le fichier sur le disque
                FileInfo fi = new FileInfo(filePath);

                pck.SaveAs(fi);

            }
        }

        /// <summary>
        /// Elle permet la création d'un fichier excel depuis une simple dataTable (sans groupement),
        /// et avec des mises en forme simples
        /// </summary>
        /// <param name="reportTitle">le titre de l'édition</param>
        /// <param name="filePath">le chemin du fichier a créer</param>
        /// <param name="dtSource">la table tampon en memoire</param>
        /// <param name="columns">liste contenant une paire (Clé,Valeur)
        /// (Clé : le nom de la colone dans la table tampon,Valeur: le titre de la colone a afficher)
        /// </param>
        public static void CreateExcelFileFromDataTable(string reportTitle, string filePath, DataTable dtSource, List<KeyValuePair<string, string>> columns)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Feuil 1");
                ExcelTextFormat eF = new ExcelTextFormat();
                eF.Culture = CultureInfo.GetCultureInfo("fr-FR");
                eF.Encoding = Encoding.GetEncoding("utf-8");

                int currentRowNumber = 2;
                int currentColumnNumber = 1;

                //Creation de titre de la feuille et son mise en forme
                ws.Cells[1, 1, 1, columns.Count].Merge = true;
                ws.Cells[1, 1].Value = reportTitle;
                //le texte des entetes sont centrés
                ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                //le texte des entetes sont en Gras
                ws.Cells[1, 1].Style.Font.Bold = true;
                ws.Cells[1, 1].Style.Font.Size = ws.Cells[1, 1].Style.Font.Size + 5;
                //Ajout des bordures 
                addCellBorders(ws.Cells[1, 1]);

                //Creation de l'entete de la feuille
                foreach (KeyValuePair<string, string> columnItem in columns)
                {
                    //Les lignes et les colones de la feuille de style
                    //commencement par 1 et non pas par 0 
                    //c'est pour cela qu'on ajoute 1
                    ws.Cells[currentRowNumber, columns.IndexOf(columnItem) + 1].Value = columnItem.Value;
                    //le texte des entetes sont centrés
                    ws.Cells[currentRowNumber, columns.IndexOf(columnItem) + 1].Style
                        .HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    //le texte des entetes sont en Gras
                    ws.Cells[currentRowNumber, columns.IndexOf(columnItem) + 1].Style.Font.Bold = true;
                    //Ajout des bordures 
                    addCellBorders(ws.Cells[currentRowNumber, columns.IndexOf(columnItem) + 1]);
                }

                //Remplissage du corps de la feuille
                foreach (DataRow row in dtSource.Rows)
                {
                    currentRowNumber++;
                    foreach (KeyValuePair<string, string> columnItem in columns)
                    {
                        //Recalcule de l'indice de la coulone
                        currentColumnNumber = columns.IndexOf(columnItem) + 1;
                        //insertion de la valeur dans la cellule
                        ws.Cells[currentRowNumber, currentColumnNumber].Value = row[columnItem.Key];

                        //mise en forme de la cellule selon le type de la colone
                        //Alignement,...
                        setCellStyleByColumnName(ws.Cells[currentRowNumber, currentColumnNumber], columnItem.Key, true);
                        // Largeuir auto des columns pour s'adapter au contenu
                        ws.Cells[currentRowNumber, currentColumnNumber].AutoFitColumns();
                    }
                }

                // Sauvegharder le fichier sur le disque
                FileInfo fi = new FileInfo(filePath);

                pck.SaveAs(fi);

            }
        }

        private static void setCellStyleByColumnName(ExcelRange excelCellRange, string excelCellKey, bool withBorders = true)
        {
            #region epplus-number-format
            // https://stackoverflow.com/questions/40209636/epplus-number-format/40214134
            //integer (not really needed unless you need to round numbers, Excel with use default cell properties)
            /*
            ws.Cells["A1:A25"].Style.Numberformat.Format = "0";

            //integer without displaying the number 0 in the cell
            ws.Cells["A1:A25"].Style.Numberformat.Format = "#";

            //number with 1 decimal place
            ws.Cells["A1:A25"].Style.Numberformat.Format = "0.0";

            //number with 2 decimal places
            ws.Cells["A1:A25"].Style.Numberformat.Format = "0.00";

            //number with 2 decimal places and thousand separator
            ws.Cells["A1:A25"].Style.Numberformat.Format = "#,##0.00";

            //number with 2 decimal places and thousand separator and money symbol
            ws.Cells["A1:A25"].Style.Numberformat.Format = "€#,##0.00";

            //percentage (1 = 100%, 0.01 = 1%)
            ws.Cells["A1:A25"].Style.Numberformat.Format = "0%";

            //default DateTime pattern
            worksheet.Cells["A1:A25"].Style.Numberformat.Format = DateTimeFormatInfo.CurrentInfo.ShortDatePattern;

            //custom DateTime pattern
            worksheet.Cells["A1:A25"].Style.Numberformat.Format = "dd-MM-yyyy HH:mm";
            */
            #endregion
            if (excelCellKey.ToUpper().StartsWith("TAMP_DATE"))
            {
                //cellFormat.Format = DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
                excelCellRange.Style.Numberformat.Format = CST_Core.NEO_SHORT_DATE_FORMAT;
            }
            else if (excelCellKey.ToUpper().StartsWith("TAMP_NUM"))
            {

                excelCellRange.Style.Numberformat.Format = "0.00";
                excelCellRange.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                //Le texte devient rouge si la valeur est négative
                if (excelCellRange.Text?.GetDecimalValue() < 0)
                {
                    excelCellRange.Style.Numberformat.Format = "[Red]";
                }
            }
            //Ajout des bordures 
            if (withBorders)
            {
                addCellBorders(excelCellRange);
            }
        }
        private static void addCellBorders(ExcelRange excelCellRange)
        {
            excelCellRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            excelCellRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            excelCellRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            excelCellRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
        }
        public static byte[] GetExcelFileBytes(string filePath)
        {
            FileInfo fi = new FileInfo(filePath);
            using (ExcelPackage pck = new ExcelPackage(fi))
            {
                return pck.GetAsByteArray();
            }
        }
        public static byte[] GetFileBytes(string filePath)
        {
            byte[] data = File.ReadAllBytes(filePath);
            return data;

        }
    }
}


