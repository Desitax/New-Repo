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
    public partial class CourseForm : Form
    {
        private AcademyContext context;
        CourseController courseController;
        public CourseForm()
        {
            context = new AcademyContext();
            courseController = new CourseController(context);
            InitializeComponent();
        }

        private void CorseNameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string name = CorseNameTextBox.Text;
            DateTime startDate = dateTimePicker1.Value;
            DateTime endDate = dateTimePicker2.Value;
            int id = int.Parse(AcademyIdTextBox.Text);
            courseController.AddCourse(name, startDate, endDate, id);
            MessageBox.Show("Course was added successfully!");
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

        private void CourseForm_Load(object sender, EventArgs e)
        {

        }
    }
}
