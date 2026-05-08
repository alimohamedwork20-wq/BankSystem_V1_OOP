using System;
using System.Collections.Generic;
using System.Text;

namespace testOOP_Project.Interfaces
{
    internal interface INotification
    {
        void SendNotification(int idUser,string type,decimal amount);
    }
}
