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
    public partial class WithdrawForm : Form
    {
        private int _accId;
        private string _accType;
        private CustomerController _ctrl = new CustomerController();
        public WithdrawForm(int id, string type)
        {
            InitializeComponent();
            _accId = id;
            _accType = type;
        }

        private void btnConfirmWithdraw_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                // ProcessTransaction uses the Strategy Pattern internally
                string result = _ctrl.ProcessTransaction(_accId, _accType, amount, false);
                MessageBox.Show(result);
                if (result == "Success") this.Close();
            }
        }

        private void WithdrawForm_Load(object sender, EventArgs e)
        {

        }
    }
}
