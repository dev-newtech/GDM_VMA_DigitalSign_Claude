using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Messages
{
    public class NeoMessages
    {
        private static string strKey = "{0}_{1}_{2}";
        private static Dictionary<string, string> _dicMessages = null;

        private static Dictionary<string, string> DicMessages
        {

            get
            {
                if (_dicMessages == null)
                {
                    setAppMessages();
                }
                return _dicMessages;
            }

        }

        /// <summary>
        /// Structure message  : MSG_[AREA]_[CONTROLLER]_[ACTION]
        /// </summary>
        private static void setAppMessages()
        {

            _dicMessages = new Dictionary<string, string>();


            #region messages générales
            SetMessage("General", "App", "USER_ACCESS", "Acces denied");
            SetMessage("General", "App", "INTERNAL_ERROR", "Erreur interne. Contacter l'administrateur");
            SetMessage("General", "App", "UNAUTHORIZED_", "Erreur interne. Contacter l'administrateur");
            SetMessage("General", "App", "ErrorDbWriteException", "Erreur lors de la mise à jour des données.");
            SetMessage("General", "App", "ErrorPrimaryKeyViolation", "Ce code existe déjà.");
            SetMessage("General", "App", "ErrorCheckConstraint", "Valeur de cé étrangère invalide.");
            SetMessage("General", "App", "ErrorDuplicateKey", "Violation de contrainte unique.");
            #endregion

            #region messages Security
            SetMessage("Security", "UserLogin", "MISSING_LOGIN", "Saisir le login de l'utilisateur");
            SetMessage("Security", "UserLogin", "MISSING_PWD", "Saisir le mot de passe de l'utilisateur");
            SetMessage("Security", "UserLogin", "MISSING_SOCIETE", "Sélectionner la société de l'utilisateur");
            SetMessage("Security", "UserLogin", "INVALID_ACCOUNT", "Compte utilisateur invalide");
            SetMessage("Security", "UserLogin", "DROIT_SOCIETE", "Vous n'avez pas le droit d'accès à la société spécifiée");
            SetMessage("Security", "UserLogin", "DROIT_GDA", "Vous n'avez pas l'autorisation d'accéder à la Gestion Des Archives.");
            #endregion


            #region messages Operateur
            SetMessage("Operateur", "ResetPassword", "INVALID_USER", "Utilisateur invalide");
            SetMessage("Operateur", "ResetPassword", "RESET_SUCCESS", "Le mot de passe a été correctement configuré pour l'opérateur \"{0}\"");
            #endregion

            #region messages talent
            SetMessage("Talent", "Talent_Transfert", "CAN_NOT_TRANSFERT", "Vous ne pouvez transférer que {0}des talents partis.");
            SetMessage("Talent", "Talent_Transfert", "SUCCESS_TRANSFERT", "Transfert terminé avec succés.");
            SetMessage("Talent", "Talent_Transfert", "ERROR_TRANSFERT", "Erreur du transfert du {0}.");
            SetMessage("Talent", "Talent_EtatList", "SHOW_FILTER_LIST", "Liste des talents");
            SetMessage("Talent", "Talent_CreateKeyWord", "MOT_CLE_ERROR", "Le mot clé comptable calculé est déjà utilisé, il doit être modifié.");
            SetMessage("Talent", "Talent_Search", "TALENT_NOT_EXIST", "Talent inéxistant.");
            SetMessage("Talent", "Talent_Save", "ADRE_DOUBLONS", "Détection de {0} doublons d'adresse." + Environment.NewLine + "Voulez vous le(s) visualiser?");
            SetMessage("Talent", "Talent_Save", "TALE_DOUBLONS", "Des doublons ont été trouvés, voulez-vous les visualiser ?");
            SetMessage("Talent", "Talent_Save", "SUCCESS_SAVE", "Talent enregistré avec succès.");
            SetMessage("Talent", "Talent_Save", "ERROR_SAVE", "Erreur d'enregistrement du talent.");
            SetMessage("HistoriqueTransfert", "Talent_HTransf_add", "NO_DATA", "Aucune donnée n'est envoyée");
            SetMessage("Talent", "Talent_ExisteDansSte_CV", "TALENT_NOTFOUND", "Le talent doit exister dans la societe réceptrice.");
            SetMessage("Talent", "Talent_ExisteDansSte_CV", "TALENT_NOT_EFFE", "Le talent doit etre à l'effectif dans la société réceptrice.");
            #endregion
            #region messages ayant droit.
            SetMessage("AyantDroit", "AyantDroit_CreateKeyWord", "MOT_CLE_ERROR", "Le mot clé comptable calculé est déjà utilisé, il doit être modifié.");

            #endregion
            #region messages Societe
            SetMessage("Societe", "Societe_Save", "CODE_EXISTS", "Le code de société existe déjà.");

            #endregion



#if DEBUG
            SetMessage("Security", "Authorization", "UNAUTHORIZED_USER_PROFILE_NOT_LOGGED", "Auncun utilisateur non connecté ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_USER_PROFILE_DROIT_MISSING", "Utilisateur courant n'a pas de droits configurés ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_ONLY_FOR_HPR", "Area réservée uniquement à l'hyperviseur, userProfile en cours est non hyperviseur  ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_NO_CONFIGURED_CTRL", "Aucun controller référencé dans NeoMvcApp ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_CTRL_INVALID", "Controller en cours non référencé dans NeoMvcApp ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ONLY_FOR_HPR", "Controller réservé uniquement à l'hyperviseur, userProfile en cours est non hyperviseur ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_NO_CONFIGURED_ACTION", "Aucune action référencée dans NeoMvcApp ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ACTION_INVALID", "Action en cours non référencée dans NeoMvcApp ==> UnAuthorized.\n{0}");
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ACTION_UNAUTHORIZED", "Action en cours : Vérifier les droits ==> UnAuthorized.\n{0}");
#else
            string unauthorizedMessageForEndUsers = "Vous n'avez pas le droit d'accéder à cette fonctionnalité. Contacter l'administrateur.";
            SetMessage("Security", "Authorization", "UNAUTHORIZED_USER_PROFILE_NOT_LOGGED", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_USER_PROFILE_DROIT_MISSING", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_ONLY_FOR_HPR", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_NO_CONFIGURED_CTRL", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_AREA_CTRL_INVALID", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ONLY_FOR_HPR", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_NO_CONFIGURED_ACTION", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ACTION_INVALID", unauthorizedMessageForEndUsers);
            SetMessage("Security", "Authorization", "UNAUTHORIZED_CTRL_ACTION_UNAUTHORIZED", unauthorizedMessageForEndUsers);
#endif
        }

        private static void SetMessage(string service, string method, string messageCode, string message)
        {
            string messageKey = string.Format(strKey, service, method, messageCode);
            if (_dicMessages.ContainsKey(messageKey) == false)
            {
                _dicMessages.Add(messageKey, message);
            }
        }

        public static string GetString(string messageKey, params object[] args)
        {
            if (DicMessages.ContainsKey(messageKey) == false)
            {
                return "";
            }
            else
            {
                if (args != null)
                    return string.Format(DicMessages[messageKey], args);
                else
                    return DicMessages[messageKey];
            }
        }
    }
}
