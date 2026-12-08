using Spire.Pdf;
using Spire.Pdf.HtmlConverter;
using System;
using System.Drawing;
using System.IO;
using System.Threading;


namespace Ngdm.App.ConvertHtmlToPDF
{
    public class ConvertHtmlToPdf
    {
        public static void SpirePDFConvertHtml(string htmlContent, string filePath, string cssFilePath, string spireConfigFolder)
        {

            string spireLicenseFile = Path.Combine(spireConfigFolder, "License", "license.elic.xml");

            if (System.IO.File.Exists(spireLicenseFile) == false)
            {
                throw new Exception($"Spire.PDF License file missing : \"{spireLicenseFile}\"");
            }

            //Specify the license file by a full file name.
            Spire.License.LicenseProvider.SetLicenseFileFullPath(spireLicenseFile);

            PdfDocument pdf = new PdfDocument();
            PdfHtmlLayoutFormat htmlLayoutFormat = new PdfHtmlLayoutFormat();
            htmlLayoutFormat.IsWaiting = false;
            PdfPageSettings setting = new PdfPageSettings();
            setting.Size = PdfPageSize.A4;
            setting.Margins.Top = 20;
            setting.Margins.Bottom = 20;
            string inputHtml = File.ReadAllText(htmlContent);

            Thread thread = new Thread(() =>
            {
                pdf.LoadFromHTML(inputHtml, true, setting, htmlLayoutFormat);
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            pdf.SaveToFile(filePath);
        }
    }
}
