using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using Ngdm.App.Entities;
using Ngdm.App.Extensions;

namespace Ngdm.App.Tools
{
    public class EmailConfig
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpSenderEmail { get; set; }
        public string SmtpSenderName { get; set; }
        public string SmtpPassword { get; set; }
        public bool SmtpUseSSl { get; set; }
    }
    public static class MailKitTools
    {
        public static async Task SendEmailAsync(string p_dest, string p_corpsMessage,
   string p_subjectMessage, string p_copieMail = null, List<string> pAttachment = null)
        {
            bool SmtpSendMailEnabled = ConfigurationManager.AppSettings["SmtpSendMailEnabled"].IsTrue();
            if (SmtpSendMailEnabled == false)
            {
                throw new System.Exception("Contacter votre administrateur.\n[SmtpSendMailEnabled=OFF].");
            }

            EmailConfig _emailConfig = new EmailConfig();
            _emailConfig.SmtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            _emailConfig.SmtpUsername = ConfigurationManager.AppSettings["SmtpUserName"];
            _emailConfig.SmtpPassword = ConfigurationManager.AppSettings["SmtpUserPassword"];
            _emailConfig.SmtpPort = ConfigurationManager.AppSettings["SmtpTcpPort"].ToIntValue();
            _emailConfig.SmtpSenderEmail = ConfigurationManager.AppSettings["SmtpSenderEmail"];
            _emailConfig.SmtpSenderName = ConfigurationManager.AppSettings["SmtpSenderDisplayName"];
            _emailConfig.SmtpUseSSl = ConfigurationManager.AppSettings["SmtpUseSSl"].IsTrue();

            await SendEmailAsync(p_dest, p_corpsMessage, p_subjectMessage, _emailConfig, true, p_copieMail, pAttachment);

        }
       
        public static async Task SendEmailAsync(string p_dest, string body, string subject,
        EmailConfig _emailConfig, bool isHtml = false, string p_copieMail = null, List<string> pAttachment = null)
        {

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailConfig.SmtpSenderName, _emailConfig.SmtpSenderEmail));

            // Split p_recepteur
            if (p_dest.Contains(";"))
            {
                string[] ListDestinataire = p_dest.Split(';');
                foreach (string dest in ListDestinataire)
                {
                    if (!string.IsNullOrEmpty(dest))
                        message.To.Add(new MailboxAddress(dest, dest));
                }
            }
            else
            {
                message.To.Add(new MailboxAddress(p_dest, p_dest));
            }

            message.Subject = subject;
            var textFormat = isHtml ? TextFormat.Html : TextFormat.Plain;
            message.Body = new TextPart(textFormat)
            {
                Text = body
            };
            if (pAttachment != null)
            {
                var builder = new BodyBuilder { HtmlBody = body };
                foreach (string file in pAttachment)
                {
                    builder.Attachments.Add(file);
                }
                message.Body = builder.ToMessageBody();
            }

            // Split CC
            if (p_copieMail != null)
            {
                if (p_copieMail.Contains(";"))
                {
                    string[] ListCopieCachee = p_copieMail.Split(';');
                    foreach (string dest in ListCopieCachee)
                    {
                        if (!string.IsNullOrEmpty(dest))
                        {
                            message.Cc.Add(new MailboxAddress(dest, dest));
                        }
                    }
                }
                else if (string.IsNullOrEmpty(p_copieMail) == false)
                {
                    message.Cc.Add(new MailboxAddress(p_copieMail, p_copieMail));
                }

            }
            try
            {
                using (var client = new MailKit.Net.Smtp.SmtpClient())
                {
                    // Accept all SSL certificates (in case the server supports STARTTLS)

                    if (!_emailConfig.SmtpUseSSl)
                    {
                        /*
                       If you are connecting to one of the standard ports above, you will need to use SecureSocketOptions.None,
                       SecureSocketOptions.StartTls or SecureSocketOptions.StartTlsWhenAvailable. 
                       */
                        await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.SmtpPort, SecureSocketOptions.StartTls);
                    }
                    else
                    {
                        client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                        await client.ConnectAsync(_emailConfig.SmtpServer, _emailConfig.SmtpPort, true);

                    }
                    // Note: since we don't have an OAuth2 token, disable
                    // the XOAUTH2 authentication mechanism.
                    client.AuthenticationMechanisms.Remove("XOAUTH2");

                    // Note: only needed if the SMTP server requires authentication
                    await client.AuthenticateAsync(_emailConfig.SmtpUsername, _emailConfig.SmtpPassword);

                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                    TraceEmail(message);
                }
            }
            catch (System.Exception ex)
            {
                TraceEmail(message, false, false, null, ex);
                throw;
            }
        }
        public static void TraceEmail(MimeMessage message, bool sucess = true,
        bool canceled = false, System.Exception error = null, System.Exception ex = null)
        {
            string p_smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            int p_smtpTcpPort = ConfigurationManager.AppSettings["SmtpTcpPort"].GetIntValue();
            bool SmtpUseSSl = ConfigurationManager.AppSettings["SmtpUseSSl"].IsTrue();
            string attachments = "";
            foreach (var fileAttached in message.Attachments)
            {
                attachments += fileAttached + ";";
            }
            string errorDetails = "";
            if (error != null)
            {
                errorDetails = error.GetMessages();
            }
            string exceptionDetails = "";
            if (ex != null)
            {
                exceptionDetails = ex.GetMessages();
            }
            string sql = "";
            try
            {
                sql += "INSERT INTO[dbo].[EmailTrafic]                                   ";
                sql += "           (                                                     ";
                sql += "            [mailTo]                                             ";
                sql += "           ,[mailServer]                                         ";
                sql += "           ,[mailTcpPort]                                        ";
                sql += "           ,[mailUseSsl]                                         ";
                sql += "           ,[mailGdmWebHost]                                     ";
                sql += "           ,[mailFromAddress]                                           ";
                sql += "           ,[mailFromDisplayName]                                           ";
                sql += "           ,[mailCc]                                             ";
                sql += "           ,[mailBcc]                                            ";
                sql += "           ,[mailSubject]                                        ";
                sql += "           ,[mailSubjectEncoding]                                        ";
                sql += "           ,[mailBody]                                           ";
                sql += "           ,[mailBodyEncoding]                                           ";
                sql += "           ,[mailBodyTransferEncoding]                                           ";
                sql += "           ,[mailAttachments]                                    ";
                sql += "           ,[mailSuccess]                                        ";
                sql += "           ,[mailCanceled]                                       ";
                sql += "           ,[mailSmtpError]                                      ";
                sql += "           ,[mailDotNetException])                               ";
                sql += "     VALUES                                                      ";
                sql += $"           ({message.To.ToString().ToSqlValue()}                   ";
                sql += $"           ,{p_smtpServer.ToSqlValue()}                         ";
                sql += $"           ,{p_smtpTcpPort}                                    ";
                sql += $"           ,{(SmtpUseSSl ? "1" : "0")}                                       ";
                sql += $"           ,{System.Environment.MachineName.ToSqlValue()}      ";
                sql += $"           ,{message.From.Mailboxes.Single().Address.ToString().ToSqlValue()}                           ";
                sql += $"           ,{message.From.FirstOrDefault().Name.ToString().ToSqlValue()}                           ";
                sql += $"           ,{message.Cc?.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Bcc?.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Subject.ToString().ToSqlValue()}                   ";
                sql += $"           ,{System.Text.Encoding.GetEncoding("utf-8").WebName.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Body.ToString().ToSqlValue()}                   ";
                sql += $"           ,{System.Text.Encoding.GetEncoding("utf-8").ToString().ToSqlValue()}                   ";
                sql += $"           ,{System.Text.Encoding.GetEncoding("utf-8").ToString().ToSqlValue()}                   ";
                sql += $"           ,{attachments.ToSqlValue()}                   ";
                sql += $"           ,{(sucess ? "1" : "0")}                                     ";
                sql += $"           ,{(canceled ? "1" : "0")}                                     ";
                sql += $"           ,{errorDetails.ToSqlValue()}                   ";
                sql += $"           ,{exceptionDetails.ToSqlValue()}  ";

                sql += " );";

                using (EFDbContext dbx = new EFDbContext())
                {

                    dbx.Database.ExecuteSqlCommand(sql);
                }
            }
            catch (System.Exception sqlException)
            {
                string str = sqlException.Message;

            }
        }
    }
}
