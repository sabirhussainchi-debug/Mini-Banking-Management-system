namespace Mini_Banking_Managemenet_System
{
    partial class UpdateAccountTypeForm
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
            cmbNewType = new ComboBox();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // txtAccId
            // 
            txtAccId.Location = new Point(57, 39);
            txtAccId.Name = "txtAccId";
            txtAccId.Size = new Size(100, 23);
            txtAccId.TabIndex = 0;
            txtAccId.Text = "Enter Account ID";
            // 
            // cmbNewType
            // 
            cmbNewType.FormattingEnabled = true;
            cmbNewType.Items.AddRange(new object[] { "Basic", "Savings" });
            cmbNewType.Location = new Point(57, 82);
            cmbNewType.Name = "cmbNewType";
            cmbNewType.Size = new Size(121, 23);
            cmbNewType.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(57, 131);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(85, 25);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // UpdateAccountTypeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(cmbNewType);
            Controls.Add(txtAccId);
            Name = "UpdateAccountTypeForm";
            Text = "UpdateAccountTypeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAccId;
        private ComboBox cmbNewType;
        private Button btnUpdate;
    }
}