using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using testOOP_Project.Models;

namespace testOOP_Project.Persistence
{
    public class appDBContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // MyBank.db هو اسم الملف اللي هيظهر في فولدر المشروع وفيه كل بياناتك
            options.UseSqlite("Data Source=MyBank.db");
        }
        public DbSet<Account> Accounts { get; set; }
    }
}
