using Ngdm.App.Entities;
using Ngdm.App.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public class SmtpTools
    {
        public static void SendMail(string p_dest, string p_corpsMessage,
   string p_subjectMessage, string p_copieMail = null, string v_bcc = null,
   List<string> pAttachment = null)
        {
            string p_smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            string p_smtpTcpPort = ConfigurationManager.AppSettings["SmtpTcpPort"];
            string p_smtpSenderEmail = ConfigurationManager.AppSettings["SmtpSenderEmail"];
            string p_smtpSenderDisplayName = ConfigurationManager.AppSettings["SmtpSenderDisplayName"];
            string p_smtpUserName = ConfigurationManager.AppSettings["SmtpUserName"];
            string p_smtpUserPassword = ConfigurationManager.AppSettings["SmtpUserPassword"];


            SmtpSendMail(p_dest, p_corpsMessage, p_subjectMessage, p_smtpServer, p_smtpTcpPort,
                p_smtpSenderEmail, p_smtpSenderDisplayName, p_smtpUserName, p_smtpUserPassword
                , p_copieMail, pAttachment);
        }

        public static async Task SendMailAsync(string p_dest, string p_corpsMessage,
           string p_subjectMessage, string p_copieMail = null, string v_bcc = null,
           List<string> pAttachment = null)
        {
            string p_smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            string p_smtpTcpPort = ConfigurationManager.AppSettings["SmtpTcpPort"];
            string p_smtpSenderEmail = ConfigurationManager.AppSettings["SmtpSenderEmail"];
            string p_smtpSenderDisplayName = ConfigurationManager.AppSettings["SmtpSenderDisplayName"];
            string p_smtpUserName = ConfigurationManager.AppSettings["SmtpUserName"];
            string p_smtpUserPassword = ConfigurationManager.AppSettings["SmtpUserPassword"];


            await SmtpSendMailAsync(p_dest, p_corpsMessage, p_subjectMessage, p_smtpServer, p_smtpTcpPort,
                p_smtpSenderEmail, p_smtpSenderDisplayName, p_smtpUserName, p_smtpUserPassword
                , p_copieMail, pAttachment);
        }


        public static void SmtpSendMail(string p_dest, string p_corpsMessage,
   string p_subjectMessage, string p_smtpServer, string p_smtpTcpPort,
   string p_smtpSenderEmail, string p_smtpSenderDisplayName, string p_smtpUserName,
   string p_smtpUserPassword, string p_copieMail = null, List<string> pAttachment = null)
        {
            bool SmtpSendMailEnabled = ConfigurationManager.AppSettings["SmtpSendMailEnabled"].IsTrue();
            if (SmtpSendMailEnabled == false)
            {
                throw new System.Exception("Contacter votre administrateur.\n[SmtpSendMailEnabled=OFF].");
            }
            bool SmtpUseSSl = ConfigurationManager.AppSettings["SmtpUseSSl"].IsTrue();

            MailMessage v_message = new MailMessage();
            try
            {
                using (SmtpClient v_smtpClient = new SmtpClient(p_smtpServer))
                {
                    int iSmtpPort = 0;
                    if (string.IsNullOrEmpty(p_smtpTcpPort) == false && Int32.TryParse(p_smtpTcpPort, out iSmtpPort))
                    {
                        v_smtpClient.Port = iSmtpPort;
                    }
                    v_smtpClient.EnableSsl = SmtpUseSSl;
                    if (p_smtpUserName != "")
                    {
                        v_smtpClient.Credentials = new System.Net.NetworkCredential(p_smtpUserName, p_smtpUserPassword);
                    }
                    MailAddress v_from = new MailAddress(p_smtpSenderEmail, p_smtpSenderDisplayName);

                    // Split p_recepteur
                    if (p_dest.Contains(";"))
                    {
                        string[] ListDestinataire = p_dest.Split(';');
                        foreach (string dest in ListDestinataire)
                        {
                            if (!string.IsNullOrEmpty(dest))
                                v_message.To.Add(dest);
                        }
                    }
                    else
                        v_message.To.Add(p_dest);

                    // Split CC
                    if (p_copieMail != null)
                    {
                        if (p_copieMail.Contains(";"))
                        {
                            string[] ListCopieCachee = p_copieMail.Split(';');
                            foreach (string dest in ListCopieCachee)
                            {
                                if (!string.IsNullOrEmpty(dest))
                                    v_message.CC.Add(dest);
                            }
                        }
                        else if (string.IsNullOrEmpty(p_copieMail) == false)
                            v_message.CC.Add(p_copieMail);

                    }
                    v_message.From = v_from;
                    v_message.Subject = p_subjectMessage;
                    v_message.SubjectEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    v_message.IsBodyHtml = true;
                    v_message.Body = p_corpsMessage;
                    v_message.BodyEncoding = System.Text.Encoding.GetEncoding("utf-8");

                    if (pAttachment != null)
                    {
                        for (int i = 0; i < pAttachment.Count; i++)
                        {
                            string sFile = pAttachment[i];
                            if (sFile != "" && sFile != null)
                            {
                                Attachment oAttch = new Attachment(sFile);
                                Attachment attachment = new Attachment(sFile, MediaTypeNames.Application.Octet);
                                // SST : 24/07/2018
                                // Résolution du commentaire de Yvonnick par rapport au problème d'envoi avec pièce jointe
                                // "Hello, j'ai essayé, je n'ai pas reçu d'email et l'ouverture d'un fichier
                                // avec possibilité de télécharger en pdf/excel/etc... ne fonctionne pas comme les 2 autres 
                                // tableaux de rem sup (par contractants et par oeuvre)"
                                // Ticket HelpDesk : 
                                // --> Explicitly filling in the ContentDisposition fields did the trick.
                                // https://stackoverflow.com/questions/2825950/sending-email-with-attachments-from-c-attachments-arrive-as-part-1-2-in-thunde
                                ContentDisposition disposition = attachment.ContentDisposition;
                                disposition.CreationDate = File.GetCreationTime(sFile);
                                disposition.ModificationDate = File.GetLastWriteTime(sFile);
                                disposition.ReadDate = File.GetLastAccessTime(sFile);
                                disposition.FileName = Path.GetFileName(sFile);
                                disposition.Size = new FileInfo(sFile).Length;
                                disposition.DispositionType = DispositionTypeNames.Attachment;
                                v_message.Attachments.Add(oAttch);
                            }
                        }
                    }

                    v_smtpClient.Send(v_message);
                    SmtpTools.TraceEmail(v_message,true, false, null, null);
                }
            }
            catch (System.Exception mailException)
            {
                SmtpTools.TraceEmail(v_message, false, false, null, mailException);
                throw;
            }
        }


        public static async Task SmtpSendMailAsync(string p_dest, string p_corpsMessage,
   string p_subjectMessage, string p_smtpServer, string p_smtpTcpPort,
   string p_smtpSenderEmail, string p_smtpSenderDisplayName, string p_smtpUserName,
   string p_smtpUserPassword, string p_copieMail = null, List<string> pAttachment = null)
        {
            bool SmtpSendMailEnabled = ConfigurationManager.AppSettings["SmtpSendMailEnabled"].IsTrue();
            if (SmtpSendMailEnabled == false)
            {
                throw new System.Exception("Contacter votre administrateur.\n[SmtpSendMailEnabled=OFF].");
            }
            bool SmtpUseSSl = ConfigurationManager.AppSettings["SmtpUseSSl"].IsTrue();

            MailMessage v_message = new MailMessage();
            try
            {
                using (SmtpClient v_smtpClient = new SmtpClient(p_smtpServer))
                {
                    int iSmtpPort = 0;
                    if (string.IsNullOrEmpty(p_smtpTcpPort) == false && Int32.TryParse(p_smtpTcpPort, out iSmtpPort))
                    {
                        v_smtpClient.Port = iSmtpPort;
                    }
                    v_smtpClient.EnableSsl = SmtpUseSSl;
                    if (p_smtpUserName != "")
                    {
                        v_smtpClient.Credentials = new System.Net.NetworkCredential(p_smtpUserName, p_smtpUserPassword);
                    }
                    MailAddress v_from = new MailAddress(p_smtpSenderEmail, p_smtpSenderDisplayName);

                    // Split p_recepteur
                    if (p_dest.Contains(";"))
                    {
                        string[] ListDestinataire = p_dest.Split(';');
                        foreach (string dest in ListDestinataire)
                        {
                            if (!string.IsNullOrEmpty(dest))
                                v_message.To.Add(dest);
                        }
                    }
                    else
                        v_message.To.Add(p_dest);

                    // Split CC
                    if (p_copieMail != null)
                    {
                        if (p_copieMail.Contains(";"))
                        {
                            string[] ListCopieCachee = p_copieMail.Split(';');
                            foreach (string dest in ListCopieCachee)
                            {
                                if (!string.IsNullOrEmpty(dest))
                                    v_message.CC.Add(dest);
                            }
                        }
                        else if (string.IsNullOrEmpty(p_copieMail) == false)
                            v_message.CC.Add(p_copieMail);

                    }
                    v_message.From = v_from;
                    v_message.Subject = p_subjectMessage;
                    v_message.SubjectEncoding = System.Text.Encoding.GetEncoding("utf-8");
                    v_message.IsBodyHtml = true;
                    v_message.Body = p_corpsMessage;
                    v_message.BodyEncoding = System.Text.Encoding.GetEncoding("utf-8");

                    if (pAttachment != null)
                    {
                        for (int i = 0; i < pAttachment.Count; i++)
                        {
                            string sFile = pAttachment[i];
                            if (sFile != "" && sFile != null)
                            {
                                Attachment oAttch = new Attachment(sFile);
                                Attachment attachment = new Attachment(sFile, MediaTypeNames.Application.Octet);
                                // SST : 24/07/2018
                                // Résolution du commentaire de Yvonnick par rapport au problème d'envoi avec pièce jointe
                                // "Hello, j'ai essayé, je n'ai pas reçu d'email et l'ouverture d'un fichier
                                // avec possibilité de télécharger en pdf/excel/etc... ne fonctionne pas comme les 2 autres 
                                // tableaux de rem sup (par contractants et par oeuvre)"
                                // Ticket HelpDesk : 
                                // --> Explicitly filling in the ContentDisposition fields did the trick.
                                // https://stackoverflow.com/questions/2825950/sending-email-with-attachments-from-c-attachments-arrive-as-part-1-2-in-thunde
                                ContentDisposition disposition = attachment.ContentDisposition;
                                disposition.CreationDate = File.GetCreationTime(sFile);
                                disposition.ModificationDate = File.GetLastWriteTime(sFile);
                                disposition.ReadDate = File.GetLastAccessTime(sFile);
                                disposition.FileName = Path.GetFileName(sFile);
                                disposition.Size = new FileInfo(sFile).Length;
                                disposition.DispositionType = DispositionTypeNames.Attachment;
                                v_message.Attachments.Add(oAttch);
                            }
                        }
                    }

                    Task tCompletion = v_smtpClient.SendMailAsync(v_message);
                    await tCompletion;
                    SmtpTools.TraceEmail(v_message, tCompletion.IsCompleted, tCompletion.IsCanceled, tCompletion.Exception, null);
                }
            }
            catch (System.Exception mailException)
            {
                SmtpTools.TraceEmail(v_message, false, false, null, mailException);
                throw;
            }
        }
        public static void TraceEmail(MailMessage message, bool sucess = true,
            bool canceled = false, System.Exception error = null, System.Exception ex = null)
        {
            string p_smtpServer = ConfigurationManager.AppSettings["SmtpServer"];
            int p_smtpTcpPort = ConfigurationManager.AppSettings["SmtpTcpPort"].GetIntValue();
            bool SmtpUseSSl = ConfigurationManager.AppSettings["SmtpUseSSl"].IsTrue();
            string attachments = "";
            foreach (Attachment fileAttached in message.Attachments)
            {
                attachments += fileAttached.Name + ";";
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
                sql += $"           ,{message.From.Address.ToString().ToSqlValue()}                           ";
                sql += $"           ,{message.From.DisplayName.ToString().ToSqlValue()}                           ";
                sql += $"           ,{message.CC?.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Bcc?.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Subject.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.SubjectEncoding.WebName.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.Body.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.BodyEncoding.ToString().ToSqlValue()}                   ";
                sql += $"           ,{message.BodyTransferEncoding.ToString().ToSqlValue()}                   ";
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
