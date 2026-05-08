using System;
using System.Collections.Generic;
using System.Text;
using testOOP_Project.Models;

namespace testOOP_Project.Interfaces
{
    public interface IDataStorage
    {
        void SaveData(List<Account> accounts);
        List<Account> LoadData();

    }
}
