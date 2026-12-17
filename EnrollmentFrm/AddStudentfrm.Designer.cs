namespace EnrollmentFrm
{
    partial class AddStudentfrm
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
            FirstNametxt = new TextBox();
            label2 = new Label();
            MiddleNametxt = new TextBox();
            label3 = new Label();
            LastNametxt = new TextBox();
            label4 = new Label();
            Programcmb = new ComboBox();
            label5 = new Label();
            Yearcmb = new ComboBox();
            label6 = new Label();
            Sectioncmb = new ComboBox();
            Savebtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Text = "First Name:";
            label1.Location = new Point(228, 91);
            label1.Name = "label1";
            label1.TabIndex = 0;
            // 
            // FirstNametxt
            // 
            FirstNametxt.Location = new Point(327, 88);
            FirstNametxt.Name = "FirstNametxt";
            FirstNametxt.Size = new Size(160, 23);
            FirstNametxt.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Text = "Middle Name:";
            label2.Location = new Point(228, 135);
            label2.Name = "label2";
            label2.TabIndex = 2;
            // 
            // MiddleNametxt
            // 
            MiddleNametxt.Location = new Point(327, 132);
            MiddleNametxt.Name = "MiddleNametxt";
            MiddleNametxt.Size = new Size(160, 23);
            MiddleNametxt.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Text = "Last Name:";
            label3.Location = new Point(228, 179);
            label3.Name = "label3";
            label3.TabIndex = 4;
            // 
            // LastNametxt
            // 
            LastNametxt.Location = new Point(327, 176);
            LastNametxt.Name = "LastNametxt";
            LastNametxt.Size = new Size(160, 23);
            LastNametxt.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Text = "Program:";
            label4.Location = new Point(228, 223);
            label4.Name = "label4";
            label4.TabIndex = 6;
            // 
            // Programcmb
            // 
            Programcmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Programcmb.Items.AddRange(new object[] { "BSIT", "BSCS" });
            Programcmb.Location = new Point(327, 220);
            Programcmb.Name = "Programcmb";
            Programcmb.Size = new Size(160, 23);
            Programcmb.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Text = "Year:";
            label5.Location = new Point(228, 267);
            label5.Name = "label5";
            label5.TabIndex = 8;
            // 
            // Yearcmb
            // 
            Yearcmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Yearcmb.Items.AddRange(new object[] { "1", "2", "3", "4" });
            Yearcmb.Location = new Point(327, 264);
            Yearcmb.Name = "Yearcmb";
            Yearcmb.Size = new Size(160, 23);
            Yearcmb.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Text = "Section:";
            label6.Location = new Point(228, 311);
            label6.Name = "label6";
            label6.TabIndex = 10;
            // 
            // Sectioncmb
            // 
            Sectioncmb.DropDownStyle = ComboBoxStyle.DropDownList;
            Sectioncmb.Items.AddRange(new object[] { "1", "2", "3" });
            Sectioncmb.Location = new Point(327, 308);
            Sectioncmb.Name = "Sectioncmb";
            Sectioncmb.Size = new Size(160, 23);
            Sectioncmb.TabIndex = 11;
            // 
            // Savebtn
            // 
            Savebtn.Text = "Add Student";
            Savebtn.UseVisualStyleBackColor = true;
            Savebtn.Click += Savebtn_Click;
            Savebtn.Location = new Point(327, 355);
            Savebtn.Name = "Savebtn";
            Savebtn.Size = new Size(160, 40);
            Savebtn.TabIndex = 12;
            // 
            // AddStudentfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(FirstNametxt);
            Controls.Add(label2);
            Controls.Add(MiddleNametxt);
            Controls.Add(label3);
            Controls.Add(LastNametxt);
            Controls.Add(label4);
            Controls.Add(Programcmb);
            Controls.Add(label5);
            Controls.Add(Yearcmb);
            Controls.Add(label6);
            Controls.Add(Sectioncmb);
            Controls.Add(Savebtn);
            Name = "AddStudentfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Student";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox FirstNametxt;
        private Label label2;
        private TextBox MiddleNametxt;
        private Label label3;
        private TextBox LastNametxt;
        private Label label4;
        private ComboBox Programcmb;
        private Label label5;
        private ComboBox Yearcmb;
        private Label label6;
        private ComboBox Sectioncmb;
        private Button Savebtn;
    }
}
