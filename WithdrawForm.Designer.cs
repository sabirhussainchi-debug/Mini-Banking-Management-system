namespace Mini_Banking_Managemenet_System
{
    partial class WithdrawForm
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
            label1 = new Label();
            txtAmount = new TextBox();
            btnConfirmWithdraw = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 100);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter the Amount";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(149, 92);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(108, 23);
            txtAmount.TabIndex = 1;
            // 
            // btnConfirmWithdraw
            // 
            btnConfirmWithdraw.Location = new Point(149, 147);
            btnConfirmWithdraw.Name = "btnConfirmWithdraw";
            btnConfirmWithdraw.Size = new Size(108, 25);
            btnConfirmWithdraw.TabIndex = 2;
            btnConfirmWithdraw.Text = "Proceed";
            btnConfirmWithdraw.UseVisualStyleBackColor = true;
            btnConfirmWithdraw.Click += btnConfirmWithdraw_Click;
            // 
            // WithdrawForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 284);
            Controls.Add(btnConfirmWithdraw);
            Controls.Add(txtAmount);
            Controls.Add(label1);
            Name = "WithdrawForm";
            Text = "WithdrawForm";
            Load += WithdrawForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAmount;
        private Button btnConfirmWithdraw;
    }
}