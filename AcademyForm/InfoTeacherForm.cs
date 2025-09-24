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
    public partial class InfoTeacherForm : Form
    {
        private AcademyContext context;
        TeacherController teacherController;
        public InfoTeacherForm()
        {
            context = new AcademyContext();
            teacherController = new TeacherController(context);
            InitializeComponent();
        }

        private void InfoTeacherForm_Load(object sender, EventArgs e)
        {
            ViewAllTeachersListBox.Visible = false;
            MinYearslabel.Visible = false;
            MinYearsTextBox.Visible = false;
            ShowTeachersMinExListBox.Visible = false;
            ViewTeachersMinExButton.Visible = false;
            AcademyIdlabel.Visible = false;
            IdtextBox.Visible = false;
            ShowTeacherInAcademylistBox.Visible = false;
            ViewTeacherInAcademybutton.Visible = false;
        }

        private void GetTeachersWithExperienceButton_Click(object sender, EventArgs e)
        {
            MinYearslabel.Show();
            MinYearsTextBox.Show();
            ShowTeachersMinExListBox.Show();
            ViewTeachersMinExButton.Show();
        }

        private void GetTeacherInAcademybutton_Click(object sender, EventArgs e)
        {
            AcademyIdlabel.Show();
            IdtextBox.Show();
            ShowTeacherInAcademylistBox.Show();
            ViewTeacherInAcademybutton.Show();
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private async void ViewAllTeachersButton_Click(object sender, EventArgs e)
        {
            ViewAllTeachersListBox.Show();
            List<Teacher> teachers = await teacherController.GetAllTeachers();
            foreach (var item in teachers)
            {
                ViewAllTeachersListBox.Items.Add($"{item.Name} {item.Surname} {item.Age} {item.City}");
            }
        }

        private async void ViewTeachersMinExButton_Click(object sender, EventArgs e)
        {
            int minYears = int.Parse(MinYearsTextBox.Text);
            List<Teacher> teachers = await teacherController.GetTeachersWithExperience(minYears);
            foreach (var item in teachers)
            {
                ShowTeachersMinExListBox.Items.Add(item.Name);
            }
        }

        private async void ViewTeacherInAcademybutton_Click(object sender, EventArgs e)
        {
            int academyId = int.Parse(MinYearsTextBox.Text);
            var teacher = await teacherController.GetTeacherInAcademyById(academyId);
            ShowTeacherInAcademylistBox.Items.Add(teacher.Name);
        }
    }
}
