namespace EnrollmentFrm
{
    partial class ViewEnrolledfrm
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
            Viewbtn = new Button();
            Subjectsdgv = new DataGridView();
            SubjectCodecol = new DataGridViewTextBoxColumn();
            SubjectTitlecol = new DataGridViewTextBoxColumn();
            Unitscol = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Subjectsdgv).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Text = "Student Number:";
            label1.Location = new Point(150, 63);
            label1.Name = "label1";
            label1.TabIndex = 0;
            // 
            // StudentNumbertxt
            // 
            StudentNumbertxt.Location = new Point(262, 60);
            StudentNumbertxt.Name = "StudentNumbertxt";
            StudentNumbertxt.Size = new Size(232, 23);
            StudentNumbertxt.TabIndex = 1;
            // 
            // Viewbtn
            // 
            Viewbtn.Text = "View";
            Viewbtn.UseVisualStyleBackColor = true;
            Viewbtn.Click += Viewbtn_Click;
            Viewbtn.Location = new Point(510, 59);
            Viewbtn.Name = "Viewbtn";
            Viewbtn.Size = new Size(140, 25);
            Viewbtn.TabIndex = 2;
            // 
            // Subjectsdgv
            // 
            Subjectsdgv.AllowUserToAddRows = false;
            Subjectsdgv.AllowUserToDeleteRows = false;
            Subjectsdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Subjectsdgv.Columns.AddRange(new DataGridViewColumn[] { SubjectCodecol, SubjectTitlecol, Unitscol });
            Subjectsdgv.ReadOnly = true;
            Subjectsdgv.RowHeadersVisible = false;
            Subjectsdgv.Location = new Point(150, 105);
            Subjectsdgv.Name = "Subjectsdgv";
            Subjectsdgv.Size = new Size(500, 260);
            Subjectsdgv.TabIndex = 3;
            // 
            // SubjectCodecol
            // 
            SubjectCodecol.HeaderText = "Subject Code";
            SubjectCodecol.DataPropertyName = "SubjectCode";
            SubjectCodecol.Name = "SubjectCodecol";
            SubjectCodecol.ReadOnly = true;
            SubjectCodecol.Width = 110;
            // 
            // SubjectTitlecol
            // 
            SubjectTitlecol.HeaderText = "Subject Title";
            SubjectTitlecol.DataPropertyName = "SubjectTitle";
            SubjectTitlecol.Name = "SubjectTitlecol";
            SubjectTitlecol.ReadOnly = true;
            SubjectTitlecol.Width = 307;
            // 
            // Unitscol
            // 
            Unitscol.HeaderText = "Units";
            Unitscol.DataPropertyName = "Units";
            Unitscol.Name = "Unitscol";
            Unitscol.ReadOnly = true;
            Unitscol.Width = 80;
            // 
            // ViewEnrolledfrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(StudentNumbertxt);
            Controls.Add(Viewbtn);
            Controls.Add(Subjectsdgv);
            Name = "ViewEnrolledfrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View Enrolled Subjects";
            ((System.ComponentModel.ISupportInitialize)Subjectsdgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox StudentNumbertxt;
        private Button Viewbtn;
        private DataGridView Subjectsdgv;
        private DataGridViewTextBoxColumn SubjectCodecol;
        private DataGridViewTextBoxColumn SubjectTitlecol;
        private DataGridViewTextBoxColumn Unitscol;
    }
}
