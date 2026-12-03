using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Mini_Banking_Managemenet_System;


namespace Mini_Banking_Managemenet_System
{
    public partial class LoginForm : Form
    {
        string role;

        public LoginForm(string role)
        {
            InitializeComponent();
            this.role = role;
        }


        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AuthController controller = new AuthController(new UserRepository());

            // 1. Handle Admin Login
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                bool success = controller.Login(txtUser.Text, txtPass.Text, role);
                if (success)
                {
                    MessageBox.Show("Admin Login Successful!");
                    AdminDashboardForm adminForm = new AdminDashboardForm();
                    adminForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Admin Credentials");
                }
            }
            // 2. Handle Customer Login
            else
            {
                // Fetch specific data needed for the Strategy Pattern
                DataTable userData = controller.AuthenticateCustomer(txtUser.Text, txtPass.Text);

                if (userData != null && userData.Rows.Count > 0)
                {
                    // Extract the data to pass to the Dashboard
                    int accId = Convert.ToInt32(userData.Rows[0]["AccountId"]);
                    string accType = userData.Rows[0]["AccountType"].ToString();

                    MessageBox.Show("Customer Login Successful!");

                    // PASSING DATA: Resolves the CS7036 error
                    CustomerDashboardForm customerForm = new CustomerDashboardForm(accId, accType);
                    customerForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Customer Credentials or Account Inactive");
                }


            }










        }



    }
}


