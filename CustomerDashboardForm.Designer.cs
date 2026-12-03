namespace Mini_Banking_Managemenet_System
{
    partial class CustomerDashboardForm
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
            btnTransferNav = new Button();
            btnWithdrawNav = new Button();
            btnInquiry = new Button();
            btnNavDeposit = new Button();
            lblBalanceDisplay = new Label();
            btnHistory = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // btnTransferNav
            // 
            btnTransferNav.Location = new Point(12, 227);
            btnTransferNav.Name = "btnTransferNav";
            btnTransferNav.Size = new Size(117, 23);
            btnTransferNav.TabIndex = 0;
            btnTransferNav.Text = "Money Transfer";
            btnTransferNav.UseVisualStyleBackColor = true;
            btnTransferNav.Click += btnTransferNav_Click;
            // 
            // btnWithdrawNav
            // 
            btnWithdrawNav.Location = new Point(148, 227);
            btnWithdrawNav.Name = "btnWithdrawNav";
            btnWithdrawNav.Size = new Size(113, 23);
            btnWithdrawNav.TabIndex = 0;
            btnWithdrawNav.Text = "Withdraw";
            btnWithdrawNav.UseVisualStyleBackColor = true;
            btnWithdrawNav.Click += button2_Click;
            // 
            // btnInquiry
            // 
            btnInquiry.Location = new Point(12, 274);
            btnInquiry.Name = "btnInquiry";
            btnInquiry.Size = new Size(117, 23);
            btnInquiry.TabIndex = 1;
            btnInquiry.Text = "Balance Inquiry";
            btnInquiry.UseVisualStyleBackColor = true;
            btnInquiry.Click += btnInquiry_Click;
            // 
            // btnNavDeposit
            // 
            btnNavDeposit.Location = new Point(148, 274);
            btnNavDeposit.Name = "btnNavDeposit";
            btnNavDeposit.Size = new Size(117, 23);
            btnNavDeposit.TabIndex = 1;
            btnNavDeposit.Text = "Deposit";
            btnNavDeposit.UseVisualStyleBackColor = true;
            btnNavDeposit.Click += btnNavDeposit_Click;
            // 
            // lblBalanceDisplay
            // 
            lblBalanceDisplay.AutoSize = true;
            lblBalanceDisplay.Location = new Point(21, 389);
            lblBalanceDisplay.Name = "lblBalanceDisplay";
            lblBalanceDisplay.Size = new Size(10, 15);
            lblBalanceDisplay.TabIndex = 2;
            lblBalanceDisplay.Text = ".";
            // 
            // btnHistory
            // 
            btnHistory.Location = new Point(12, 325);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(117, 23);
            btnHistory.TabIndex = 3;
            btnHistory.Text = "History";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.Click += btnHistory_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(148, 325);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(117, 23);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // CustomerDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 426);
            Controls.Add(btnBack);
            Controls.Add(btnHistory);
            Controls.Add(lblBalanceDisplay);
            Controls.Add(btnNavDeposit);
            Controls.Add(btnInquiry);
            Controls.Add(btnWithdrawNav);
            Controls.Add(btnTransferNav);
            Name = "CustomerDashboardForm";
            Text = "CustomerDashboardForm";
            Load += CustomerDashboardForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTransferNav;
        private Button btnWithdrawNav;
        private Button btnInquiry;
        private Button btnNavDeposit;
        private Label lblBalanceDisplay;
        private Button btnHistory;
        private Button btnBack;
    }
}