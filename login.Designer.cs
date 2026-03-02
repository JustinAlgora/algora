namespace WinFormsApp16
{
    partial class login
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
            lbl1 = new Label();
            lbl2 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btn1 = new Button();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(166, 133);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(73, 17);
            lbl1.TabIndex = 0;
            lbl1.Text = "Username:";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl2.Location = new Point(166, 180);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(70, 17);
            lbl2.TabIndex = 1;
            lbl2.Text = "Password:";
            lbl2.Click += lbl2_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(245, 133);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(159, 23);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(245, 179);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(159, 23);
            txtPassword.TabIndex = 3;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(245, 221);
            btn1.Name = "btn1";
            btn1.Size = new Size(159, 31);
            btn1.TabIndex = 4;
            btn1.Text = "LOGIN";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn1);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "login";
            Text = "login";
            Load += login_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btn1;
    }
}