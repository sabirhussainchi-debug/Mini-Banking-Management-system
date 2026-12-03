using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Mini_Banking_Managemenet_System
{
    internal class CustomerRepository
    {

        private string _conn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\BankDB.mdf;Integrated Security=True;";

        public decimal GetBalance(int accId)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                string sql = "SELECT Balance FROM Accounts WHERE AccountId = @id AND IsActive = 1";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", accId);
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public bool UpdateBalance(int accId, decimal newBalance, decimal transAmount, string type)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // STEP 1: Update the balance in Accounts table
                    string sqlUpdate = "UPDATE Accounts SET Balance = @b WHERE AccountId = @id";
                    SqlCommand cmd1 = new SqlCommand(sqlUpdate, conn, trans);
                    cmd1.Parameters.AddWithValue("@b", newBalance);
                    cmd1.Parameters.AddWithValue("@id", accId);
                    cmd1.ExecuteNonQuery();

                    // STEP 2: Log the transaction in Transactions table
                    // RelatedAccountId is NULL for deposits/withdrawals
                    string sqlLog = "INSERT INTO Transactions (AccountId, TransactionType, Amount, TransactionDate, RelatedAccountId) " +
                                    "VALUES (@accId, @type, @amt, GETDATE(), NULL)";
                    SqlCommand cmd2 = new SqlCommand(sqlLog, conn, trans);
                    cmd2.Parameters.AddWithValue("@accId", accId);
                    cmd2.Parameters.AddWithValue("@type", type);
                    cmd2.Parameters.AddWithValue("@amt", transAmount);
                    cmd2.ExecuteNonQuery();

                    trans.Commit(); // Save both changes
                    return true;
                }
                catch
                {
                    trans.Rollback(); // Undo everything if the log fails
                    return false;
                }
            }
        }

        public bool ExecuteTransfer(int fromId, int toId, decimal amount)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // STEP 1: Subtract from Sender
                    string sqlSub = "UPDATE Accounts SET Balance = Balance - @amt WHERE AccountId = @fid";
                    SqlCommand cmd1 = new SqlCommand(sqlSub, conn, trans);
                    cmd1.Parameters.AddWithValue("@amt", amount);
                    cmd1.Parameters.AddWithValue("@fid", fromId);
                    cmd1.ExecuteNonQuery();

                    // STEP 2: Add to Receiver (The "+" is critical here!)
                    string sqlAdd = "UPDATE Accounts SET Balance = Balance + @amt WHERE AccountId = @tid";
                    SqlCommand cmd2 = new SqlCommand(sqlAdd, conn, trans);
                    cmd2.Parameters.AddWithValue("@amt", amount);
                    cmd2.Parameters.AddWithValue("@tid", toId);

                    int rowsAffected = cmd2.ExecuteNonQuery();

                    // If the receiver account doesn't exist, rowsAffected will be 0
                    if (rowsAffected == 0)
                    {
                        trans.Rollback();
                        return false;
                    }

                    // 1. Log for Sender (Money Sent)
                    string logSender = "INSERT INTO Transactions (AccountId, TransactionType, Amount, RelatedAccountId) " +
                                       "VALUES (@sid, 'Transfer Sent', @amt, @rid)";
                    SqlCommand cmdLog1 = new SqlCommand(logSender, conn, trans);
                    cmdLog1.Parameters.AddWithValue("@sid", fromId);
                    cmdLog1.Parameters.AddWithValue("@rid", toId);
                    cmdLog1.Parameters.AddWithValue("@amt", amount);
                    cmdLog1.ExecuteNonQuery();

                    // 2. Log for Receiver (Money Received)
                    string logReceiver = "INSERT INTO Transactions (AccountId, TransactionType, Amount, RelatedAccountId) " +
                                         "VALUES (@rid, 'Transfer Received', @amt, @sid)";
                    SqlCommand cmdLog2 = new SqlCommand(logReceiver, conn, trans);
                    cmdLog2.Parameters.AddWithValue("@rid", toId);
                    cmdLog2.Parameters.AddWithValue("@sid", fromId);
                    cmdLog2.Parameters.AddWithValue("@amt", amount);
                    cmdLog2.ExecuteNonQuery();

                    trans.Commit(); // Only save if BOTH steps worked
                    return true;
                }
                catch
                {
                    trans.Rollback(); // If anything fails, revert the subtraction
                    return false;
                }
            }
        }


        public DataTable GetTransactionHistory(int currentAccId)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                // SQL JOIN to fetch FullName for both the primary account and the related account
                string sql = @"
            SELECT t.TransactionDate, t.TransactionType, t.Amount, c1.FullName AS MyName, ISNULL(c2.FullName, 'N/A') AS RelatedParty
            FROM Transactions t
            JOIN Accounts a1 ON t.AccountId = a1.AccountId
            JOIN Customers c1 ON a1.CustomerId = c1.CustomerId
            LEFT JOIN Accounts a2 ON t.RelatedAccountId = a2.AccountId
            LEFT JOIN Customers c2 ON a2.CustomerId = c2.CustomerId
            WHERE t.AccountId = @id
            ORDER BY t.TransactionDate DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", currentAccId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
