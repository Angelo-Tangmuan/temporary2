namespace EnrollmentFrm
{
    partial class EnrollSubjectfrm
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
            StudentNumbertxt = new TextBox();
            Checkbtn = new Button();
            Studentlbl = new Label();
            Subjectspnl = new Panel();
            label2 = new Label();
            Subjectsclb = new CheckedListBox();
            label3 = new Label();
            Enrolledlst = new ListBox();
            Enrollbtn = new Button();
            Subjectspnl.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 40);
            label1.Name = "label1";
            label1.TabIndex = 0;
            label1.Text = "Student Number:";
            // 
            // StudentNumbertxt
            // 
            StudentNumbertxt.Location = new Point(182, 37);
            StudentNumbertxt.Name = "StudentNumbertxt";
            StudentNumbertxt.Size = new Size(232, 23);
            StudentNumbertxt.TabIndex = 1;
            StudentNumbertxt.TextChanged += StudentNumbertxt_TextChanged;
            StudentNumbertxt.KeyDown += StudentNumbertxt_KeyDown;
            // 
            // Checkbtn
            // 
            Checkbtn.Location = new Point(430, 36);
            Checkbtn.Name = "Checkbtn";
            Checkbtn.Size = new Size(90, 25);
            Checkbtn.TabIndex = 2;
            Checkbtn.Text = "Check";
            Checkbtn.UseVisualStyleBackColor = true;
            Checkbtn.Click += Checkbtn_Click;
            // 
            // Studentlbl
            // 
            Studentlbl.AutoSize = true;
            Studentlbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Studentlbl.Location = new Point(70, 72);
            Studentlbl.Name = "Studentlbl";
            Studentlbl.TabIndex = 3;
            // 
            // Subjectspnl
            // 
            Subjectspnl.Controls.Add(label2);
            Subjectspnl.Controls.Add(Subjectsclb);
            Subjectspnl.Controls.Add(label3);
            Subjectspnl.Controls.Add(Enrolledlst);
            Subjectspnl.Controls.Add(Enrollbtn);
            Subjectspnl.Location = new Point(0, 100);
            Subjectspnl.Name = "Subjectspnl";
            Subjectspnl.Size = new Size(792, 290);
            Subjectspnl.TabIndex = 4;
            Subjectspnl.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 0);
            label2.Name = "label2";
            label2.TabIndex = 0;
            label2.Text = "Available subjects:";
            // 
            // Subjectsclb
            // 
            Subjectsclb.CheckOnClick = true;
            Subjectsclb.FormattingEnabled = true;
            Subjectsclb.Location = new Point(70, 22);
            Subjectsclb.Name = "Subjectsclb";
            Subjectsclb.Size = new Size(330, 184);
            Subjectsclb.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(430, 0);
            label3.Name = "label3";
            label3.TabIndex = 2;
            label3.Text = "Already enrolled:";
            // 
            // Enrolledlst
            // 
            Enrolledlst.BackColor = Color.Honeydew;
            Enrolledlst.ForeColor = Color.DarkGreen;
            Enrolledlst.FormattingEnabled = true;
            Enrolledlst.Location = new Point(430, 22);
            Enrolledlst.Name = "Enrolledlst";
            Enrolledlst.SelectionMode = SelectionMode.None;
            Enrolledlst.Size = new Size(300, 184);
            Enrolledlst.TabIndex = 3;
            Enrolledlst.TabStop = false;
            // 
            // Enrollbtn
            // 
            Enrollbtn.Location = new Point(240, 230);
            Enrollbtn.Name = "Enrollbtn";
            Enrollbtn.Size = new Size(160, 40);
            Enrollbtn.TabIndex = 4;
            Enrollbtn.Text = "Enroll";
            Enrollbtn.UseVisualStyleBackColor = true;
            Enrollbtn.Click += Enrollbtn_Click;
            // 
            // EnrollSubjectfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(StudentNumbertxt);
            Controls.Add(Checkbtn);
            Controls.Add(Studentlbl);
            Controls.Add(Subjectspnl);
            Name = "EnrollSubjectfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Enroll in Subject";
            Subjectspnl.ResumeLayout(false);
            Subjectspnl.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox StudentNumbertxt;
        private Button Checkbtn;
        private Label Studentlbl;
        private Panel Subjectspnl;
        private Label label2;
        private CheckedListBox Subjectsclb;
        private Label label3;
        private ListBox Enrolledlst;
        private Button Enrollbtn;
    }
}
