using Demo.DAL.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Commons.Services.EmailSettings
{
    public class EmailSettings : IEmailSettings
    {
        public void SendEmail(Email email)
        {
            var Client = new SmtpClient("smtp.gmail.com", 587);

            Client.EnableSsl = true;

            Client.Credentials = new NetworkCredential("salmakamal111222@gmail.com" , "5038471196604214");

            Client.Send("salmakamal111222@gmail.com", email.To, email.Subject, email.Body);

        }
    }
}
