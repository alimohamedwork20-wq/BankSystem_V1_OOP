using System;
using System.Collections.Generic;
using ClassLibrary1;
using Microsoft.Data.SqlClient;
using testOOP_Project.Interfaces;
using testOOP_Project.Models;
using testOOP_Project.Persistence;
using testOOP_Project.Services;
namespace testOOP_Project
{
    public enum AccountAction { Login = 1, SignIn, Exit }
    public enum AccountTransform { MoneyTransfer = 1, WithdrawMoney, ViewTheAccount, Logout, Exit }

    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new appDBContext())
            {
                // السطر ده بيتأكد إن ملف الداتابيز موجود والجداول معمولة
                db.Database.EnsureCreated();
            }


            List<Account> account = new List<Account>();
            ServicesAccount servAcc = new ServicesAccount();
            IDataStorage storage = new SqlStorage();
            BankManager bank = new BankManager();
            Account currentAcc = null;
            bool state = false;
            int stateID = 0; 



            while (true)
            {
                // المرحلة الأولى: تسجيل الدخول أو إنشاء حساب
                while (!state)
                {
                    Console.WriteLine("1) Login \n2) SignIn\n3) Exit");
                    Console.Write("Choose an option: ");

                    if (int.TryParse(Console.ReadLine(), out int input))
                    {
                        AccountAction userChoice = (AccountAction)input;
                        switch (userChoice)
                        {
                            case AccountAction.Login:
                                // بنخزن النتيجة في الـ currentAcc اللي بره
                                currentAcc = servAcc.LogIn(bank);

                                if (currentAcc != null)
                                {
                                    state = true;
                                    // تأكد إن الخاصية اسمها Id مش CodeUser (على حسب كلاس Account بتاعك)
                                    stateID = currentAcc.Id;
                                    Console.Clear();
                                }
                                break;

                            case AccountAction.SignIn:
                                Console.WriteLine(">> SignIn Screen <<");
                                Console.Write("Name: ");
                                string nameS = Console.ReadLine();
                                Console.Write("Email: ");
                                string emailS = Console.ReadLine();
                                Console.Write("Your Code: ");
                                try
                                {
                                    int codeS = Convert.ToInt32(Console.ReadLine());
                                    if (servAcc.SignIn(bank, nameS, emailS, codeS))
                                    {
                                        state = true;
                                        stateID = codeS;

                                        // البحث عن الحساب الجديد لتعيينه كـ الحساب الحالي
                                        currentAcc = bank.Login(nameS, codeS);
                                    }

                                }
                                catch(Exception err)
                                {
                                    Console.WriteLine(err.InnerException?.Message ?? err.Message);
                                }

                                break;

                            case AccountAction.Exit:
                                Environment.Exit(0);
                                break;
                        }
                    }
                    else {

                        Console.WriteLine("Please enter a number!");
                        Console.Clear();
                    };
                }

                // المرحلة الثانية: شاشة العمليات البنكية
                while (state)
                {
                    Console.WriteLine("\n--- Screen Bank ---");
                    Console.WriteLine("1) Money transfer\n2) Withdraw money\n3) View balance\n4) Logout\n5) Exit");
                    Console.Write("Action: ");

                    if (int.TryParse(Console.ReadLine(), out int input))
                    {
                        AccountTransform userChoice = (AccountTransform)input;
                        switch (userChoice)
                        {
                            case AccountTransform.MoneyTransfer:
                                Console.Write("Receiver Code: ");
                                if (int.TryParse(Console.ReadLine(), out int toId))
                                {
                                    Console.Write("Amount: ");
                                    if (decimal.TryParse(Console.ReadLine(), out decimal amt))
                                        bank.Deposit(stateID, toId, amt);
                                }
                                break;

                            case AccountTransform.WithdrawMoney:
                                Console.Write("Amount: ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal wAmt))
                                    bank.Withdraw(stateID, wAmt);
                                     ;
                                break;

                            case AccountTransform.ViewTheAccount:
                                bank.ViewTheAccount(stateID);
                                break;

                            case AccountTransform.Logout:
                                state = false;
                                currentAcc = null;
                                stateID = 0;
                                Console.Clear();
                                break;

                            case AccountTransform.Exit:
                                Environment.Exit(0);
                                break;
                        }
                    }
                }
            }
        }
    }
}