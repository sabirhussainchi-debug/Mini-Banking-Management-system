using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Mini_Banking_Managemenet_System
{
    public partial class CreateCustomerForm : Form
    {
        public CreateCustomerForm()
        {
            InitializeComponent();
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Click(object sender, EventArgs e)
        {
            AdminController ctrl = new AdminController();
            int newId = ctrl.RegisterNewCustomer(txtUserName.Text, txtPassword.Text, txtFullName.Text);

            if (newId > 0)
            {
                MessageBox.Show($"Customer Created! System Assigned ID: {newId}", "Success");
                this.Close(); // Close the form and return to the dashboard
            }
        }
    }
}
