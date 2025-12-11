using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Web;

namespace Perfume.Helpers
{
    public class MailHelper
    {
        public static async Task SendMailAsync(string toEmail, string subject, string body)
        {
            var from = ConfigurationManager.AppSettings["mailAccount"];
            var smtpSection = (System.Net.Configuration.SmtpSection)
                                ConfigurationManager.GetSection("system.net/mailSettings/smtp");

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(smtpSection.From);
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient client = new SmtpClient();
            client.Host = smtpSection.Network.Host;
            client.Port = smtpSection.Network.Port;
            client.EnableSsl = smtpSection.Network.EnableSsl;
            client.Credentials = new NetworkCredential(
                                    smtpSection.Network.UserName,
                                    smtpSection.Network.Password);

            await client.SendMailAsync(mail);
        }
    }
}