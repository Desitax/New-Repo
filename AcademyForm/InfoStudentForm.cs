using AcademyProject.Core;
using AcademyProject.Data;
using AcademyProject.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademyForm
{
    public partial class InfoStudentForm : Form
    {
        private AcademyContext context;
        StudentController studentController;
        public InfoStudentForm()
        {
            context = new AcademyContext();
            studentController = new StudentController(context);
            InitializeComponent();
        }

        private void StudentNametextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void InfoStudentForm_Load(object sender, EventArgs e)
        {
            ViewStudentByCityButton.Visible = false;
            ViewStudentByNameButton.Visible = false;
            ViewAllStudentsListBox.Visible = false;
            ShowStudentByCityListBox.Visible = false;
            ShowStudentByNamelistBox.Visible = false;
            ShowStudentBySubjectListBox.Visible = false;
            StudentCitylabel.Visible = false;
            SubjectNameLabel.Visible = false;
            StudentNameLabel.Visible = false;
            CityTextBox.Visible = false;
            StudentNametextBox.Visible = false;
            SubjectNameTextBox.Visible = false;
            ViewStudentByCityButton.Visible=false;
            ViewStudentBySubjectButton.Visible=false;
        }

        private async void ViewAllStudentsButton_Click(object sender, EventArgs e)
        {
            ViewAllStudentsListBox.Show();
            List<Student> students = await studentController.GetAllStudents();
            foreach (var item in students)
            {
                ViewAllStudentsListBox.Items.Add($"{item.Name} {item.Surname} {item.Age} {item.City} {item.DateOfBirth}");
            }
        }

        private void FindStudentByCityButton_Click(object sender, EventArgs e)
        {
            StudentCitylabel.Show();
            CityTextBox.Show();
            ShowStudentByCityListBox.Show();
            ViewStudentByCityButton.Show();
        }

        private void FindStudentBySubjectButton_Click(object sender, EventArgs e)
        {
            SubjectNameLabel.Show();
            SubjectNameTextBox.Show();
            ShowStudentBySubjectListBox.Show();
            ViewStudentBySubjectButton.Show();
        }

        private void FindStudentByNameButton_Click(object sender, EventArgs e)
        {
            StudentNameLabel.Show();
            StudentNametextBox.Show();
            ShowStudentByNamelistBox.Show();
            ViewStudentByNameButton.Show();
        }

        private async void ViewStudentByCityButton_Click(object sender, EventArgs e)
        {
            string city = CityTextBox.Text;
            List<Student> student = await studentController.GetStudentsByCity(city);
            foreach (var item in student)
            {
                ShowStudentByCityListBox.Items.Add(item.Name);
            }
        }

        private async void ViewStudentBySubjectButton_Click(object sender, EventArgs e)
        {
            string subjectName = SubjectNameTextBox.Text;
            List<Student> student = await studentController.GetStudentsBySubject(subjectName);
            foreach (var item in student)
            {
                ShowStudentBySubjectListBox.Items.Add(item.Name);
            }
        }

        private async void ViewStudentByNameButton_Click(object sender, EventArgs e)
        {

            string name = StudentNametextBox.Text;
            List<Student> student = await studentController.GetStudentsByName(name);
            foreach (var item in student)
            {
                ShowStudentByNamelistBox.Items.Add($"{item.Name} {item.Surname} {item.Age} {item.City} {item.DateOfBirth}");
            }
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
