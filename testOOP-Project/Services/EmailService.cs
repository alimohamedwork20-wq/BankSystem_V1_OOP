using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Linq;
using testOOP_Project;
using testOOP_Project.Persistence;

namespace testOOP_Project.Services
{
    internal class EmailService
    {
        private readonly string _senderEmail = "jejdjkr1646929@gmail.com";
        private readonly string _appPassword = "qyeovtxcoswsrjza";

        public void SendNotification(int codeUser, string type, decimal amount)
        {
            using (var db = new appDBContext())
            {
                var account = db.Accounts.FirstOrDefault(u => u.CodeUser == codeUser);
                if (account == null) return;

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Bank System", _senderEmail));
                message.To.Add(new MailboxAddress(account.Name, account.Email));
                message.Subject = "Bank Account Activity";

                string actionText = (type == "Withdraw") ? "Withdrawal processed" : "Deposit received";
                string color = (type == "Withdraw") ? "#e74c3c" : "#27ae60";

                message.Body = new TextPart("html")
                {
                    Text = $@"<div style='font-family:Arial; border:1px solid #ddd; padding:20px; border-radius:10px;'>
                                <h2>Hello {account.Name},</h2>
                                <p>{actionText}:</p>
                                <h1 style='color:{color};'>${amount}</h1>
                                <p style='font-size:12px; color:gray;'>Date: {DateTime.Now}</p>
                              </div>"
                };

                using (var client = new SmtpClient())
                {
                    try
                    {
                        client.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                        client.Authenticate(_senderEmail, _appPassword);
                        client.Send(message);
                        client.Disconnect(true);
                    }
                    catch (Exception ex) { Console.WriteLine("Email Error: " + ex.Message); }
                }
            }
        }
    }
}