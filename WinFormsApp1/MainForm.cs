namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var studentsForm = new StudentsForm();
            studentsForm.ShowDialog();
        }

    }
}
