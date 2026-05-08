using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using testOOP_Project.Interfaces;
using testOOP_Project.Models;
using testOOP_Project.Persistence;

namespace testOOP_Project.Services
{
    internal class SqlStorage : IDataStorage
    {
        public void SaveData(List<Account> accounts)
        {
            using (var db = new appDBContext())
            {
                foreach (var account in accounts)
                {
                    var existingAccount = db.Accounts.Find(account.Id);
                    if (existingAccount != null) {
                        // 1. لو الحساب موجود فعلاً، بنحدث قيمته الحالية بالقيم الجديدة
                        db.Entry(existingAccount).CurrentValues.SetValues(account);
                    }
                    else
                    {
                        // 2. لو الحساب مش موجود (حساب جديد)، بنضيفه
                        db.Accounts.Add(account);
                    }
                }
                // سطر واحد بيبعت كل الأوامر (Updates & Inserts) للداتابيز
                db.SaveChanges();
            }
        }
        public List<Account> LoadData()
        {
            using (var db = new appDBContext())
            {
                // AsNoTracking بتخلي الأداء أسرع بكتير لأننا بنقرأ داتا بس مش هنعدلها حالاً
                return db.Accounts.AsNoTracking().ToList();
            }
        }
    }
}
