using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Business.Base
{
    public partial class ServiceBase
    {

        public List<string> RecupMotSigni(EFDbContext _context, string szChaineComp, string CodeMotSupp)

        {
            string temp = szChaineComp;
            szChaineComp = $" {szChaineComp.ToUpper()} ";
            //Tranforme en Maj et supprime les apostrophes
            szChaineComp = szChaineComp.Replace("'", " ");
            //'Boucle sur tous les caractères
            szChaineComp = szChaineComp.ElimineAccents(); // !!!
                                                          // 'Supprime un caractère entouré de deux espaces et qui n'est pas un chiffre
            szChaineComp = szChaineComp.TesteNotDigitBetweenSpaces();
            var motsASupp = _context.Mot_Supp.Where(m => m.MOT_SUPP_CODE == CodeMotSupp).ToList();
            //Supprime les mots clés à supprimer
            foreach (var mot in motsASupp)
            {
                szChaineComp = szChaineComp.Replace($" {mot.MOT_SUPP_LIBE?.Trim().ToUpper()} ", " ");
            }
            var szTab = szChaineComp?.Trim()?.Split(' ');

            List<string> lstMots = new List<string>();
            // supprimer les occurrences :
            var groupes = szTab.GroupBy(g => g);
            if (groupes != null && groupes.Any())
            {
                foreach (var grp in groupes)
                {
                    if (string.IsNullOrEmpty(grp.Key) == false)
                    { lstMots.Add(grp.Key); }
                }
            }

            return lstMots;
        }
    }
}
