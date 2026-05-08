using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using testOOP_Project.Interfaces;
using testOOP_Project.Models;
using testOOP_Project.Persistence;
namespace testOOP_Project.Services
{
    public class BankManager
    {
        private IDataStorage _storage;

        public Account Login(string name, int id)
        {
            using (var db = new appDBContext())
            {
                // هنا الـ EF بيبعت Query لـ SQL يقوله: هات اللي اسمه كذا والـ ID بتاعه كذا
                return db.Accounts.FirstOrDefault(u => u.Name == name && u.CodeUser == id);
            }
        }
        public bool IsIdUnique(int id)
        {
            using (var db = new appDBContext())
            {
                return !db.Accounts.Any(u => u.CodeUser == id);
            }
        }
        public bool IsEmailUnique(string email)
        {
            using (var db = new appDBContext())
            {
                return !db.Accounts.Any(u => u.Email == email);
            }
        }
        public void Deposit(int from, int to, decimal amount)
        {
            using (var db = new appDBContext())
            {
                var AccTo = db.Accounts.FirstOrDefault(u => u.CodeUser == to);
                var AccFrom = db.Accounts.FirstOrDefault(u => u.CodeUser == from);
                if (AccTo != null && AccFrom != null)
                {
                    if (AccFrom.Balance >= amount)
                    {
                        AccTo.Deposit(amount);
                        AccFrom.Withdraw(amount);

                        // --- السطر السحري ---
                        db.SaveChanges();
                        // --------------------

                        Console.WriteLine("Success! Your New Balance: " + AccFrom.Balance);
                        EmailService emailService = new EmailService();
                        emailService.SendNotification(from, "Withdraw", amount); // إشعار للمرسل (رصيدك نقص)
                        emailService.SendNotification(to, "Deposit", amount);    // إشعار للمستلم (جيلك فلوس)
                    }
                    else Console.WriteLine("Insufficient balance!");
                }
                else Console.WriteLine("Account not found!");
            }
    
        }
        public void Withdraw(int from, decimal amount)
        {
            using (var db = new appDBContext())
            {
                var Acc = db.Accounts.FirstOrDefault(u => u.CodeUser == from);
                if (Acc != null)
                {
                    if (Acc.Balance >= amount)
                    {
                        Acc.Withdraw(amount);

                        // --- السطر السحري ---
                        db.SaveChanges();
                        // --------------------

                        Console.WriteLine("Success! Your Balance is: " + Acc.Balance);
                        EmailService emailService = new EmailService();
                        emailService.SendNotification(from, "Withdraw",amount);
                    }
                    else Console.WriteLine("Insufficient balance!");
                }
            }
        }
        public void ViewTheAccount(int id){
            using(var db = new appDBContext())
            {
                var Acc = db.Accounts.FirstOrDefault(u => u.CodeUser == id);
                if (Acc != null) { Console.WriteLine("Your Balance is: $" + Acc.Balance); }
            }

        }


    }
}
