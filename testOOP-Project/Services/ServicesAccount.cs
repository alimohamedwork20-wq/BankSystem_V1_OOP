using System;
using System.Collections.Generic;
using System.Text;
using testOOP_Project.Models;
using testOOP_Project.Persistence;

namespace testOOP_Project.Services
{
    public class ServicesAccount
    {
        public Account LogIn(BankManager bank) // شلنا currentAcc من البراميترز
        {
            Console.WriteLine(">> Login Screen <<");
            Console.Write("Enter Name: ");
            string nameL = Console.ReadLine();
            Console.Write("Enter Code: ");

            if (int.TryParse(Console.ReadLine(), out int idL))
            {
                var acc = bank.Login(nameL, idL);
                if (acc != null)
                {
                    Console.Clear();
                    Console.WriteLine("Welcome " + acc.Name);
                    return acc; // بنرجع الحساب اللي لقيناه
                }
                else Console.WriteLine("User not found!");
            }
            else Console.WriteLine("Invalid ID format!");

            return null; // فشل اللوجين
        }
        public bool SignIn(BankManager bank,string nameS,string emailS,int codeS)
        {

                Console.Write("Initial Balance: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal balance))
                {
                    if (bank.IsIdUnique(codeS))
                    {
                        if (bank.IsEmailUnique(emailS))
                        {

                            using (var db = new appDBContext())
                            {

                                // 1. بنعمل Object جديد من النوع Account ونملاه بالبيانات
                                var newAcc = new Account(nameS, balance, emailS, codeS);

                                // 2. بنضيف الـ Object للجدول
                                db.Accounts.Add(newAcc);

                                // 3. بنحفظ التغييرات في SQL Server فعلياً
                                db.SaveChanges();
                            Console.Clear();
                            return true;
                            }   
                        }else { Console.WriteLine("Email already exists!"); }
                    }else Console.WriteLine("ID already exists!");
                }else { Console.WriteLine("please enter your balance"); }
            return false;
        }
    }
}
