using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace testOOP_Project.Models
{
    public class Account
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        

        [Column("FullName")]
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public string Email { get; set; }
        public int CodeUser { get; set; }
        public Account(string name , decimal balance, string email, int codeUser  ) {
            Name = name;
            CodeUser = codeUser;
            Email = email;
            Balance = balance;
        }

        public Account() { }

        // دالة السحب: تطرح من الرصيد
        public virtual void Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
            }
        }

        // دالة الإيداع: تجمع على الرصيد
        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
        }
    }
}
