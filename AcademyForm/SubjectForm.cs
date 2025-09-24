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
    public partial class SubjectForm : Form
    {
        private AcademyContext context;
        SubjectController subjectController;
        public SubjectForm()
        {
            context = new AcademyContext();
            subjectController = new SubjectController(context);
            InitializeComponent();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text;
            decimal price=decimal.Parse(PriceTextBox.Text);
            int duration = int.Parse(DurationTextBox.Text);
            subjectController.AddSubject(name,price,duration);
            MessageBox.Show("Subject was added successfully!");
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
