using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Ngdm.App.Tools
{
    public class FtpTools
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ftpServer"></param>
        /// <param name="ftpUserName"></param>
        /// <param name="ftpPassword"></param>
        /// <param name="ftpDirectory"></param>
        /// <param name="ftpFileName"></param>
        /// <param name="localDirectory"></param>
        /// <returns></returns>
        public static string DownloadFileFromFtp(string ftpServer, string ftpUserName, string ftpPassword,
             string ftpDirectory, string ftpFileName, string localDirectory)
        {
            string remoteFilePath = $"ftp://{ftpServer}/{ftpDirectory}/{ftpFileName}";
            string localFilePath = Path.Combine(localDirectory, ftpFileName);
            using (WebClient client = new WebClient())
            {

                client.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
                client.DownloadFile(remoteFilePath, localFilePath);

            }
            return localFilePath;
        }
        public static bool UploadFileToFtp(string ftpServer, string ftpUserName, string ftpPassword,
             string ftpDirectory, string ftpFileName, string localDirectory)
        {
            try
            {
                string remoteFilePath = $"ftp://{ftpServer}/{ftpDirectory}/{ftpFileName}";
                if (string.IsNullOrEmpty(ftpDirectory))
                {
                    remoteFilePath = $"ftp://{ftpServer}/{ftpFileName}";
                }

                string localFilePath = Path.Combine(localDirectory, ftpFileName);
                using (WebClient client = new WebClient())
                {
                    client.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
                    client.UploadFile(remoteFilePath, Ftp.UploadFile, localFilePath);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
