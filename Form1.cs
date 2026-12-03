namespace Mini_Banking_Managemenet_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new LoginForm("Admin").Show();

        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            new LoginForm("Customer").Show();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
