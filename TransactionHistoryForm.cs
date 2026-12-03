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
    public partial class TransactionHistoryForm : Form
    {
        private int _currentAccountId;
        private CustomerController _customerCtrl = new CustomerController();
        public TransactionHistoryForm(int accId)
        {
            InitializeComponent();
            this._currentAccountId = accId;
            LoadGrid();

        }

        private void LoadGrid()
        {
            // 1. Fetch data from controller
            DataTable historyData = _customerCtrl.GetHistory(_currentAccountId);

            // 2. Bind to DataGridView (assumes name is dgvHistory)
            dgvHistory.DataSource = historyData;

            // 3. Simple Formatting
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
        }
        private void dgvHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
