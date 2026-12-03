using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Mini_Banking_Managemenet_System
{

    interface IUserRepository
    {
        bool ValidateLogin(string username, string password, string role);
        DataTable GetCustomerLoginDetails(string username, string password);
    }

    class UserRepository : IUserRepository
    {
        private readonly // Adding 'Initial Catalog' helps SQL identify the database without trying to re-attach it every time
string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\BankDB.mdf;Initial Catalog=MiniBankDB;Integrated Security=True;Connect Timeout=30";

        public bool ValidateLogin(string username, string password, string role)
        {
            string query;

            if (role == "Admin")
            {
                query = "SELECT COUNT(*) FROM Admins WHERE Username=@u AND PasswordHash=@p";
            }
            else
            {
                query = "SELECT COUNT(*) FROM Customers WHERE Username=@u AND PasswordHash=@p";
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                return count == 1;
            }
        }

        public DataTable GetCustomerLoginDetails(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // We JOIN Customers and Accounts to get everything in one trip
                string sql = @"SELECT a.AccountId, a.AccountType 
                       FROM Customers c 
                       JOIN Accounts a ON c.CustomerId = a.CustomerId 
                       WHERE c.Username = @u AND c.PasswordHash = @p AND a.IsActive = 1";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt; // Returns the specific account info
            }
        }





    }
}    


