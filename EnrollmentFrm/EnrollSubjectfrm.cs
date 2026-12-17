using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using EnrollmentBusinessLogic;

namespace EnrollmentFrm
{
    public partial class EnrollSubjectfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        // One line in a list: shows the title, remembers the code.
        private class SubjectItem
        {
            public string Code { get; }
            public string Title { get; }

            public SubjectItem(string code, string title)
            {
                Code = code;
                Title = title;
            }

            public override string ToString()
            {
                return Title;
            }
        }

        public EnrollSubjectfrm()
        {
            InitializeComponent();
        }

        // Step 1: check the student number. The subjects only appear if it is valid.
        private void Checkbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Studentlbl.Text = service.GetStudentDetails(StudentNumbertxt.Text);
                ShowSubjects();
            }
            catch (ArgumentException ex)
            {
                HideSubjects();
                MessageBox.Show(ex.Message, "Check your input");
            }
            catch (Exception ex)
            {
                HideSubjects();
                MessageBox.Show(ex.Message, "Database error");
            }
        }

        // Subjects the student already has go in the green list, the rest in the checklist.
        private void ShowSubjects()
        {
            List<string> enrolledCodes = service.GetEnrolledSubjects(StudentNumbertxt.Text)
                .Rows
                .Cast<DataRow>()
                .Select(row => (string)row["SubjectCode"])
                .ToList();

            Subjectsclb.Items.Clear();
            Enrolledlst.Items.Clear();

            foreach (DataRow row in service.GetSubjects().Rows)
            {
                SubjectItem item = new SubjectItem((string)row["SubjectCode"], (string)row["SubjectTitle"]);

                if (enrolledCodes.Contains(item.Code))
                    Enrolledlst.Items.Add(item);
                else
                    Subjectsclb.Items.Add(item);
            }

            Subjectspnl.Visible = true;
        }

        private void HideSubjects()
        {
            Subjectspnl.Visible = false;
            Studentlbl.Text = "";
        }

        // Changing the number means it has to be checked again.
        private void StudentNumbertxt_TextChanged(object sender, EventArgs e)
        {
            HideSubjects();
        }

        private void StudentNumbertxt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                Checkbtn.PerformClick();
            }
        }

        // Step 2: enroll the checked subjects.
        private void Enrollbtn_Click(object sender, EventArgs e)
        {
            try
            {
                List<string> subjectCodes = Subjectsclb.CheckedItems
                    .Cast<SubjectItem>()
                    .Select(item => item.Code)
                    .ToList();

                service.EnrollSubjects(StudentNumbertxt.Text, subjectCodes);
                MessageBox.Show("Enrolled successfully.");

                // Back to the start, ready for the next student.
                StudentNumbertxt.Clear();
                StudentNumbertxt.Focus();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error");
            }
        }
    }
}
