namespace EnrollmentFrm
{
    partial class Homefrm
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
            Titlelbl = new Label();
            Subtitlelbl = new Label();
            Stepslbl = new Label();
            SuspendLayout();
            // 
            // Titlelbl
            // 
            Titlelbl.AutoSize = true;
            Titlelbl.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            Titlelbl.Location = new Point(120, 90);
            Titlelbl.Name = "Titlelbl";
            Titlelbl.TabIndex = 0;
            Titlelbl.Text = "Student Enrollment System";
            // 
            // Subtitlelbl
            // 
            Subtitlelbl.AutoSize = true;
            Subtitlelbl.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Subtitlelbl.Location = new Point(124, 150);
            Subtitlelbl.Name = "Subtitlelbl";
            Subtitlelbl.TabIndex = 1;
            Subtitlelbl.Text = "Use the tabs at the top to get started.";
            // 
            // Stepslbl
            // 
            Stepslbl.AutoSize = true;
            Stepslbl.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            Stepslbl.Location = new Point(124, 200);
            Stepslbl.Name = "Stepslbl";
            Stepslbl.TabIndex = 2;
            Stepslbl.Text = "1.  Add Student - register a new student and get a student number." + "\r\n\r\n" +
                "2.  Enroll in Subject - enter a student number and check the subjects." + "\r\n\r\n" +
                "3.  View Enrolled Subjects - look up the subjects a student is enrolled in.";
            // 
            // Homefrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Stepslbl);
            Controls.Add(Subtitlelbl);
            Controls.Add(Titlelbl);
            Name = "Homefrm";
            Text = "Home";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Titlelbl;
        private Label Subtitlelbl;
        private Label Stepslbl;
    }
}
