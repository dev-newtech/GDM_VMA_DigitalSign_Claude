using Ngdm.App.Business.Base;
using Ngdm.App.Business.Messages;
using Ngdm.App.Business.Services;
using Ngdm.App.Entities;
using Ngdm.App.Enums.Constants;
using Ngdm.App.Enums.Core;
using Ngdm.App.Extensions;
using Ngdm.App.Mapping;
using Ngdm.App.Mapping.AreaConfig;
using Ngdm.App.Tools;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Security
{
    public class ServiceSecurity : ServiceBase
    {
        MappingContext<AutoMapperSecurityConfig> _mappingContext = null;

        public ServiceSecurity() : base()
        {
            _mappingContext = new MappingContext<AutoMapperSecurityConfig>(SocieteCode);
        }
        public VMUserProfile UserLogin(VMUserProfile user, ref string message)
        {

            if (string.IsNullOrEmpty(user.UserLogin))
            {
                message = NeoMessages.GetString("Security_UserLogin_MISSING_LOGIN");
                return null;
            }

            if (string.IsNullOrEmpty(user.UserPassword))
            {
                message = NeoMessages.GetString("Security_UserLogin_MISSING_PWD");
                return null;
            }

            if (string.IsNullOrEmpty(user.UserSocieteLoginCode))
            {
                message = NeoMessages.GetString("Security_UserLogin_MISSING_SOCIETE");
                return null;
            }

            string inputUserName = user.UserLogin;
            string inputUserPassword = user.UserPassword;
            string inputSocieteLoginCode = user.UserSocieteLoginCode;

            Operateur mOperateur = null;

            using (EFDbContext ctx = new EFDbContext())
            {
                mOperateur = ctx.Operateur.FirstOrDefault(op => op.OPER_CODE == inputUserName); // && op.OPER_MDP == userPasswordCrypted);

                // Check login de l'opérateur
                if (mOperateur == null)
                {
                    message = NeoMessages.GetString("Security_UserLogin_INVALID_ACCOUNT");
                    return null;
                }

                // Vérifier le type de compte :  Ancien Compte ou Compte GDM Web
                switch (mOperateur.IsUserWeb)
                {
                    case false: // Ancien Compte: App VB6
                        // Cryptage avec l'ancien Algorithme (Transcod. VB6)
                        string userPasswordCrypted = Cryptage.CrypteMDPOldUser(inputUserPassword);
                        // Ancien Algo : Comparer les chaînes cryptées
                        if (mOperateur.OPER_MDP != userPasswordCrypted)
                        {
                            message = NeoMessages.GetString("Security_UserLogin_INVALID_ACCOUNT");
                            return null;
                        }
                        break;

                    case true: //  Nouveau Compte GDM Web
                        // Décryptage avec le nouvel Algorithme (Transcod. VB6)
                        string userPasswordDB = Cryptage.DecryptWebPwd(mOperateur.OPER_MDP_WEB, CST_Core.NEO_PWD_PHRASE);
                        // Nouvel Algo : Comparer les chaînes claires
                        if (inputUserPassword != userPasswordDB)
                        {
                            message = NeoMessages.GetString("Security_UserLogin_INVALID_ACCOUNT");
                            return null;
                        }
                        break;
                }

                // Mapping du model vers ViewModel
                VMOperateur vmOperateur = _mappingContext.GetViewModel<Operateur, VMOperateur>(mOperateur);

                // Récupréer  Societe sélectionnée à la phase de login
                VMSociete societeLoginViewModel = GetSociete(inputSocieteLoginCode);

                // Sécurité et droits par société
                user.StrDroitSocietes = vmOperateur.OPER_DROI_STE;

                // On parse les droits relatifs à la société sélectionnée au moment du login
                user.DroitSocietes = DroitStringParser.GetDroitsSociete(user.StrDroitSocietes, ctx.Societe.Count()).ToList();

                // Test des droits sur la société
                if (HasDroitSociete(user, inputSocieteLoginCode) == false)
                {
                    message = NeoMessages.GetString("Security_UserLogin_DROIT_SOCIETE");
                    return null;
                }

                // Sécurité et droits par domaine
                user.StrDroitDomaines = vmOperateur.OPER_DROI_CLAS;

                // On parse les droits relatifs aux domaines de l'utilisateur
                user.DroitDomaines = DroitStringParser.GetDroitsDomaine(user.StrDroitDomaines).ToList();

                // Test des droits GDA si l'accès a été demandé
                if (user.CurrentApplication == EnumCurrentApplication.AccessGDA
                    && HasDroitGestionDesArchives(user) == false)
                {
                    message = NeoMessages.GetString("Security_UserLogin_DROIT_GDA");
                    return null;
                }

                // On complète les informations générales du profil
                user.OPER_ID = vmOperateur.OPER_ID;
                user.OperateurType = vmOperateur.OPER_TYPE;
                user.UserEmail = vmOperateur.OPER_MAIL;
                user.UserFirstName = vmOperateur.OPER_PREN;
                user.UserLastName = vmOperateur.OPER_NOM;
                user.UserGroup = vmOperateur.OPER_GROU;
                user.User_MDP_WEB = vmOperateur.OPER_MDP_WEB;
                // On complète les informations relatives à la société d'appartenance
                user.UserSocieteCode = vmOperateur.Societe?.SOCI_CODE;
                user.UserSocieteLibelle = vmOperateur.Societe?.SOCI_LIBE;

                // On complète les informations relatives à la société sélectionnée au moment du login
                user.UserSocieteLoginCode = societeLoginViewModel?.SOCI_CODE;
                user.UserSocieteLoginLibelle = societeLoginViewModel?.SOCI_LIBE;
                user.UserSocieteLoginId = societeLoginViewModel.SOCI_ID;

                // AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
                user.SocieteExerciePrecedentDebut = societeLoginViewModel?.SOCI_EXCO_PREC_DEBU;
                // AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
                user.SocieteExercieCourantDebut = societeLoginViewModel?.SOCI_EXCO_COUR_DEBU;
                user.SocieteExercieCourantFin = societeLoginViewModel?.SOCI_EXCO_COUR_FIN;
                // AFA 19/07/2017 prop a utilisé lors de la validation de l'echeance par le serveur
                user.SocieteExerciePrecedentClos = societeLoginViewModel.SOCI_EXCO_PREC_CLOS.IsTrue();
                user.MontantSigne = societeLoginViewModel?.SOCI_MONT_SIGN_BOOL;
                user.SOCI_1ER_SIGN = societeLoginViewModel?.SOCI_1ER_SIGN;
                user.SOCI_2EME_SIGN = societeLoginViewModel?.SOCI_2EME_SIGN;
                user.SOCI_DATE_ARRE = societeLoginViewModel?.SOCI_DATE_ARRE;

                // Theme css  / kendo pour la navigation
                SetUserTheme(user);

                //Mise à jour des dates d'assujétissement si nécessaire
                if (DateTime.Now.Year != societeLoginViewModel.SOCI_ANNE_COMP_TVA)
                {
                    MajCompteurTVA(societeLoginViewModel.SOCI_CODE);
                }
                return user;
            }
        }

        private bool HasDroitSociete(VMUserProfile mUser, string societeLoginCode)
        {
            if (mUser.StrDroitSocietes == "*")
                return true;
            else if (mUser.DroitSocietes.Contains(Convert.ToInt32(societeLoginCode)))
                return true;
            else
                return false;
        }
        public static bool HasDroit(CST_Droits privilege, VMUserProfile userProfile)
        {
            if (userProfile.IsHyperviseur)
            {
                return true;
            }
            return userProfile.DroitDomaines.Contains(privilege);
        }
        public static bool HasDroits(CST_Droits[] privileges, VMUserProfile userProfile)
        {
            if (userProfile.IsHyperviseur)
            {
                return true;
            }
            bool hasDroit = true;
            foreach (CST_Droits privilege in privileges)
            {
                hasDroit = HasDroit(privilege, userProfile);
                if (!hasDroit)
                {
                    break;
                }
            }
            return hasDroit;
        }
        private bool HasDroitGestionDesArchives(VMUserProfile mUser)
        {
            CST_Droits[] droitsGestionDesArchives = new CST_Droits[]
                  {
                      CST_Droits.STI_DROIT_CONS_ARCHIVE_AFFAIRE,
                      CST_Droits.STI_DROIT_MAJ_ARCHIVE_AFFAIRE,
                      CST_Droits.STI_DROIT_CONS_ARCHIVE_MANDAT,
                      CST_Droits.STI_DROIT_MAJ_ARCHIVE_MANDAT
                  };
            return HasDroits(droitsGestionDesArchives, mUser);
        }

        private void SetUserTheme(VMUserProfile currentUser)
        {

            switch (currentUser.OperateurType)
            {
                case "HPR":
                    currentUser.UserThemeAppUI = "Default";
                    currentUser.UserThemeKendo = "bootstrap";
                    break;
                case "SPR":
                    currentUser.UserThemeAppUI = "Default";
                    currentUser.UserThemeKendo = "bootstrap";
                    break;
                case "OPR":
                    currentUser.UserThemeAppUI = "Default";
                    currentUser.UserThemeKendo = "bootstrap";
                    break;
            }
        }

        public VMSociete GetSociete(string codeSciete)
        {
            VMSociete vmSociete = new VMSociete();
            using (EFDbContext ctx = new EFDbContext())
            {
                Societe mSociete = ctx.Societe.FirstOrDefault(op => op.SOCI_CODE == codeSciete);
                if (mSociete != null)
                {
                    vmSociete = _mappingContext.GetViewModel<Societe, VMSociete>(mSociete);
                }
            }
            return vmSociete;
        }

        public VMOperateur GetUserById(decimal id)
        {
            using (EFDbContext ctx = new EFDbContext())
            {
                Operateur mOperateur = ctx.Operateur.FirstOrDefault(op => op.OPER_ID == id);
                if (mOperateur == null)
                {
                    return null;
                }
                VMOperateur vmOperateur = _mappingContext.GetViewModel<Operateur, VMOperateur>(mOperateur);
                return vmOperateur;
            }
        }

        private void MajCompteurTVA(string codeSociete)
        {
            using (EFDbContext _context = new EFDbContext())
            {

                ServiceCommun _serviceCommun = new ServiceCommun(CurrentUser);
                decimal _tva_Montant = _serviceCommun.RecupereParametreSysteme(ParametresSysteme.psysPlafondTVAAnneePrecedente).GetDecimalValue();
                StringBuilder sqlUpdate = new StringBuilder();
                //Update TVA_TALENT_COMPTEUR
                sqlUpdate.AppendLine("UPDATE TVA_TALENT_COMPTEUR ");
                sqlUpdate.AppendLine($" SET TVAT_DATE ={DateTime.Now.ToSqlValue()} ");
                sqlUpdate.AppendLine($" WHERE TVAT_ANNE = {Convert.ToInt32(DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)) - 1} ");
                sqlUpdate.AppendLine($" AND TVAT_MONT > {_tva_Montant.ToSqlValue()} ");
                sqlUpdate.AppendLine($" AND tvat_date is null ");
                sqlUpdate.AppendLine($" AND soci_code ='{codeSociete}' ;");

                //Update SOCIETE
                sqlUpdate.AppendLine(" UPDATE SOCIETE ");
                sqlUpdate.AppendLine($" SET SOCI_ANNE_COMP_TVA = {DateTime.Now.ToString(CST_Core.NEO_YEAR_DATE_FORMAT)} ");
                sqlUpdate.AppendLine($" WHERE soci_code  ='{codeSociete}' ;");

                _context.Database.ExecuteSqlCommand(sqlUpdate.ToString());
            }
        }
    }
}
