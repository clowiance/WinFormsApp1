namespace WinFormsApp1
{
    partial class StudentsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvStudents = new DataGridView();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtEmail = new TextBox();
            dtpBirthDate = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblFirst = new Label();
            lblLast = new Label();
            lblEmail = new Label();
            lblBirth = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 180);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(776, 258);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(100, 12);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 23);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(100, 42);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(150, 23);
            txtLastName.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(100, 72);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 23);
            txtEmail.TabIndex = 3;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Location = new Point(100, 102);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(150, 23);
            dtpBirthDate.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(300, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(300, 42);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(300, 72);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // lblFirst
            // 
            lblFirst.Location = new Point(12, 15);
            lblFirst.Name = "lblFirst";
            lblFirst.Size = new Size(100, 23);
            lblFirst.TabIndex = 8;
            lblFirst.Text = "First Name:";
            // 
            // lblLast
            // 
            lblLast.Location = new Point(12, 45);
            lblLast.Name = "lblLast";
            lblLast.Size = new Size(100, 23);
            lblLast.TabIndex = 9;
            lblLast.Text = "Last Name:";
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(12, 75);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(100, 23);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email:";
            // 
            // lblBirth
            // 
            lblBirth.Location = new Point(12, 105);
            lblBirth.Name = "lblBirth";
            lblBirth.Size = new Size(100, 23);
            lblBirth.TabIndex = 11;
            lblBirth.Text = "Birth Date:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(510, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 12;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(450, 15);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(100, 23);
            lblSearch.TabIndex = 13;
            lblSearch.Text = "Search:";
            // 
            // StudentsForm
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(dgvStudents);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtEmail);
            Controls.Add(dtpBirthDate);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(lblFirst);
            Controls.Add(lblLast);
            Controls.Add(lblEmail);
            Controls.Add(lblBirth);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Name = "StudentsForm";
            Text = "студенти академії (раби)";
            Load += StudentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}