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
    public partial class TransferForm : Form
    {
        private int _senderAccId;
        private string _senderType;
        private CustomerController _customerCtrl = new CustomerController();
        public TransferForm(int accId, string type)
        {
            InitializeComponent();
            this._senderAccId = accId;
            this._senderType = type;

            lblFromAccount.Text = $"Transferring from Account: {_senderAccId}";
        }
        private void TransferForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtToAccountId.Text, out int receiverId) &&
            decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                // The Controller uses a SQL Transaction to ensure Atomicity
                string result = _customerCtrl.Transfer(_senderAccId, receiverId, amount);

                MessageBox.Show(result);

                if (result == "Transfer Success")
                {
                    this.Close(); // Return to dashboard
                }
            }
            else
            {
                MessageBox.Show("Please enter valid Account ID and Amount.");
            }
        }
    }
}
