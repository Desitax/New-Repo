using AcademyProject.Core;
using AcademyProject.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AcademyForm
{
    public partial class TeacherForm : Form
    {
        private AcademyContext context;
        TeacherController teacherController;

        public TeacherForm()
        {
            context = new AcademyContext();
            teacherController = new TeacherController(context);
            InitializeComponent();
        }

        private void Addbutton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text;
            string surname = SurnameTextBox.Text;
            int age = int.Parse(AgeTextBox.Text);
            string city = CityTextBox.Text;
            string phoneNumber = PhoneTextBox.Text;
            DateTime dateOfBirth = DatePick.Value;
            int yearsOfTeaching = int.Parse(YearsTextBox.Text);
            int academyId = int.Parse(AcademyIdTextBox.Text);
            int courseId = int.Parse(CourseIdTextBox.Text);
            teacherController.AddTeacher(name, surname, age, city, phoneNumber, dateOfBirth,
                yearsOfTeaching, academyId, courseId);
            MessageBox.Show("Teacher was added successfully!");
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
            AddForm addForm = new AddForm();
            addForm.Close();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            addForm.Show();
            this.Close();
        }
    }
}
