namespace Mini_Banking_Managemenet_System
{
    partial class CloseAccountForm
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
            txtAccId = new TextBox();
            btnClose = new Button();
            SuspendLayout();
            // 
            // txtAccId
            // 
            txtAccId.Location = new Point(110, 74);
            txtAccId.Name = "txtAccId";
            txtAccId.Size = new Size(113, 23);
            txtAccId.TabIndex = 0;
            txtAccId.Text = "Enter Acc ID";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(110, 122);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 23);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close Account";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // CloseAccountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(txtAccId);
            Name = "CloseAccountForm";
            Text = "CloseAccountForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAccId;
        private Button btnClose;
    }
}