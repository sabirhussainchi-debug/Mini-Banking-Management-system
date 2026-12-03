using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Banking_Managemenet_System
{

    public interface IAccount
    {
        string AccountType { get; }
        ITransactionStrategy TransactionStrategy { get; }
    }

    public class SavingsAccount : IAccount
    {
        public string AccountType => "Savings";
        public ITransactionStrategy TransactionStrategy => new SavingsStrategy();
    }

    public class BasicAccount : IAccount
    {
        public string AccountType => "Basic";
        public ITransactionStrategy TransactionStrategy => new BasicStrategy();
    }
}

