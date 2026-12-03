namespace Mini_Banking_Managemenet_System
{
    partial class OpenAccountForm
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
            lblCustId = new Label();
            txtCustId = new TextBox();
            cmbAccType = new ComboBox();
            btnOpenAccount = new Button();
            lblAccType = new Label();
            lblDeposit = new Label();
            txtInitialDeposit = new TextBox();
            SuspendLayout();
            // 
            // lblCustId
            // 
            lblCustId.AutoSize = true;
            lblCustId.Location = new Point(64, 82);
            lblCustId.Name = "lblCustId";
            lblCustId.Size = new Size(70, 15);
            lblCustId.TabIndex = 0;
            lblCustId.Text = "CustomerID";
            // 
            // txtCustId
            // 
            txtCustId.Location = new Point(167, 74);
            txtCustId.Name = "txtCustId";
            txtCustId.Size = new Size(100, 23);
            txtCustId.TabIndex = 1;
            // 
            // cmbAccType
            // 
            cmbAccType.FormattingEnabled = true;
            cmbAccType.Items.AddRange(new object[] { "Basic", "Savings" });
            cmbAccType.Location = new Point(167, 124);
            cmbAccType.Name = "cmbAccType";
            cmbAccType.Size = new Size(121, 23);
            cmbAccType.TabIndex = 2;
            // 
            // btnOpenAccount
            // 
            btnOpenAccount.Location = new Point(85, 230);
            btnOpenAccount.Name = "btnOpenAccount";
            btnOpenAccount.Size = new Size(75, 23);
            btnOpenAccount.TabIndex = 3;
            btnOpenAccount.Text = "Submit";
            btnOpenAccount.UseVisualStyleBackColor = true;
            btnOpenAccount.Click += btnOpenAccount_Click;
            // 
            // lblAccType
            // 
            lblAccType.AutoSize = true;
            lblAccType.Location = new Point(64, 124);
            lblAccType.Name = "lblAccType";
            lblAccType.Size = new Size(80, 15);
            lblAccType.TabIndex = 0;
            lblAccType.Text = "Account Type";
            lblAccType.Click += lblAccType_Click;
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = true;
            lblDeposit.Location = new Point(64, 169);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(83, 15);
            lblDeposit.TabIndex = 0;
            lblDeposit.Text = "Intitial Deposit";
            lblDeposit.Click += lblAccType_Click;
            // 
            // txtInitialDeposit
            // 
            txtInitialDeposit.Location = new Point(167, 169);
            txtInitialDeposit.Name = "txtInitialDeposit";
            txtInitialDeposit.Size = new Size(100, 23);
            txtInitialDeposit.TabIndex = 1;
            // 
            // OpenAccountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOpenAccount);
            Controls.Add(cmbAccType);
            Controls.Add(txtInitialDeposit);
            Controls.Add(txtCustId);
            Controls.Add(lblDeposit);
            Controls.Add(lblAccType);
            Controls.Add(lblCustId);
            Name = "OpenAccountForm";
            Text = "OpenAccountForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustId;
        private TextBox txtCustId;
        private ComboBox cmbAccType;
        private Button btnOpenAccount;
        private Label lblAccType;
        private Label lblDeposit;
        private TextBox txtInitialDeposit;
    }
}