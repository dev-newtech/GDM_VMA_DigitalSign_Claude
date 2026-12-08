using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Ngdm.App.Business.Adresses;
using Ngdm.App.Core.Mvc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Ngdm.App.Web.Areas.Affaire.Controllers
{
    /// <summary>
    /// Fenêtre « Nouvelle demande de signature » d'un contrat d'affaire.
    /// Relaie les appels vers l'API externe de DigitalSign, côté serveur :
    /// la clé d'API (DigitalSignApiKey) ne quitte jamais le serveur GDM.
    /// </summary>
    public class AffaireSignatureController : NeoController
    {
        private static readonly HttpClient Http = CreateHttpClient();

        private static HttpClient CreateHttpClient()
        {
            // .NET 4.6.1 : TLS 1.2 n'est pas toujours activé par défaut
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            return new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        }

        /// <summary>Signataire échangé avec la fenêtre et avec DigitalSign.</summary>
        public class SignataireDto
        {
            public string Type { get; set; }
            public decimal GdmId { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public bool EmailFromGdm { get; set; }
            /// <summary>E-mail saisi ou modifié dans la fenêtre : il sera enregistré dans la GDM.</summary>
            public bool SaveEmail { get; set; }
        }

        public class DemandeDto
        {
            public int IdDocument { get; set; }
            public int PageNumber { get; set; }
            public string Message { get; set; }
            public List<SignataireDto> Signataires { get; set; }
        }

        private static string ApiUrl(string action)
        {
            string baseUrl = ConfigurationManager.AppSettings["DigitalSignApiUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("Paramètre DigitalSignApiUrl absent du Web.config.");
            return baseUrl.TrimEnd('/') + "/" + action;
        }

        /// <summary>Résultat d'un appel à DigitalSign : succès + données, ou message d'erreur lisible.</summary>
        private class CallResult
        {
            public bool Success;
            public JToken Data;
            public string Message;
        }

        private async Task<ActionResult> Relay(HttpMethod method, string url, object body = null)
        {
            CallResult result = await Call(method, url, body);
            return result.Success
                ? JsonNet(new { success = true, data = result.Data })
                : JsonNet(new { success = false, message = result.Message });
        }

        private async Task<CallResult> Call(HttpMethod method, string url, object body = null)
        {
            try
            {
                using (var request = new HttpRequestMessage(method, url))
                {
                    request.Headers.Add("X-Api-Key", ConfigurationManager.AppSettings["DigitalSignApiKey"] ?? "");
                    if (body != null)
                        request.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                    using (HttpResponseMessage response = await Http.SendAsync(request))
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        if (response.IsSuccessStatusCode)
                            return new CallResult { Success = true, Data = string.IsNullOrWhiteSpace(content) ? null : JToken.Parse(content) };

                        string message;
                        switch (response.StatusCode)
                        {
                            case HttpStatusCode.Unauthorized:
                                message = "DigitalSign a refusé l'appel : vérifier DigitalSignApiKey (GDM) et ExternalApi:ApiKey (DigitalSign).";
                                break;
                            case HttpStatusCode.ServiceUnavailable:
                                message = "L'API externe de DigitalSign est désactivée (ExternalApi:ApiKey non configurée).";
                                break;
                            default:
                                message = ExtractMessage(content) ?? $"DigitalSign a répondu {(int)response.StatusCode}.";
                                break;
                        }
                        return new CallResult { Message = message };
                    }
                }
            }
            catch (Exception ex)
            {
                // La cause utile est dans l'exception la plus interne (DNS, connexion refusée, certificat…)
                Exception inner = ex;
                while (inner.InnerException != null)
                    inner = inner.InnerException;
                string detail = inner == ex ? ex.Message : ex.Message + " → " + inner.Message;
                return new CallResult { Message = "DigitalSign est injoignable (" + url + ") : " + detail };
            }
        }

        /// <summary>Sérialisation Newtonsoft (le sérialiseur MVC ne sait pas écrire un JToken).</summary>
        private ContentResult JsonNet(object value)
        {
            return Content(JsonConvert.SerializeObject(value), "application/json", Encoding.UTF8);
        }

        /// <summary>Message lisible d'une réponse d'erreur (texte simple ou JSON de validation).</summary>
        private static string ExtractMessage(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return null;
            string text = content.Trim();
            if (text.StartsWith("\"") && text.EndsWith("\""))
                return JsonConvert.DeserializeObject<string>(text);
            if (text.StartsWith("{"))
            {
                try
                {
                    JObject json = JObject.Parse(text);
                    return (string)json["title"] ?? (string)json["message"] ?? text;
                }
                catch (JsonException) { }
            }
            return text.Length > 300 ? text.Substring(0, 300) : text;
        }

        private string Societe => CurrentUser?.UserSocieteCode ?? "";

        /// <summary>Document, nombre de pages et signataires de l'affaire pour préremplir la fenêtre.</summary>
        [HttpGet]
        public Task<ActionResult> Prefill(int idDocument, decimal? codeAffaire)
        {
            string url = ApiUrl("Prefill") + $"?idDocument={idDocument}&societeId={Uri.EscapeDataString(Societe)}";
            if (codeAffaire != null)
                url += "&codeAffaire=" + codeAffaire.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return Relay(HttpMethod.Get, url);
        }

        /// <summary>Recherche par nom pour les listes déroulantes (contractant, agent…).</summary>
        [HttpGet]
        public Task<ActionResult> Search(string type, string term, decimal? codeAffaire)
        {
            string url = ApiUrl("Search") + $"?type={Uri.EscapeDataString(type ?? "")}&term={Uri.EscapeDataString(term ?? "")}"
                + $"&societeId={Uri.EscapeDataString(Societe)}";
            // Ayants droit : seulement ceux du talent de l'affaire
            if (codeAffaire != null)
                url += "&codeAffaire=" + codeAffaire.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return Relay(HttpMethod.Get, url);
        }

        /// <summary>
        /// Aperçu PNG d'une page du document (onglet « Page à signer »), relayé depuis DigitalSign.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> Apercu(int idDocument, int page)
        {
            try
            {
                string url = ApiUrl("Apercu") + $"?idDocument={idDocument}&page={page}";
                using (var request = new HttpRequestMessage(HttpMethod.Get, url))
                {
                    request.Headers.Add("X-Api-Key", ConfigurationManager.AppSettings["DigitalSignApiKey"] ?? "");
                    using (HttpResponseMessage response = await Http.SendAsync(request))
                    {
                        if (!response.IsSuccessStatusCode)
                            return new HttpStatusCodeResult((int)response.StatusCode);
                        byte[] png = await response.Content.ReadAsByteArrayAsync();
                        // Le navigateur garde l'image quelques minutes : revenir sur une page ne la redemande pas
                        Response.Cache.SetCacheability(System.Web.HttpCacheability.Private);
                        Response.Cache.SetMaxAge(TimeSpan.FromMinutes(5));
                        return File(png, "image/png");
                    }
                }
            }
            catch (Exception)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadGateway);
            }
        }

        /// <summary>
        /// Envoie la demande à DigitalSign. L'opérateur et son e-mail viennent de la session GDM,
        /// jamais du navigateur. Une fois la demande créée, les e-mails saisis ou modifiés
        /// dans la fenêtre sont enregistrés dans la GDM.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> Envoyer(string demandeJson)
        {
            DemandeDto demande = JsonConvert.DeserializeObject<DemandeDto>(demandeJson ?? "{}");
            var body = new
            {
                IdDocument = demande.IdDocument,
                PageNumber = demande.PageNumber,
                Message = demande.Message,
                OperateurSource = CurrentUser?.UserLogin,
                EmailSource = CurrentUser?.UserEmail,
                SocieteId = Societe,
                Signataires = demande.Signataires ?? new List<SignataireDto>()
            };
            CallResult result = await Call(HttpMethod.Post, ApiUrl("DemandeSignature"), body);
            if (!result.Success)
                return JsonNet(new { success = false, message = result.Message });

            // La demande est créée : reporter dans la GDM les e-mails saisis ou modifiés
            var service = new ServiceAdresse(CurrentUser);
            var enregistres = new List<string>();
            var nonEnregistres = new List<string>();
            foreach (SignataireDto s in body.Signataires)
            {
                if (!s.SaveEmail || string.IsNullOrWhiteSpace(s.Email))
                    continue;
                string email = s.Email.Trim();
                try
                {
                    string raison = service.EnregistrerMailSignataire(s.Type, s.GdmId, email, Societe);
                    if (raison == null) enregistres.Add(email);
                    else nonEnregistres.Add(email + " (" + raison + ")");
                }
                catch (Exception ex)
                {
                    nonEnregistres.Add(email + " (" + ex.GetBaseException().Message + ")");
                }
            }
            return JsonNet(new { success = true, data = result.Data, emailsEnregistres = enregistres, emailsNonEnregistres = nonEnregistres });
        }
    }
}
