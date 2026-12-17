namespace EnrollmentFrm
{
    partial class Main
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
            tabControl = new TabControl();
            Hometab = new TabPage();
            AddStudenttab = new TabPage();
            EnrollSubjecttab = new TabPage();
            ViewEnrolledtab = new TabPage();
            tabControl.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(Hometab);
            tabControl.Controls.Add(AddStudenttab);
            tabControl.Controls.Add(EnrollSubjecttab);
            tabControl.Controls.Add(ViewEnrolledtab);
            tabControl.Dock = DockStyle.Fill;
            tabControl.ItemSize = new Size(180, 30);
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(800, 500);
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.TabIndex = 0;
            // 
            // Hometab
            // 
            Hometab.Location = new Point(4, 34);
            Hometab.Name = "Hometab";
            Hometab.Size = new Size(792, 462);
            Hometab.TabIndex = 0;
            Hometab.Text = "Home";
            Hometab.UseVisualStyleBackColor = true;
            // 
            // AddStudenttab
            // 
            AddStudenttab.Location = new Point(4, 34);
            AddStudenttab.Name = "AddStudenttab";
            AddStudenttab.Size = new Size(792, 462);
            AddStudenttab.TabIndex = 1;
            AddStudenttab.Text = "Add Student";
            AddStudenttab.UseVisualStyleBackColor = true;
            // 
            // EnrollSubjecttab
            // 
            EnrollSubjecttab.Location = new Point(4, 34);
            EnrollSubjecttab.Name = "EnrollSubjecttab";
            EnrollSubjecttab.Size = new Size(792, 462);
            EnrollSubjecttab.TabIndex = 2;
            EnrollSubjecttab.Text = "Enroll in Subject";
            EnrollSubjecttab.UseVisualStyleBackColor = true;
            // 
            // ViewEnrolledtab
            // 
            ViewEnrolledtab.Location = new Point(4, 34);
            ViewEnrolledtab.Name = "ViewEnrolledtab";
            ViewEnrolledtab.Size = new Size(792, 462);
            ViewEnrolledtab.TabIndex = 3;
            ViewEnrolledtab.Text = "View Enrolled Subjects";
            ViewEnrolledtab.UseVisualStyleBackColor = true;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(tabControl);
            Name = "Main";
            Text = "Student Enrollment System";
            tabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage Hometab;
        private TabPage AddStudenttab;
        private TabPage EnrollSubjecttab;
        private TabPage ViewEnrolledtab;
    }
}
