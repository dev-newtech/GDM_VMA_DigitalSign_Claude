using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Words.NET;

namespace Ngdm.App.Tools
{
    public class DocXTools
    {
        public static void CreateDocument(string filePath)
        {
            using (DocX document = DocX.Create(filePath))
            {
                document.Save();
            }
        }
        public static void FusionDocument(Dictionary<string, string> lstChampsFusion, 
            string modeleFilePath, string destinationFilePath)
        {
            // Copie du modèle dans la destination
            File.Copy(modeleFilePath, destinationFilePath, true);

            // Fusion
            // https://github.com/xceedsoftware/DocX/blob/master/README.md
            using (DocX document = DocX.Load(destinationFilePath))
            {
                foreach(string fieldName in lstChampsFusion.Keys)
                {
                    string fieldValue = lstChampsFusion[fieldName];
                    document.ReplaceText($"«{fieldName}»", fieldValue);
                }
                document.Save();
            }
        }
    }
}
