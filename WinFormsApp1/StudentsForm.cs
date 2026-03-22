using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp1
{
    public partial class StudentsForm : Form
    {
        private AppContext context;

        public StudentsForm()
        {
            InitializeComponent();
            context = new AppContext();
        }

        private void LoadStudents()
        {
            dgvStudents.DataSource = context.students.ToList();
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var student = new Student
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                BirthDate = dtpBirthDate.Value
            };

            context.students.Add(student);
            context.SaveChanges();
            LoadStudents();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int id = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
                var student = context.students.Find(id);

                if (student != null)
                {
                    student.FirstName = txtFirstName.Text;
                    student.LastName = txtLastName.Text;
                    student.Email = txtEmail.Text;
                    student.BirthDate = dtpBirthDate.Value;

                    context.Update(student);
                    context.SaveChanges();
                    LoadStudents();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int id = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
                var student = context.students.Find(id);

                if (student != null)
                {
                    context.students.Remove(student);
                    context.SaveChanges();
                    LoadStudents();
                    ClearInputs();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string term = txtSearch.Text.ToLower();
            var filtered = context.students
                .Where(s => s.FirstName.ToLower().Contains(term) ||
                            s.Email.ToLower().Contains(term))
                .ToList();
            dgvStudents.DataSource = filtered;
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                txtFirstName.Text = dgvStudents.SelectedRows[0].Cells["FirstName"].Value.ToString();
                txtLastName.Text = dgvStudents.SelectedRows[0].Cells["LastName"].Value.ToString();
                txtEmail.Text = dgvStudents.SelectedRows[0].Cells["Email"].Value.ToString();
                dtpBirthDate.Value = (DateTime)dgvStudents.SelectedRows[0].Cells["BirthDate"].Value;
            }
        }

        private void ClearInputs()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            dtpBirthDate.Value = DateTime.Now;
        }
    }
}