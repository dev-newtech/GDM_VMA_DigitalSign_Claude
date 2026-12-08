using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Messages
{
    public class NeoEmailText
    {
        private static string strKey = "{0}_{1}";
        private static Dictionary<string, string> _dicEmailText = null;

        private static Dictionary<string, string> DicEmailText
        {

            get
            {
                if (_dicEmailText == null)
                {
                    setAppEmailText();
                }
                return _dicEmailText;
            }

        }
      
        /// <summary>
        /// Structure message  : MSG_[AREA]_[CONTROLLER]_[ACTION]
        /// </summary>
        private static void setAppEmailText()
        {

            _dicEmailText = new Dictionary<string, string>();

      
            SetEmailText("ResetPassword", "MailSubject", "NGDM Web - Votre mot de passe");
            SetEmailText("ResetPassword", "MailBody", "Bonjour <b>{0}</b>,<br><br>Nous avons le plaisir de communiquer votre nouveau mot de passe pour l'accès NGDM Web : <br><br>{1} <br><br>Cordialement<br>L'équipe Webmaster NGDM.");

        }

        private static void SetEmailText(string service, string emailType, string message)
        {
            string messageKey = string.Format(strKey, service, emailType);
            if (_dicEmailText.ContainsKey(messageKey) == false)
            {
                _dicEmailText.Add(messageKey, message);
            }
        }

        public static string GetString(string messageKey, params object[] args)
        {
            if (DicEmailText.ContainsKey(messageKey) == false)
            {
                return "";
            }
            else
            {
                if (args != null)
                    return string.Format(DicEmailText[messageKey], args);
                else
                    return DicEmailText[messageKey];
            }
        }
    }
}
