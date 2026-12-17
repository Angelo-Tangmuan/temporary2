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
    public partial class AddStudentfrm : Form
    {
        private readonly EnrollmentService service = new EnrollmentService();

        public AddStudentfrm()
        {
            InitializeComponent();
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                string studentNumber = service.AddStudent(
                    FirstNametxt.Text, MiddleNametxt.Text, LastNametxt.Text,
                    Programcmb.Text, Yearcmb.Text, Sectioncmb.Text);

                MessageBox.Show("Student added. Student number: " + studentNumber);

                // Clear everything, ready for the next student.
                FirstNametxt.Clear();
                MiddleNametxt.Clear();
                LastNametxt.Clear();
                Programcmb.SelectedIndex = -1;
                Yearcmb.SelectedIndex = -1;
                Sectioncmb.SelectedIndex = -1;
                FirstNametxt.Focus();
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
