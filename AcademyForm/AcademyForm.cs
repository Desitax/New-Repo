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
    public partial class AcademyForm : Form
    {
        private AcademyContext context;
        AcademyController academyController;

        public AcademyForm()
        {
            context = new AcademyContext();
            academyController =new AcademyController(context);
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void AcademyAdd_Click(object sender, EventArgs e)
        {
            string name = AcademyNametextBox.Text;
            string city = AcademyCitytextBox.Text;
            int year = int.Parse(YeartextBox.Text);
            academyController.AddAcademy(name, city, year);
            MessageBox.Show("Academy was added successfully!");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ExitButton_Click(object sender, EventArgs e)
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

        private void AcademyForm_Load(object sender, EventArgs e)
        {

        }
    }
}
