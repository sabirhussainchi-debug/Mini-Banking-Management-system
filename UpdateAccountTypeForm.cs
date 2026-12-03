using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_Banking_Managemenet_System
{
    public partial class UpdateAccountTypeForm : Form
    {
        public UpdateAccountTypeForm()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            AdminController ctrl = new AdminController();

            // Pass the text values to the Controller for validation
            string result = ctrl.ChangeAccountType(txtAccId.Text, cmbNewType.Text);

            if (result == "Success")
            {
                MessageBox.Show("Account Type updated successfully via Factory Pattern.", "Confirmed");
                this.Close();
            }
            else
            {
                MessageBox.Show(result, "Logic Error");
            }
        }
    }
}
