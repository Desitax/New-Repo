using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AcademyProject.Core;
using AcademyProject.Data;

namespace AcademyForm
{
    public partial class AddForm : Form
    {
        private AcademyContext context = new AcademyContext();
        private AcademyController academyController;
        private CourseController courseController;
        private StudentController studentController;
        private SubjectController subjectController;
        private TeacherController teacherController;

        public AddForm()
        {
            courseController = new CourseController(context);
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void Menu_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void AddForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AcademyForm form = new AcademyForm();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CourseForm courseForm = new CourseForm();
            courseForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SubjectForm subjectFom = new SubjectForm();
            subjectFom.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TeacherForm teacherForm=new TeacherForm();
            teacherForm.Show();
            this.Hide();
        }
    }
}
