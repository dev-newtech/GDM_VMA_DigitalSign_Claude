using Microsoft.VisualBasic;
using Ngdm.App.Enums.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Ngdm.App.Extensions
{
    public static class StringExtensions
    {
        private static Dictionary<char, string> _charMap = new Dictionary<char, string>() {
        { 'ê', "e"},{ 'è', "e"},{ 'ë', "e"},{ 'é', "e"},
        { 'ô', "o"},{ 'ö', "o"},{ 'î', "i"},{ 'ï', "i"},{ 'à', "a"},{ 'â', "a"},{ '?', ""},{ '!', ""},
            { '-', " "},{ '.', ""},{ 'ç', "c"},{ 'û', "u"},{ ':', " "} };


        public static string Reverse(this string sValue)
        {
            char[] charArray = sValue.ToCharArray();
            //inversion du tableau de caractères
            Array.Reverse(charArray);
            return new string(charArray);
        }

        /// <summary>
        /// Enlève 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string RemoveAccent(this string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }


        public static string TesteChaineAlphaNum(this string nom)
        {
            if (string.IsNullOrEmpty(nom))
                return "";
            Regex _rgxAlphaNum = new Regex("[^a-zA-Z0-9-]");
            return _rgxAlphaNum.Replace(nom, "");
        }
        public static string TesteChaineAlphaNumWithSpaces(this string nom)
        {
            if (string.IsNullOrEmpty(nom))
                return "";
            Regex _rgxAlphaNum = new Regex("[^a-zA-Z0-9 -]");
            return _rgxAlphaNum.Replace(nom, "");
        }
        public static string TesteNotDigitBetweenSpaces(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return "";
            string result = string.Empty;
            List<string> lst = str.Split(' ').ToList();
            int val;
            lst.RemoveAll(l => l.Length < 2 && int.TryParse(l, out val) == false);
            return string.Join(" ", lst);
        }

        public static string GetPhoneNumberString(this string telOrFax)
        {
            if (string.IsNullOrEmpty(telOrFax))
                return "";
            Regex _rgxAlphaNum = new Regex("[^0-9-]");
            //laisser que des chiffres
            telOrFax = _rgxAlphaNum.Replace(telOrFax, "");
            if (telOrFax.Length <= 10)
                return telOrFax;
            return telOrFax.Substring(telOrFax.Length - 10);
        }


        public static string ElimineAccents(this string param)
        {
            // MMA 16.3.2017 => cette méthode remplaces les caractères ayants des acceents par l'eqvl sauvegarder dans le dic statique '_charMap'
            param = param?.ToLower();
            string result = param.Aggregate(
                      new StringBuilder(),
                      (sb, c) =>
                      {
                          string r;
                          if (_charMap.TryGetValue(c, out r))
                              return sb.Append(r);
                          else
                              return sb.Append(c);
                      }).ToString();
            return result.Replace("  ", " ").Trim();
        }
       

        public static string ToStringJsBoolean(this bool param)
        {
            return param.ToString().ToLower();
        }
        public static bool ToCSharpBoolean(this string param)
        {
            bool returnValue = false;
            if (string.IsNullOrEmpty(param))
            {
                return false;
            }
            if (Boolean.TryParse(param, out returnValue) == false)
            {
                return false;
            }
            return returnValue;
        }

        public static int ToIntValue(this object value)
        {
            int returnValue = 0;

            if (value == null)
                return 0;

            if (int.TryParse(value.ToString(), out returnValue) == false)
                return 0;

            return returnValue;
        }
        public static string VerifTitreContentChiffre(this string param)
        {
            string strResult = "";
            string[] unites = new string[] { "", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf" };

            for (int i = 0; i < param.Length; i++)
            {
                if (param.Substring(i, 1).ToIntValue() > 0)
                {

                    int returnValue = 0;
                    int.TryParse(param.Substring(i, 1), out returnValue);
                    strResult = param.Replace(param.Substring(i, 1), unites[returnValue]);

                }
            }
            return strResult;
        }
        /// <summary>
        /// Remplace les apostrophes typographiques (’ ‘ ʼ ´ `) par l'apostrophe droite (').
        /// </summary>
        public static string ApostropheDroite(this string param)
        {
            if (string.IsNullOrEmpty(param))
            {
                return param;
            }
            return param.Replace('\u2019', '\'').Replace('\u2018', '\'').Replace('\u02BC', '\'').Replace('\u00B4', '\'').Replace('`', '\'');
        }

        /// <summary>
        /// Titre comparable : sans accent, sans différence de casse ni d'apostrophe (VerifTitre, batch Diff. TV).
        /// </summary>
        public static string TitreComparable(this string param)
        {
            return (param ?? "").ApostropheDroite().ElimineAccents();
        }

        public static bool VerifTitre(this string titreDB,string titreXml,string typeProg)
        {
            bool verifTitre = false;
            string monTitre = "";
            titreDB = titreDB.Replace('.', ' ').Trim();
            titreDB = titreDB.Replace('/', ' ');
            titreDB = titreDB.Replace('-', ' ');
            titreDB = titreDB.Replace('[', ' ');
            titreDB = titreDB.Replace(']', ' ');
            titreDB = titreDB.Replace('(', ' ');
            titreDB = titreDB.Replace(')', ' ');
            if (typeProg == "Série" || typeProg == "Feuilleton")
            {
                string[] seprators = new String[] { "Ep" };
                monTitre = titreDB.Split(seprators, StringSplitOptions.RemoveEmptyEntries)[0];
                if (monTitre.Trim() == titreXml.Trim() || monTitre.TitreComparable() == titreXml.TitreComparable())
                {
                    verifTitre = true;
                }
            }
            else
            {
                if (titreDB.Trim() == titreXml.Trim() || titreDB.TitreComparable() == titreXml.TitreComparable())
                {
                    verifTitre = true;
                }
            }
            return verifTitre;
        }

        public static string CompleteSaisie(this string SaisieFaite, int LongueurChaineFinale, 
            ConstantesCoteCompletion CompleterA = ConstantesCoteCompletion.cocGauche, 
            string CaractereDeCompletion = "0")
        {

            if (string.IsNullOrEmpty(SaisieFaite))
                return "";

            string result = "";
            try
            {

                //si cocGauche est passé, on complète à gauche
                if (CompleterA == ConstantesCoteCompletion.cocGauche)
                {
                    SaisieFaite = SaisieFaite.Substring(Math.Max(SaisieFaite.Length - LongueurChaineFinale, 0)); // troncature au max de la chaine
                    result = new string(CaractereDeCompletion[0], LongueurChaineFinale - Strings.Len(SaisieFaite)) + SaisieFaite;
                }
                else
                {
                    //sinon à droite
                    SaisieFaite = SaisieFaite.Substring(0, Math.Min(LongueurChaineFinale, SaisieFaite.Length)); // troncature au max de la chaine
                    result = SaisieFaite + new string(CaractereDeCompletion[0], LongueurChaineFinale - Strings.Len(SaisieFaite));
                }
            }
            catch
            {
                return "";
            }
            return result;

        }

    }


}
