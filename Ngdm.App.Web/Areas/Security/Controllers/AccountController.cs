using Ngdm.App.Business;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Security;
using Ngdm.App.Core.Mvc;
using Ngdm.App.Core.Shared;
using Ngdm.App.Enums.Core;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Web.Security;

namespace Ngdm.App.Web.Areas.Security.Controllers
{
    public class AccountController : NeoController
    {
        private ServiceSecurity _serviceSecurity = null;
        public AccountController() : base()
        {
            _serviceSecurity = new ServiceSecurity();
        }

        //
        // GET: /Account/
        [AllowAnonymous]
        public ActionResult Login()
        {
            VMUserProfile user = new VMUserProfile();
            user.CurrentApplication = Enums.Core.EnumCurrentApplication.AccessGDM;
            return View("Login", user);
        }

        // GET: /Account/
        [AllowAnonymous]
        public ActionResult LoginGDA()
        {
            VMUserProfile user = new VMUserProfile();
            user.CurrentApplication = Enums.Core.EnumCurrentApplication.AccessGDA;
            return View("Login", user);
        }

        [AllowAnonymous]
        public JsonResult IsUserAuthenticated()
        {
            return Json( new { isAuthenticated = IsAuthenticated });
        }


        public ActionResult LoginPartial()
        {
            ViewBag.IsAuthenticated = IsAuthenticated;
            return View(CurrentUser);
        }

        //User is the model. and value for returnUrl will be automatically received by this action.
        [AllowAnonymous]
        [HttpPost]
        public ActionResult LoginUser(VMUserProfile user, string returnUrl)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string userName = user.UserLogin.ToUpper().Trim();
                    string userPassword = user.UserPassword.ToUpper().Trim();

                    string message = "";

                    //Verify credentials against database in real project
                    VMUserProfile userProfile = _serviceSecurity.UserLogin(user, ref message);
                    // Ne pas mettre les droits domaines dans la cookie
                    // Taille max : 4 096 Ok
                    user.DroitDomaines = null;
                    if (userProfile != null)
                    {
                        // Create the authentication ticket with custom user data.
                        var serializer = new JavaScriptSerializer();
                        string userData = serializer.Serialize(userProfile);
                        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1,
                                userProfile.UserLogin,
                                DateTime.Now,
                                DateTime.Now.AddDays(30), // 1 mois connecté
                                true,
                                userData,
                                FormsAuthentication.FormsCookiePath);
                        // Encrypt the ticket.
                        string encTicket = FormsAuthentication.Encrypt(ticket);
                        // Create the cookie.
                        Response.Cookies.Add(new HttpCookie(FormsAuthentication.FormsCookieName, encTicket));

                        if (string.IsNullOrEmpty(returnUrl))
                        {
                            switch (user.CurrentApplication)
                            {
                                case Enums.Core.EnumCurrentApplication.AccessGDM:
                                    returnUrl = Url.Action("Index", "Home", new { area = "" });
                                    break;
                                case Enums.Core.EnumCurrentApplication.AccessGDA:
                                    returnUrl = Url.Action("Index", "GDAMain", new { area = "GestionArchives" });
                                    break;
                            }

                        }
                        return Json(new { success = true, urlTo = returnUrl, error = "" });
                    }
                    else
                    {
                        return Json(new { success = false, error = message });
                    }
                }
                else
                {
                    return Json(new { success = false, error = NeoMessages.GetString("General_App_INTERNAL_ERROR") });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = NeoMessages.GetString("General_App_INTERNAL_ERROR") });
            }

        }

        [Authorize]
        [HttpPost]
        public ActionResult LogOut(string id)
        {
            FormsAuthentication.SignOut();
            EnumCurrentApplication enumAccessApp;
            string loginUrl = "Login";
            if (Enum.TryParse(id, out enumAccessApp))
            {
                switch (enumAccessApp)
                {
                    case EnumCurrentApplication.AccessGDM:
                        loginUrl = "Login";
                        break;
                    case EnumCurrentApplication.AccessGDA:
                        loginUrl = "LoginGDA";
                        break;
                }
            }
            return RedirectToAction(loginUrl);
        }
    }
}