namespace WinFormsApp16
{
    partial class RegisterStudent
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
            txt1 = new TextBox();
            lbl3 = new Label();
            txt2 = new TextBox();
            lbl4 = new Label();
            lbl5 = new Label();
            lbl6 = new Label();
            txt5 = new TextBox();
            btn1 = new Button();
            cb1 = new ComboBox();
            cb2 = new ComboBox();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(161, 74);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(261, 20);
            lbl1.TabIndex = 0;
            lbl1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl2.Location = new Point(161, 107);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(79, 17);
            lbl2.TabIndex = 1;
            lbl2.Text = "First Name:";
            lbl2.Click += lbl2_Click;
            // 
            // txt1
            // 
            txt1.Location = new Point(246, 107);
            txt1.Name = "txt1";
            txt1.Size = new Size(176, 23);
            txt1.TabIndex = 2;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl3.Location = new Point(163, 148);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(77, 17);
            lbl3.TabIndex = 3;
            lbl3.Text = "Last Name:";
            // 
            // txt2
            // 
            txt2.Location = new Point(246, 142);
            txt2.Name = "txt2";
            txt2.Size = new Size(176, 23);
            txt2.TabIndex = 4;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl4.Location = new Point(176, 188);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(54, 17);
            lbl4.TabIndex = 5;
            lbl4.Text = "Course:";
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl5.Location = new Point(173, 225);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(57, 17);
            lbl5.TabIndex = 7;
            lbl5.Text = "Section:";
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl6.Location = new Point(187, 266);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(36, 17);
            lbl6.TabIndex = 9;
            lbl6.Text = "Age:";
            // 
            // txt5
            // 
            txt5.Location = new Point(246, 265);
            txt5.Name = "txt5";
            txt5.Size = new Size(176, 23);
            txt5.TabIndex = 10;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(246, 305);
            btn1.Name = "btn1";
            btn1.Size = new Size(176, 34);
            btn1.TabIndex = 11;
            btn1.Text = "SAVE RECORD";
            btn1.UseVisualStyleBackColor = true;
            // 
            // cb1
            // 
            cb1.FormattingEnabled = true;
            cb1.Location = new Point(246, 187);
            cb1.Name = "cb1";
            cb1.Size = new Size(176, 23);
            cb1.TabIndex = 12;
            // 
            // cb2
            // 
            cb2.FormattingEnabled = true;
            cb2.Location = new Point(246, 224);
            cb2.Name = "cb2";
            cb2.Size = new Size(176, 23);
            cb2.TabIndex = 13;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cb2);
            Controls.Add(cb1);
            Controls.Add(btn1);
            Controls.Add(txt5);
            Controls.Add(lbl6);
            Controls.Add(lbl5);
            Controls.Add(lbl4);
            Controls.Add(txt2);
            Controls.Add(lbl3);
            Controls.Add(txt1);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private TextBox txt1;
        private Label lbl3;
        private TextBox txt2;
        private Label lbl4;
        private Label lbl5;
        private Label lbl6;
        private TextBox txt5;
        private Button btn1;
        private ComboBox cb1;
        private ComboBox cb2;
    }
}