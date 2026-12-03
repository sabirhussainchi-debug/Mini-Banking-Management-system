namespace Mini_Banking_Managemenet_System
{
    partial class TransferForm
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
            txtToAccountId = new TextBox();
            txtAmount = new TextBox();
            btnConfirmTransfer = new Button();
            label1 = new Label();
            label2 = new Label();
            lblFromAccount = new Label();
            SuspendLayout();
            // 
            // txtToAccountId
            // 
            txtToAccountId.Location = new Point(213, 72);
            txtToAccountId.Name = "txtToAccountId";
            txtToAccountId.Size = new Size(100, 23);
            txtToAccountId.TabIndex = 0;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(213, 115);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 23);
            txtAmount.TabIndex = 0;
            // 
            // btnConfirmTransfer
            // 
            btnConfirmTransfer.Location = new Point(208, 165);
            btnConfirmTransfer.Name = "btnConfirmTransfer";
            btnConfirmTransfer.Size = new Size(105, 25);
            btnConfirmTransfer.TabIndex = 1;
            btnConfirmTransfer.Text = "Transfer";
            btnConfirmTransfer.UseVisualStyleBackColor = true;
            btnConfirmTransfer.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(163, 15);
            label1.TabIndex = 2;
            label1.Text = "Enter the Reciever Account ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 115);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 2;
            label2.Text = "Enter Amount";
            // 
            // lblFromAccount
            // 
            lblFromAccount.AutoSize = true;
            lblFromAccount.Location = new Point(55, 232);
            lblFromAccount.Name = "lblFromAccount";
            lblFromAccount.Size = new Size(49, 15);
            lblFromAccount.TabIndex = 3;
            lblFromAccount.Text = "..............";
            // 
            // TransferForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(375, 291);
            Controls.Add(lblFromAccount);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnConfirmTransfer);
            Controls.Add(txtAmount);
            Controls.Add(txtToAccountId);
            Name = "TransferForm";
            Text = "TransferForm";
            Load += TransferForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtToAccountId;
        private TextBox txtAmount;
        private Button btnConfirmTransfer;
        private Label label1;
        private Label label2;
        private Label lblFromAccount;
    }
}