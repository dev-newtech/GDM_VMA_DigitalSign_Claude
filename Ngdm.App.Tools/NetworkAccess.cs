using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;

namespace Ngdm.App.Tools
{
    public static  class NetworkAccess
    {


        // Déclaration de la fonction API Windows pour connecter un lecteur réseau
        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(ref NETRESOURCE netResource, string password, string username, int flags);

        // Déclaration de la fonction API Windows pour déconnecter un lecteur réseau
        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string lpName, int dwFlags, bool bForce);

        // Structure utilisée pour décrire la connexion réseau
        [StructLayout(LayoutKind.Sequential)]
        public struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            public string lpLocalName;
            public string lpRemoteName;
            public string lpComment;
            public string lpProvider;
        }



        // Fonction pour copier un fichier local dans un répertoire réseau
        public static bool CopyFileToNetworkFolder(string networkPath, string username, string password, string localFilePath)
        {
            try
            {
                // Mapper le répertoire réseau temporairement
                NETRESOURCE netResource = new NETRESOURCE
                {
                    dwScope = 0,
                    dwType = 1,  // Type de partage de fichiers
                    dwDisplayType = 3,  // Afficher dans l'explorateur de fichiers
                    dwUsage = 1,  // Utilisation de fichiers
                    lpLocalName = null,  // Aucune lettre de lecteur locale
                    lpRemoteName = networkPath,
                    lpComment = null,
                    lpProvider = null
                };

                // Connexion au répertoire réseau
                int result = WNetAddConnection2(ref netResource, password, username, 0);

                if (result != 0)
                {
                    Console.WriteLine($"Erreur lors de la connexion au répertoire réseau : {result}");
                    return false;
                }

                Console.WriteLine("Connexion réussie au répertoire réseau.");

                // Vérification si le fichier local existe
                if (!File.Exists(localFilePath))
                {
                    Console.WriteLine("Le fichier local n'existe pas.");
                    return false;
                }

                // Définir le chemin de destination sur le réseau
                string fileName = Path.GetFileName(localFilePath);
                string destinationPath = Path.Combine(networkPath, fileName);

                // Copier le fichier local vers le répertoire réseau
                File.Copy(localFilePath, destinationPath, true);  // 'true' pour écraser le fichier s'il existe
                Console.WriteLine($"Fichier copié avec succès à : {destinationPath}");

                // Déconnexion du lecteur réseau après l'opération
                WNetCancelConnection2(networkPath, 0, true);
                Console.WriteLine("Déconnexion réussie du répertoire réseau.");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la copie du fichier : {ex.Message}");
                return false;
            }
        }


    }


}

