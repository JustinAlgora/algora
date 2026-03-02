namespace WinFormsApp16
{
    partial class Studentlist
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
            txt1 = new TextBox();
            btn1 = new Button();
            button1 = new Button();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl4 = new Label();
            lbl5 = new Label();
            lbl6 = new Label();
            lbl7 = new Label();
            lbl8 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox6 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(103, 101);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(152, 17);
            lbl1.TabIndex = 0;
            lbl1.Text = "STUDENT MASTER LIST";
            // 
            // txt1
            // 
            txt1.Location = new Point(103, 121);
            txt1.Name = "txt1";
            txt1.Size = new Size(152, 23);
            txt1.TabIndex = 1;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(261, 110);
            btn1.Name = "btn1";
            btn1.Size = new Size(80, 23);
            btn1.TabIndex = 2;
            btn1.Text = "SEARCH";
            btn1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(380, 101);
            button1.Name = "button1";
            button1.Size = new Size(86, 23);
            button1.TabIndex = 3;
            button1.Text = "REFRESH";
            button1.UseVisualStyleBackColor = true;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl2.Location = new Point(494, 86);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(216, 17);
            lbl2.TabIndex = 4;
            lbl2.Text = "UPDATE STUDENT INFORMATION";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl3.Location = new Point(553, 124);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(26, 17);
            lbl3.TabIndex = 5;
            lbl3.Text = "ID:";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl4.Location = new Point(503, 160);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(79, 17);
            lbl4.TabIndex = 6;
            lbl4.Text = "First Name:";
            // 
            // lbl5
            // 
            lbl5.AutoSize = true;
            lbl5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl5.Location = new Point(502, 198);
            lbl5.Name = "lbl5";
            lbl5.Size = new Size(77, 17);
            lbl5.TabIndex = 7;
            lbl5.Text = "Last Name:";
            lbl5.Click += label3_Click;
            // 
            // lbl6
            // 
            lbl6.AutoSize = true;
            lbl6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl6.Location = new Point(528, 222);
            lbl6.Name = "lbl6";
            lbl6.Size = new Size(54, 17);
            lbl6.TabIndex = 8;
            lbl6.Text = "Course:";
            // 
            // lbl7
            // 
            lbl7.AutoSize = true;
            lbl7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl7.Location = new Point(525, 256);
            lbl7.Name = "lbl7";
            lbl7.Size = new Size(57, 17);
            lbl7.TabIndex = 9;
            lbl7.Text = "Section:";
            // 
            // lbl8
            // 
            lbl8.AutoSize = true;
            lbl8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl8.Location = new Point(545, 285);
            lbl8.Name = "lbl8";
            lbl8.Size = new Size(36, 17);
            lbl8.TabIndex = 10;
            lbl8.Text = "Age:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(626, 118);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 11;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(626, 159);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(121, 23);
            textBox2.TabIndex = 12;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(626, 304);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(121, 23);
            textBox6.TabIndex = 16;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(626, 221);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 17;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(626, 275);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 18;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(626, 192);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(121, 23);
            textBox3.TabIndex = 19;
            // 
            // Studentlist
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(924, 561);
            Controls.Add(textBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox6);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lbl8);
            Controls.Add(lbl7);
            Controls.Add(lbl6);
            Controls.Add(lbl5);
            Controls.Add(lbl4);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(button1);
            Controls.Add(btn1);
            Controls.Add(txt1);
            Controls.Add(lbl1);
            Name = "Studentlist";
            Text = "Studentlist";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private TextBox txt1;
        private Button btn1;
        private Button button1;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;
        private Label lbl5;
        private Label lbl6;
        private Label lbl7;
        private Label lbl8;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox6;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox3;
    }
}