using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mini_Banking_Management_System;

namespace Mini_Banking_Managemenet_System
{
    public class AdminController
    {
        private AdminRepository _repo = new AdminRepository();

        // Register Customer logic remains clean
        public int RegisterNewCustomer(string u, string p, string n) => _repo.SaveCustomer(u, p, n);

        // Updated OpenNewAccount with Validation Logic
        public string OpenNewAccount(string custIdText, string type, string depositText)
        {
            // 1. Validation: Is the ID a valid number?
            if (!int.TryParse(custIdText, out int custId))
                return "Error: Customer ID must be a numeric value.";

            // 2. Validation: Is the deposit a valid decimal?
            if (!decimal.TryParse(depositText, out decimal deposit))
                return "Error: Invalid deposit amount format.";

            // 3. Validation: Does this Customer ID actually exist in the DB?
            if (!_repo.CustomerExists(custId))
                return $"Error: Customer ID {custId} was not found in the system.";

            if (_repo.HasAccountType(custId, type))
            {
                return $"Error: Customer {custId} already has a {type} account.";
            }

            try
            {
                // 4. FACTORY PATTERN: Still used here to get the logic (Interest rates, etc.)
                // The Controller asks the Factory for an IAccount instance
                var acc = AccountFactory.GetAccount(type);

                // 5. DATA PERSISTENCE: Save the account to the repository
                bool success = _repo.SaveAccount(custId, acc.AccountType, deposit);

                return success ? "Success" : "Error: Database failed to save the account.";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message; // Catches Factory errors if type is invalid
            }
        }

        public DataTable GetAccounts() => _repo.GetAllAccounts();


        public string CloseAccount(string accIdText)
        {
            if (!int.TryParse(accIdText, out int accId))
                return "Invalid Account ID format.";

            // Logic: Deactivate the account via Repository
            bool success = _repo.UpdateAccountStatus(accId, false);

            return success ? "Success" : "Account ID not found.";
        }

        public string ChangeAccountType(string accIdText, string typeSelection)
        {
            // 1. Validation: Is the ID a number?
            if (!int.TryParse(accIdText, out int accId))
                return "Error: Account ID must be a number.";

            try
            {
                // 2. Factory Usage: Validate that this is a recognized account type
                // This ensures the update follows our Business Rules
                var testAccount = AccountFactory.GetAccount(typeSelection);

                // 3. Database Update: If Factory succeeds, update the DB
                bool success = _repo.UpdateAccountType(accId, testAccount.AccountType);

                return success ? "Success" : "Error: Account ID not found.";
            }
            catch (Exception)
            {
                return "Error: Invalid Account Type selected.";
            }
        }

    }
}


