using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Banking_Managemenet_System
{
    

    public interface ITransactionStrategy
    {
        decimal Execute(decimal currentBalance, decimal amount, bool isDeposit);
    }

    public class SavingsStrategy : ITransactionStrategy
    {
        public decimal Execute(decimal currentBalance, decimal amount, bool isDeposit)
        {
            if (isDeposit) return currentBalance + amount;
            if (amount > currentBalance) throw new Exception("Insufficient Funds in Savings.");
            return currentBalance - amount;
        }
    }

    public class BasicStrategy : ITransactionStrategy
    {
        public decimal Execute(decimal currentBalance, decimal amount, bool isDeposit)
        {
            if (isDeposit) return currentBalance + amount;
            if (amount > 500) throw new Exception("Basic Account withdrawal limit is 500.");
            if (amount > currentBalance) throw new Exception("Insufficient Funds.");
            return currentBalance - amount;
        }
    }
}
