using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_Banking_Managemenet_System
{
    public partial class DepositForm : Form
    {
        private int _accId;
        private string _accType;
        private CustomerController _ctrl = new CustomerController();
        public DepositForm(int id, string type)
        {
            InitializeComponent();
            _accId = id;
            _accType = type;
        }

        private void btnConfirmDeposit_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                // ProcessTransaction(id, type, amount, isDeposit: true)
                string result = _ctrl.ProcessTransaction(_accId, _accType, amount, true);

                MessageBox.Show(result);
                if (result == "Success") this.Close();
            }
        }
    }
}
