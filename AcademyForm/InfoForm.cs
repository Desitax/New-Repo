using AcademyProject.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AcademyProject.Data.Models;
using AcademyProject.Data;

namespace AcademyForm
{
    public partial class InfoForm : Form
    {
        AcademyContext context;
        private AcademyController academyController;
        private CourseController courseController;
        private StudentController studentController;
        private SubjectController subjectController;
        private TeacherController teacherController;

        public InfoForm()
        {
            context = new AcademyContext();
            courseController = new CourseController(context);
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            InfoAcademyForm infoAcademyForm = new InfoAcademyForm();
            infoAcademyForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            InfoCourseForm infoCourseForm = new InfoCourseForm();
            infoCourseForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            InfoStudentForm infoStudentForm = new InfoStudentForm();
            infoStudentForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            InfoSubjectForm infoSubjectForm = new InfoSubjectForm();
            infoSubjectForm.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            InfoTeacherForm infoTeacherForm = new InfoTeacherForm();    
            infoTeacherForm.Show();
            this.Hide();
        }
    }
}
