using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Banking_Managemenet_System
{
    public class CustomerController
    {
        private CustomerRepository _repo = new CustomerRepository();

        public string ProcessTransaction(int accId, string type, decimal amount, bool isDeposit)
        {
            // 1. Get current balance from repo
            decimal currentBalance = _repo.GetBalance(accId);

            // 2. Use Strategy Pattern to calculate the new balance
            IAccount account = AccountFactory.GetAccount(type);
            decimal newBalance;

            try
            {
                newBalance = account.TransactionStrategy.Execute(currentBalance, amount, isDeposit);
            }
            catch (Exception ex)
            {
                return ex.Message; // Handles "Insufficient Funds" or "Limit Exceeded"
            }

            // 3. CALL THE REPO TO UPDATE BALANCE AND LOG
            string logType = isDeposit ? "Deposit" : "Withdrawal";

            // We pass: ID, the New Total, the Amount of this transaction, and the Label
            bool success = _repo.UpdateBalance(accId, newBalance, amount, logType);

            return success ? "Success" : "Database error during logging.";
        }

        public string Transfer(int fromId, int toId, decimal amount)
        {
            if (_repo.GetBalance(fromId) < amount) return "Insufficient funds.";
            return _repo.ExecuteTransfer(fromId, toId, amount) ? "Transfer Success" : "Transfer Failed";


        }

        public decimal GetBalance(int accId)
        {
            //Simply delegates the data fetch to the Repository
            return _repo.GetBalance(accId);
        }

        public DataTable GetHistory(int accId)
        {
            // Simply calling the repository to fetch the table
            return _repo.GetTransactionHistory(accId);
        }
    }
}