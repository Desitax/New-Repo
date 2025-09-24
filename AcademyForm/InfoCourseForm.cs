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
    public partial class InfoCourseForm : Form
    {
        private AcademyContext context;
        CourseController courseController;
        public InfoCourseForm()
        {
            context = new AcademyContext();
            courseController = new CourseController(context);
            InitializeComponent();
        }

        private void InfoCourseForm_Load(object sender, EventArgs e)
        {
            ViewCoursesListBox.Visible = false;
            ViewCoursesByAcademyListBox.Visible = false;
            ViewMinStudentslistBox.Visible = false;
            ViewAverageGradeListBox.Visible = false;
            ViewCoursesByAcademyButton.Visible = false;
            ViewCoursesByMinGradeButton.Visible = false;
            ViewAverageGradeButton.Visible = false;
            AcademyNameLabel.Visible = false;
            MinCountLabel.Visible = false;
            AverageLabel.Visible = false;
            AcademyNameTextbox.Visible = false;
            ViewMinCountTextBox.Visible = false;
            CourseNameTextBox.Visible = false;
        }

        private void CoursesByAcademyButton_Click(object sender, EventArgs e)
        {
            AcademyNameLabel.Show();
            AcademyNameTextbox.Show();
            ViewCoursesByAcademyButton.Show();
            ViewCoursesByAcademyListBox.Show();
        }

        private void ViewCoursesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ViewCoursesByAcademyListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void AverageGradeButton_Click(object sender, EventArgs e)
        {
            AverageLabel.Show();
            ViewAverageGradeListBox.Show();
            ViewAverageGradeButton.Show();
            CourseNameTextBox.Show();
        }

        private void MinStudentsButton_Click(object sender, EventArgs e)
        {
            MinCountLabel.Show();
            ViewMinCountTextBox.Show();
            ViewMinStudentslistBox.Show();
            ViewCoursesByMinGradeButton.Show();
        }

        private async void ViewCoursesByAcademyButton_Click(object sender, EventArgs e)
        {
            string name = AcademyNameTextbox.Text;
            List<Course> courses = await courseController.GetCoursesByAcademy(name);
            foreach (var item in courses)
            {
                ViewCoursesByAcademyListBox.Items.Add(item.Name);
            }
        }

        private async void ViewAverageGradeButton_Click(object sender, EventArgs e)
        {
            string name = CourseNameTextBox.Text;
            double grade = await courseController.GetAverageGradeByCourseName(name);
            ViewAverageGradeListBox.Items.Add(grade);
        }

        private async void ViewCoursesByMinGradeButton_Click(object sender, EventArgs e)
        {
            int count = int.Parse(ViewMinCountTextBox.Text);
            List<Course> courses = await courseController.GetCoursesWithStudentCount(count);
            foreach (var item in courses)
            {
                ViewMinStudentslistBox.Items.Add(item.Name);
            }
        }

        private async void ViewCoursesButton_Click(object sender, EventArgs e)
        {
            ViewCoursesListBox.Show();
            List<Course> courses = await courseController.GetAllCourses();
            foreach (var item in courses)
            {
                ViewCoursesListBox.Items.Add(item);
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
