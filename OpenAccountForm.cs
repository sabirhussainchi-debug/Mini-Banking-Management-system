using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_Banking_Managemenet_System
{
    public partial class OpenAccountForm : Form
    {
        public OpenAccountForm()
        {
            InitializeComponent();
        }

        private void lblAccType_Click(object sender, EventArgs e)
        {

        }

        private void btnOpenAccount_Click(object sender, EventArgs e)
        {
            AdminController ctrl = new AdminController();

            // Send all text directly to the controller for validation
            string result = ctrl.OpenNewAccount(txtCustId.Text, cmbAccType.Text, txtInitialDeposit.Text);

            if (result == "Success")
            {
                MessageBox.Show("Account Opened Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                // Show the specific error message returned by the controller
                MessageBox.Show(result, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
