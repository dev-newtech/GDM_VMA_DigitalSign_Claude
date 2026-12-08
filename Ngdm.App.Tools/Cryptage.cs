using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ngdm.App.Extensions;
using System.Security.Cryptography;

namespace Ngdm.App.Tools
{
    public class Cryptage
    {
        public static string CrypteMDPOldUser(string MDP)
        {
            string functionReturnValue = null;
            const string C_CLE = "LINUXRULEZ";
            int lBalaye = 0;
            int lCle = 0;
            int lDecalage = 0;
            int lInterm = 0;
            string szBase = null;
            string szChar = null;
            string szConstruction = null;

            //inversion de la chaine
            szBase = MDP.Reverse().ToUpper();

            //initialisations diverses
            szConstruction = "";
            lCle = 0;
            lDecalage = 0;

            //boucle de contruction
            for (lBalaye = 0; lBalaye < szBase.Length; lBalaye++)
            {
                lInterm = szBase.Substring(lBalaye, 1).ToAsciiCode() + (C_CLE.Substring(lCle, 1).ToAsciiCode() + lDecalage * 15);
                while (lInterm > 126)
                {
                    lInterm = lInterm - 80;
                }
                szChar = lInterm.ToAsciiChar();
                lCle = lCle + 1;
                if (lCle > C_CLE.Length)
                {
                    lCle = 1;
                    lDecalage = lDecalage + 1;
                }
                szConstruction = szConstruction + szChar;
            }
            functionReturnValue = szConstruction;
            return functionReturnValue;
        }

        public static string EncryptWebPwd(string p_chaine, string p_cle)
        {
            try
            {
                byte[] v_secretKey;
                byte[] v_secretIV;// = new byte[15]; 
                // Objets AES
                AesCryptoServiceProvider v_aes = new AesCryptoServiceProvider();
                //création de la clé symétrique de cryptage à partir du password
                PasswordDeriveBytes v_password = new PasswordDeriveBytes(Encoding.ASCII.GetBytes(p_cle), Encoding.ASCII.GetBytes("s@1tValue"), "MD5", 128);
                //spécifier la taille de la clé de cryptage
                v_secretKey = v_password.GetBytes(128 / 8);
                //création de la clé symétrique de cryptage à partir du password
                v_password = new PasswordDeriveBytes(Encoding.ASCII.GetBytes("init vec is big."), Encoding.ASCII.GetBytes("s@1tValue"), "MD5", 128);
                //spécifier la taille de la clé de cryptage
                v_secretIV = v_password.GetBytes(128 / 8);
                ICryptoTransform v_aesEncrypt = v_aes.CreateEncryptor(v_secretKey, v_secretIV);

                // Buffer de stockages
                byte[] v_bufferEntree;

                // Chaine tampon pour stocker resultat final
                string v_chaineSortie = string.Empty;

                // On place la chaine en claire dans le buffer d'entrée
                v_bufferEntree = UTF8Encoding.UTF8.GetBytes(p_chaine);
                byte[] v_result = v_aesEncrypt.TransformFinalBlock(v_bufferEntree, 0, v_bufferEntree.Length);

                v_chaineSortie = Convert.ToBase64String(v_result);



                return v_chaineSortie;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Decrypte une chaine de texte
        /// </summary>
        /// <param name="ChaineCrypte">Chaine cryptée</param>
        /// <returns>Chaine décryptée</returns>
        /// <remarks></remarks>
        public static string DecryptWebPwd(string p_chaineCrypte, string p_cle)
        {
            try
            {
                byte[] v_secretKey;
                byte[] v_secretIV = new byte[15];
                // v_secretKey = GenererCle(p_cle);
                //création de la clé symétrique de cryptage à partir du password
                PasswordDeriveBytes v_password = new PasswordDeriveBytes(Encoding.ASCII.GetBytes(p_cle), Encoding.ASCII.GetBytes("s@1tValue"), "MD5", 128);
                //spécifier la taille de la clé de cryptage
                v_secretKey = v_password.GetBytes(128 / 8);
                //création de la clé symétrique de cryptage à partir du password
                v_password = new PasswordDeriveBytes(Encoding.ASCII.GetBytes("init vec is big."), Encoding.ASCII.GetBytes("s@1tValue"), "MD5", 128);
                //spécifier la taille de la clé de cryptage
                v_secretIV = v_password.GetBytes(128 / 8);
                // Buffers de stockage
                byte[] v_bufferEntree;
                // On convertie la chaine crypter pour la placer dans le buffer
                v_bufferEntree = Convert.FromBase64String(p_chaineCrypte);

                // Objets AES
                AesCryptoServiceProvider v_aes = new AesCryptoServiceProvider();
                ICryptoTransform v_aesDecrypt = v_aes.CreateDecryptor(v_secretKey, v_secretIV);
                byte[] v_resultArray = v_aesDecrypt.TransformFinalBlock(v_bufferEntree, 0, v_bufferEntree.Length);

                string v_chaine = UTF8Encoding.UTF8.GetString(v_resultArray);

                return v_chaine;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
