using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace Shop
{
    public class SendEmail
    {
        public static void Send(string To, string Subject, string Body)
        {
            string fromEmail = ConfigurationManager.AppSettings["Email.From"];
            string displayName = ConfigurationManager.AppSettings["Email.DisplayName"];

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail, displayName); 
            mail.To.Add(To);
            mail.Subject = Subject;
            mail.Body = Body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Send(mail);
        }
    }
}