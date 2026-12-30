using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentAffairsWorkstation
{
    public partial class Form1 : Form
    {
        // 1. Our list of students (raw data)
        private List<Student> students = new List<Student>();

        public Form1()
        {
            InitializeComponent();

            // 2. Add 3 sample students
            students.Add(new Student { FullName = "Ayşe Yılmaz", Department = "CENG", GPA = 3.42m, Level = 2, Email = "ayse@kbu.edu.tr", EnrolledDate = new DateTime(2025, 9, 12) });
            students.Add(new Student { FullName = "Can Demir", Department = "CENG", GPA = 2.87m, Level = 1, Email = "can@kbu.edu.tr", EnrolledDate = new DateTime(2026, 9, 15) });
            students.Add(new Student { FullName = "Zeynep Kaya", Department = "EENG", GPA = 3.05m, Level = 3, Email = "zeynep@kbu.edu.tr", EnrolledDate = new DateTime(2024, 9, 10) });

            // 3. Create BindingNavigator with all 6 buttons
            BindingNavigator bindingNavigator1 = new BindingNavigator(true);
            bindingNavigator1.Dock = DockStyle.Top;
            splitContainer1.Panel1.Controls.Add(bindingNavigator1);

            // 4. Wire the Data-Binding Triangle (3 lines!)
            bindingSource1.DataSource = students;
            dataGridView1.DataSource = bindingSource1;
            bindingNavigator1.BindingSource = bindingSource1;

            // 5. Bind the 6 Detail Controls to bindingSource1
            txtName.DataBindings.Add("Text", bindingSource1, "FullName");
            cmbDept.DataBindings.Add("SelectedItem", bindingSource1, "Department");
            txtGpa.DataBindings.Add("Text", bindingSource1, "GPA");
            numLevel.DataBindings.Add("Value", bindingSource1, "Level");
            txtEmail.DataBindings.Add("Text", bindingSource1, "Email");
            dtpEnrolled.DataBindings.Add("Value", bindingSource1, "EnrolledDate");

            // Nice formatting for the table
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // تلميحات عند تمرير الماوس
            toolTip1.SetToolTip(txtGpa, "Enter a GPA between 0.00 and 4.00");
            toolTip1.SetToolTip(txtEmail, "Use a valid university email (@kbu.edu.tr)");
            toolTip1.SetToolTip(cmbDept, "Choose the student's department");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void AddNewStudent()
        {
            var s = new Student { FullName = "New Student", Department = "CENG", GPA = 0.00m, Level = 1, Email = "student@kbu.edu.tr", EnrolledDate = DateTime.Today };
            bindingSource1.Add(s);
            bindingSource1.MoveLast();
            lblStatus.Text = $"Added new student. Total: {bindingSource1.Count}";
        }

        private void DeleteCurrentStudent()
        {
            if (bindingSource1.Current == null) return;
            bindingSource1.RemoveCurrent();
            lblStatus.Text = $"Student deleted. Total: {bindingSource1.Count}";
        }
        private void ShowPrintPreview()
        {
            var printDoc = new System.Drawing.Printing.PrintDocument();
            printDoc.PrintPage += (s, e) =>
            {
                float y = 50;
                using var titleFont = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
                using var bodyFont = new System.Drawing.Font("Segoe UI", 10);
                if (e.Graphics == null) return;
                e.Graphics.DrawString("KBU Student Affairs — Student List", titleFont, System.Drawing.Brushes.Black, 50, y);
                y += 40;

                foreach (Student st in bindingSource1.List)
                {
                    string line = $"{st.FullName}  |  {st.Department}  |  GPA: {st.GPA:0.00}  |  Level: {st.Level}  |  {st.Email}";
                    e.Graphics.DrawString(line, bodyFont, System.Drawing.Brushes.Black, 50, y);
                    y += 24;
                }
            };

            using var preview = new PrintPreviewDialog { Document = printDoc, Width = 900, Height = 650 };
            preview.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewStudent();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            AddNewStudent();
        }

        private void deleteStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteCurrentStudent();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            DeleteCurrentStudent();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteCurrentStudent();
        }

        private void duplicateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is Student current)
            {
                var copy = new Student
                {
                    FullName = current.FullName + " (Copy)",
                    Department = current.Department,
                    GPA = current.GPA,
                    Level = current.Level,
                    Email = current.Email,
                    EnrolledDate = current.EnrolledDate
                };
                bindingSource1.Add(copy);
                bindingSource1.MoveLast();
                lblStatus.Text = $"Duplicated {current.FullName}. Total: {bindingSource1.Count}";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void txtGpa_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!decimal.TryParse(txtGpa.Text, out decimal gpa) || gpa < 0m || gpa > 4m)
            {
                errorProvider1.SetError(txtGpa, "GPA must be between 0.00 and 4.00");
            }
            else
            {
                errorProvider1.SetError(txtGpa, "");
            }
        }

        private void txtEmail_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                errorProvider1.SetError(txtEmail, "Please enter a valid email address");
            }
            else
            {
                errorProvider1.SetError(txtEmail, "");
            }
        }

        private void printPreviewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPrintPreview();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            ShowPrintPreview();
        }
    }

    // Our Student model (each property becomes a column)
    public class Student
    {
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "CENG";
        public decimal GPA { get; set; }
        public int Level { get; set; } = 1;
        public string Email { get; set; } = "";
        public DateTime EnrolledDate { get; set; } = DateTime.Today;
    }
}