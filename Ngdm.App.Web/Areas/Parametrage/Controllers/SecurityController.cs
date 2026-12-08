using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Parametrage;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Parametrage.Controllers
{
    public class SecurityController : NeoController
    {
        // GET: Parametrage/Security
        private ServiceOperateur _serviceOperateur = null;

        public SecurityController()
        {
            _serviceOperateur = new ServiceOperateur(CurrentUser);
        }

        public ActionResult ResetPassword(decimal operateurId)
        {
            string errorMessage = "";
            VMOperateur operateur = null;
            // Si l'utilisateur actuel n'est pas HPR, alors forbidden
            if (CurrentUser.OperateurType != CST_Operateurs.STI_HYPERVISEUR)
            {
                errorMessage = "Error : " + NeoMessages.GetString("General_App_USER_ACCESS");
            }
            else
            {
                operateur = _serviceOperateur.GetOperateurById(operateurId);
                if (operateur == null)
                {
                    errorMessage = "Error : " + NeoMessages.GetString("Operateur_ResetPassword_INVALID_USER");
                }
            }

            if (string.IsNullOrEmpty(errorMessage))
            {
                VMPwdReset vmPwdReset = new VMPwdReset();
                vmPwdReset.OPER_ID = operateurId;
                //vmPwdReset.SOCI_CODE = operateur.SOCI_CODE;
                // A l'initialisation générer une chaîne aléatoire
                vmPwdReset.UserPassword = string.Empty;
                vmPwdReset.UserPasswordConfirm = string.Empty;
                return View("ResetPassword", vmPwdReset);
            }
            else
            {
                return Content(errorMessage);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(VMPwdReset vmPwdReset)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    VMOperateur operateur = _serviceOperateur.GetOperateurById(vmPwdReset.OPER_ID);
                    // On renseigne le  mot de passe crypté avec le nouvel algorithme
                    operateur.OPER_MDP_WEB = Cryptage.EncryptWebPwd(vmPwdReset.UserPassword, CST_Core.NEO_PWD_PHRASE);
                    operateur.IsUserWeb = true;
                    // On sauvegarde l'utilsateur
                    _serviceOperateur.SaveOperateur(operateur);
                    // On envoi le password par mail
                    if (string.IsNullOrEmpty(operateur.OPER_MAIL) == false)
                    {
                        string subject = NeoEmailText.GetString("ResetPassword_MailSubject");
                        string body = NeoEmailText.GetString("ResetPassword_MailBody", operateur.OperateurFullName, vmPwdReset.UserPassword);
                        SmtpTools.SendMail(operateur.OPER_MAIL, body, subject);
                    }
                    return Json(new { success = true, error = "", message = NeoMessages.GetString("Operateur_ResetPassword_RESET_SUCCESS", operateur.OperateurFullName)});
                }
                else
                {

                    return Json(new
                    {
                        success = false,
                        error = ModelState.Values.SelectMany(m => m.Errors)
                                 .FirstOrDefault().ErrorMessage
                                 
                    });
                }
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Json(new { success = false, error = ex.Message });
            }
        }

        public ActionResult GeneratePassword()
        {
            try
            {
                string stringData = RandomText.GetString();
                return Json(new { success = true, item = stringData }, JsonRequestBehavior.AllowGet);
            }
            catch (System.Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}