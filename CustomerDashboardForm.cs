using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_Banking_Managemenet_System
{
    public partial class CustomerDashboardForm : Form
    {
        private int _myAccId;
        private string _myType;
        private CustomerController _ctrl = new CustomerController();

        public CustomerDashboardForm(int accId, string type)
        {
            InitializeComponent();
            this._myAccId = accId;
            this._myType = type;
        }


        private void CustomerDashboardForm_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            WithdrawForm f = new WithdrawForm(_myAccId, _myType);
            f.ShowDialog();
        }

        private void btnTransferNav_Click(object sender, EventArgs e)
        {
            TransferForm f = new TransferForm(_myAccId, _myType);
            f.ShowDialog();
            // 2. Once the user closes the Transfer Form, refresh the dashboard
            RefreshDashboardBalance();

        }

        private void RefreshDashboardBalance()
        {
            // Use your controller to get the fresh data from SQL
            decimal newBalance = _ctrl.GetBalance(_myAccId);
            lblBalanceDisplay.Text = $"Current Balance: {newBalance:C}";
        }

        private void btnInquiry_Click(object sender, EventArgs e)
        {
            decimal balance = _ctrl.GetBalance(_myAccId);
            lblBalanceDisplay.Text = $"Current Balance: {balance:C}";
        }

        private void btnNavDeposit_Click(object sender, EventArgs e)
        {
            DepositForm deposit = new DepositForm(_myAccId, _myType);
            deposit.ShowDialog();

            // Auto-refresh the balance label after they close the deposit form
            btnInquiry_Click(null, null);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            TransactionHistoryForm historyForm = new TransactionHistoryForm(this._myAccId);
            historyForm.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
