using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Banking_Managemenet_System
{
   public static class AccountFactory
    {
        public static IAccount GetAccount(string type)
        {
            return type switch
            {
                "Savings" => new SavingsAccount(),
                "Basic" => new BasicAccount(),
                _ => throw new System.ArgumentException("Invalid Account Type")
            };
        }
    }
}
