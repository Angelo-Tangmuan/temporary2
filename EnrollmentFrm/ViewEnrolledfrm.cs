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
    public partial class ViewEnrolledfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public ViewEnrolledfrm()
        {
            InitializeComponent();
        }

        private void Viewbtn_Click(object sender, EventArgs e)
        {
            try
            {
                Subjectsdgv.DataSource = null;
                DataTable subjects = service.GetEnrolledSubjects(StudentNumbertxt.Text);
                Subjectsdgv.AutoGenerateColumns = false;
                Subjectsdgv.DataSource = subjects;

                if (subjects.Rows.Count == 0)
                    MessageBox.Show("This student has no enrolled subjects yet.");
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
