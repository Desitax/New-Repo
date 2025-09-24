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
    public partial class InfoSubjectForm : Form
    {
        private AcademyContext context;
        SubjectController subjectController;
        public InfoSubjectForm()
        {
            context = new AcademyContext();
            subjectController = new SubjectController(context);
            InitializeComponent();
        }

        private void InfoSubjectForm_Load(object sender, EventArgs e)
        {
            AcademyNamelabel.Visible = false;
            AcademyNameTextBox.Visible = false;
            ShowSubjectsInCourselistBox.Visible = false;
            ViewSubjectsByAcademyNameButton.Visible = false;
            CourseNameLabel.Visible = false;
            CourseNameTextBox.Visible = false;
            ShowSubjectsInCourselistBox.Visible = false;
            ViewStudentsInCourseButton.Visible = false;
            labelCourseName.Visible = false;
            textBoxCourseName.Visible = false;
            ShowCoursesWithSubjectslistBox.Visible = false;
            ViewCoursesWithSubjectsbutton.Visible = false;
            ShowSubjectsByAcademyNameListBox.Visible = false;
            ViewAllSubjectsListBox.Visible= false;
        }

        private void GetSubjectsByAcademyNameButton_Click(object sender, EventArgs e)
        {
            AcademyNamelabel.Show();
            AcademyNameTextBox.Show();
            ShowSubjectsByAcademyNameListBox.Show();
            ViewSubjectsByAcademyNameButton.Show();
        }

        private void GetSubjectsInCourseButton_Click(object sender, EventArgs e)
        {
            CourseNameLabel.Show();
            CourseNameTextBox.Show();
            ShowSubjectsInCourselistBox.Show();
            ViewStudentsInCourseButton.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            labelCourseName.Show();
            textBoxCourseName.Show();
            ShowCoursesWithSubjectslistBox.Show();
            ViewCoursesWithSubjectsbutton.Show();
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void ViewStudentsByAcademyNameButton_Click(object sender, EventArgs e)
        {

        }

        private async void ViewSubjectsByAcademyNameButton_Click(object sender, EventArgs e)
        {
            string academyName = AcademyNameTextBox.Text;
            List<Subject> subjects = await subjectController.GetSubjectsByAcademyName(academyName);
            foreach (var item in subjects)
            {
                ShowCoursesWithSubjectslistBox.Items.Add(item.Name);
            }
        }

        private async void ViewCoursesWithSubjectsbutton_Click(object sender, EventArgs e)
        {
            string courseName = textBoxCourseName.Text;
            var subject = await subjectController.GetCourseWithSubjects(courseName);
            ShowCoursesWithSubjectslistBox.Items.Add(subject.Name);
        }

        private async void ViewStudentsInCourseButton_Click(object sender, EventArgs e)
        {
            string courseName = CourseNameTextBox.Text;
            var subject = await subjectController.GetSubjectInCourse(courseName);
            ShowCoursesWithSubjectslistBox.Items.Add(subject.Name);

        }

        private async void ViewAllSubjectsButton_Click(object sender, EventArgs e)
        {
            ViewAllSubjectsListBox.Show();
            List<Subject> subjects = await subjectController.GetAllSubjects();
            foreach (var item in subjects)
            {
                ViewAllSubjectsListBox.Items.Add(item);
            }
        }
    }
}
