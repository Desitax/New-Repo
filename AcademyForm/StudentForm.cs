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

namespace AcademyForm
{
    public partial class StudentForm : Form
    {
        private AcademyContext context;
        StudentController studentController;
        public StudentForm()
        {
            context = new AcademyContext();
            studentController=new StudentController(context);
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm();
            addForm.Show();
            this.Close();
        }
        
        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
            AddForm addForm = new AddForm();
            addForm.Close();
        }

        private void StudentForm_Load(object sender, EventArgs e)
        {

        }

        private void Addbutton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text;
            string surname = SurnameTextBox.Text;
            int age=int.Parse(AgeTextBox.Text);
            string city=CityTextBox.Text;
            DateTime dateOfBirth = StudentDateTimePicker.Value;
            int id = int.Parse(IdTextBox.Text);
            studentController.AddStudent(name,surname,age,city,dateOfBirth,id);
            MessageBox.Show("Student was added successfully!");
        }
    }
}
