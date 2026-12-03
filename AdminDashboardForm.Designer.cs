namespace Mini_Banking_Managemenet_System
{
    partial class AdminDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCreateCustomer = new Button();
            button2 = new Button();
            label1 = new Label();
            dgvAccounts = new DataGridView();
            btnOpenAccount = new Button();
            dataGridView1 = new DataGridView();
            btnRefresh = new Button();
            btnNavCloseAccount = new Button();
            btnNavUpdateType = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // btnCreateCustomer
            // 
            btnCreateCustomer.Location = new Point(48, 262);
            btnCreateCustomer.Name = "btnCreateCustomer";
            btnCreateCustomer.Size = new Size(131, 23);
            btnCreateCustomer.TabIndex = 0;
            btnCreateCustomer.Text = "Create New Customer";
            btnCreateCustomer.UseVisualStyleBackColor = true;
            btnCreateCustomer.Click += btnCreateCustomer_Click;
            // 
            // button2
            // 
            button2.Location = new Point(48, 301);
            button2.Name = "button2";
            button2.Size = new Size(131, 23);
            button2.TabIndex = 0;
            button2.Text = "Open Account";
            button2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(543, 47);
            label1.Name = "label1";
            label1.Size = new Size(167, 22);
            label1.TabIndex = 1;
            label1.Text = "All Active Accounts";
            // 
            // dgvAccounts
            // 
            dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccounts.Location = new Point(512, 72);
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.Size = new Size(240, 280);
            dgvAccounts.TabIndex = 2;
            // 
            // btnOpenAccount
            // 
            btnOpenAccount.Location = new Point(48, 301);
            btnOpenAccount.Name = "btnOpenAccount";
            btnOpenAccount.Size = new Size(131, 23);
            btnOpenAccount.TabIndex = 0;
            btnOpenAccount.Text = "Open Account";
            btnOpenAccount.UseVisualStyleBackColor = true;
            btnOpenAccount.Click += btnOpenAccount_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(429, 72);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(359, 280);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellClick;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(568, 385);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(131, 23);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnNavCloseAccount
            // 
            btnNavCloseAccount.Location = new Point(48, 346);
            btnNavCloseAccount.Name = "btnNavCloseAccount";
            btnNavCloseAccount.Size = new Size(131, 23);
            btnNavCloseAccount.TabIndex = 3;
            btnNavCloseAccount.Text = "Close Account";
            btnNavCloseAccount.UseVisualStyleBackColor = true;
            btnNavCloseAccount.Click += btnNavCloseAccount_Click;
            // 
            // btnNavUpdateType
            // 
            btnNavUpdateType.Location = new Point(48, 385);
            btnNavUpdateType.Name = "btnNavUpdateType";
            btnNavUpdateType.Size = new Size(131, 23);
            btnNavUpdateType.TabIndex = 4;
            btnNavUpdateType.Text = "Edit Account";
            btnNavUpdateType.UseVisualStyleBackColor = true;
            btnNavUpdateType.Click += btnNavUpdateType_Click;
            // 
            // button1
            // 
            button1.Location = new Point(48, 415);
            button1.Name = "button1";
            button1.Size = new Size(131, 23);
            button1.TabIndex = 5;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // AdminDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btnNavUpdateType);
            Controls.Add(btnNavCloseAccount);
            Controls.Add(dataGridView1);
            Controls.Add(dgvAccounts);
            Controls.Add(label1);
            Controls.Add(btnRefresh);
            Controls.Add(btnOpenAccount);
            Controls.Add(button2);
            Controls.Add(btnCreateCustomer);
            Name = "AdminDashboardForm";
            Text = "AdminDashboardForm";
            Load += AdminDashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreateCustomer;
        private Button button2;
        private Label label1;
        private DataGridView dgvAccounts;
        private Button btnOpenAccount;
        private DataGridView dataGridView1;
        private Button btnRefresh;
        private Button btnNavCloseAccount;
        private Button btnNavUpdateType;
        private Button button1;
    }
}