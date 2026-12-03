namespace Mini_Banking_Managemenet_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnAdmin = new Button();
            btnUser = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(284, 158);
            label1.Name = "label1";
            label1.Size = new Size(204, 31);
            label1.TabIndex = 0;
            label1.Text = "Federal Reserve";
            label1.Click += label1_Click;
            // 
            // btnAdmin
            // 
            btnAdmin.Location = new Point(249, 240);
            btnAdmin.Name = "btnAdmin";
            btnAdmin.Size = new Size(120, 30);
            btnAdmin.TabIndex = 1;
            btnAdmin.Text = "Login as Admin";
            btnAdmin.UseVisualStyleBackColor = true;
            btnAdmin.Click += button1_Click;
            // 
            // btnUser
            // 
            btnUser.Location = new Point(384, 240);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(120, 30);
            btnUser.TabIndex = 1;
            btnUser.Text = "Login as User";
            btnUser.UseVisualStyleBackColor = true;
            btnUser.Click += btnUser_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.MainBack;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 440);
            Controls.Add(btnUser);
            Controls.Add(btnAdmin);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnAdmin;
        private Button btnUser;
    }
}
