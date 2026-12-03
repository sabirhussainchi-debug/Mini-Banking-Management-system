using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Mini_Banking_Management_System
{
    public class AdminRepository
    {
        private string _conn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\BankDB.mdf;Initial Catalog=MiniBankDB;Integrated Security=True;";

        public int SaveCustomer(string user, string pass, string name)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                // SCOPE_IDENTITY() returns the newly created ID
                string sql = "INSERT INTO Customers (Username, PasswordHash, FullName, CreatedAt) VALUES (@u, @p, @f, GETDATE()); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", user);
                cmd.Parameters.AddWithValue("@p", pass);
                cmd.Parameters.AddWithValue("@f", name);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool SaveAccount(int custId, string type, decimal balance)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                string sql = "INSERT INTO Accounts (CustomerId, AccountType, Balance, IsActive) VALUES (@cid, @t, @b, 1)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@cid", custId);
                cmd.Parameters.AddWithValue("@t", type);
                cmd.Parameters.AddWithValue("@b", balance);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable GetAllAccounts()
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                string sql = @"SELECT a.AccountId, c.FullName, a.AccountType, a.IsActive 
                       FROM Accounts a
                       INNER JOIN Customers c ON a.CustomerId = c.CustomerId";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public bool CustomerExists(int custId)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                string sql = "SELECT COUNT(*) FROM Customers WHERE CustomerId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", custId);
                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0; // Returns true if ID is found
            }
        }

        public bool HasAccountType(int custId, string type)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                string sql = "SELECT COUNT(*) FROM Accounts WHERE CustomerId = @id AND AccountType = @type";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", custId);
                cmd.Parameters.AddWithValue("@type", type);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0; // True if they already have this type
            }
        }

        public bool UpdateAccountStatus(int accId, bool isActive)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                // We update the status instead of deleting the record
                string sql = "UPDATE Accounts SET IsActive = @status WHERE AccountId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", isActive ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", accId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeactivateAccount(int accId)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                // This is a "Soft Delete" - we flip the IsActive bit to 0
                string sql = "UPDATE Accounts SET IsActive = 0 WHERE AccountId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", accId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateAccountType(int accId, string newType)
        {
            using (SqlConnection conn = new SqlConnection(_conn))
            {
                // Standard SQL UPDATE for specific record
                string sql = "UPDATE Accounts SET AccountType = @type WHERE AccountId = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@type", newType);
                cmd.Parameters.AddWithValue("@id", accId);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}