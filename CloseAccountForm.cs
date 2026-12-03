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
    public partial class CloseAccountForm : Form
    {
        public CloseAccountForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            AdminController ctrl = new AdminController();
            string result = ctrl.CloseAccount(txtAccId.Text);

            if (result == "Success")
            {
                MessageBox.Show("Account successfully deactivated.", "Status Updated");
                this.Close(); // Close this form to return to dashboard
            }
            else
            {
                MessageBox.Show(result, "Entry Error");
            }
        }
    }
}
