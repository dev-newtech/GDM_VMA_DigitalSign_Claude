using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class FileSytemTools
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="folderPath">Chemin</param>
        /// <param name="fileType">exemple : fileType</param>
        /// <returns></returns>
        public static List<string> GetDirectoryFiles(string folderPath, string fileType)
        {
            List<string> listFile = null;
            // Test existence dossier
            if (!Directory.Exists(folderPath))
            {
                return null;
            };
            string[] arrayFiles = Directory.GetFiles(folderPath, fileType,SearchOption.AllDirectories);
            listFile = new List<string>(arrayFiles);
            return listFile;
        }

        public static string DecompressFolder(string zipFilePath, string extractPath)
        {
            // Test existence FIChier ZIP
            if (!File.Exists(zipFilePath))
            {
                return null;
            };
            // Test existence dossier cible
            if (!Directory.Exists(extractPath))
            {
                return null;
            };

            string folderName = Path.GetFileNameWithoutExtension(zipFilePath);
            string folderPath = Path.Combine(extractPath, folderName);

            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            };
            //MCA 20/07/2018
            // encoding file with french 
            //https://msdn.microsoft.com/fr-fr/library/system.text.encodinginfo.getencoding(v=vs.110).aspx
            // mail de noureddine : objet de mail : Plurimédia.
            // ZipFile.ExtractToDirectory(zipFilePath, folderPath,Encoding.GetEncoding(863));
            //https://www.developpez.net/forums/d1876164/dotnet/langages/csharp/unzip-accent-fichiers/
            //L'encodage zip par défaut est ibm850 
            //MCA : 13/09/2018
            // S:\Ngdm\Recette\Bugs --> Find ID Plurimédia : France ô
            ZipFile.ExtractToDirectory(zipFilePath, folderPath, Encoding.GetEncoding(850));
            //string decompressedFolderPath = Path.Combine(extractPath, folderName);
            //return decompressedFolderPath;
            return folderPath;
        }

        public static string CompressFolder(string folderSource, string zipFolderPath)
        {
            // Test existence dossier source
            if (!Directory.Exists(folderSource))
            {
                return null;
            };
            // Test existence dossier cible
            if (File.Exists(zipFolderPath))
            {
                File.Delete(zipFolderPath);
            };
            ZipFile.CreateFromDirectory(folderSource, zipFolderPath, CompressionLevel.Optimal, true);
            return zipFolderPath;
        }
        public static List<string> GetDirectoryFolder(string folderPath)
        {
            List<string> listFolder = null;
            // Test existence dossier
            if (!Directory.Exists(folderPath))
            {
                return null;
            };
            string[] arrayFolder = Directory.GetDirectories(folderPath);
            listFolder = new List<string>(arrayFolder);
            return listFolder;
        }


    }
}
