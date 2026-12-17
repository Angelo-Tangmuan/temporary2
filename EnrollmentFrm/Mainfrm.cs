namespace EnrollmentFrm
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();

            // Each tab shows one form, so switching tabs never closes anything.
            Embed(Hometab, new Homefrm());
            Embed(AddStudenttab, new AddStudentfrm());
            Embed(EnrollSubjecttab, new EnrollSubjectfrm());
            Embed(ViewEnrolledtab, new ViewEnrolledfrm());
        }

        private static void Embed(TabPage page, Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            page.Controls.Add(form);
            form.Show();
        }
    }
}
