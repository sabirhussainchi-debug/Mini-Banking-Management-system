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
    public partial class AdminDashboardForm : Form
    {
        private AdminController _adminCtrl = new AdminController();
        private int selectedAccountId = -1;
        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateCustomer_Click(object sender, EventArgs e)
        {
            CreateCustomerForm customerForm = new CreateCustomerForm();
            customerForm.ShowDialog(); // ShowDialog freezes the dashboard until this is closed
        }

        private void btnOpenAccount_Click(object sender, EventArgs e)
        {
            OpenAccountForm accountForm = new OpenAccountForm();
            accountForm.ShowDialog(); // ShowDialog freezes the dashboard until this is closed
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            AdminController ctrl = new AdminController();
            dataGridView1.DataSource = ctrl.GetAccounts();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnNavCloseAccount_Click(object sender, EventArgs e)
        {
            CloseAccountForm closeForm = new CloseAccountForm();
            closeForm.ShowDialog(); // dashboard waits here until form closes

            // Once they return, refresh the grid to show the 'IsActive' status change
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            // Use the controller instance to update the DataGridView
            dataGridView1.DataSource = _adminCtrl.GetAccounts();
        }

        private void btnNavUpdateType_Click(object sender, EventArgs e)
        {
            UpdateAccountTypeForm editForm = new UpdateAccountTypeForm();
            editForm.ShowDialog();

            // Refresh the grid so the Admin sees the new "AccountType" immediately
            RefreshGrid();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           this.Hide();
        }
    }
}
