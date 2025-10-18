using Microsoft.AspNetCore.Mvc.Rendering;
using ProductRating.Utility.ViewModel;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProductRating.Utility
{
    public static class EmailHelper
    {
        public static SMTPSettings _Config { get; set; } = new SMTPSettings();

        public static async Task SendEmail(string recipientEmail, string subject, string body, string attachmentPath = "")
        {
            if (!_Config.HasEmailNotification)
            {
                Log.Warning("Email notifications are disabled. Email not sent to {RecipientEmail}.", recipientEmail);
                return;
            }
            MailMessage mail = new MailMessage(_Config.SMTPFrom, recipientEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            if (!string.IsNullOrEmpty(attachmentPath))
            {

                if (File.Exists(attachmentPath))
                {
                    Attachment attachment = new Attachment(attachmentPath, MediaTypeNames.Application.Octet);
                    mail.Attachments.Add(attachment);
                }
            }

            SmtpClient smtpClient = new SmtpClient(_Config.SMTPServer)
            {
                Port = _Config.SMTPPort,
                Credentials = new NetworkCredential(_Config.SMTPUser, _Config.SMTPPassword),
                EnableSsl = _Config.EnableSSL,
            };

            try
            {
                await smtpClient.SendMailAsync(mail);

            }
            catch (SmtpException smtpEx)
            {
                Log.Error(smtpEx, "SMTP error occurred while sending email to {RecipientEmail}.", recipientEmail);
                throw new InvalidOperationException($"SMTP error: {smtpEx.Message}", smtpEx);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while sending email to {RecipientEmail}.", recipientEmail);
                throw new InvalidOperationException($"Failed to send email to {recipientEmail}: {ex.Message}", ex);
            }
            finally
            {
                mail.Dispose();
                smtpClient.Dispose();
            }
        }
    }
}