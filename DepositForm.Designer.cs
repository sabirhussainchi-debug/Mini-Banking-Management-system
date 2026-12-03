namespace Mini_Banking_Managemenet_System
{
    partial class DepositForm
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
            txtAmount = new TextBox();
            label1 = new Label();
            btnConfirmDeposit = new Button();
            SuspendLayout();
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(185, 82);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(110, 23);
            txtAmount.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 90);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 1;
            label1.Text = "Enter Amount";
            // 
            // btnConfirmDeposit
            // 
            btnConfirmDeposit.Location = new Point(185, 145);
            btnConfirmDeposit.Name = "btnConfirmDeposit";
            btnConfirmDeposit.Size = new Size(110, 24);
            btnConfirmDeposit.TabIndex = 2;
            btnConfirmDeposit.Text = "Confirm Deposit";
            btnConfirmDeposit.UseVisualStyleBackColor = true;
            btnConfirmDeposit.Click += btnConfirmDeposit_Click;
            // 
            // DepositForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 201);
            Controls.Add(btnConfirmDeposit);
            Controls.Add(label1);
            Controls.Add(txtAmount);
            Name = "DepositForm";
            Text = "DepositForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAmount;
        private Label label1;
        private Button btnConfirmDeposit;
    }
}