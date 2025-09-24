using AcademyProject.Core;
using AcademyProject.Data;
//using AcademyProject.Data.Migrations;
using AcademyProject.Data.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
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
    public partial class InfoAcademyForm : Form
    {
        private AcademyContext context;
        AcademyController academyController;
        public InfoAcademyForm()
        {
            context = new AcademyContext();
            academyController = new AcademyController(context);
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            ViewAcademiesListBox.Show();
            List<string> academies = await academyController.GetAllAcademies();
            foreach (var item in academies)
            {
                ViewAcademiesListBox.Items.Add(item);
            }

        }

        private void InfoAcademyForm_Load(object sender, EventArgs e)
        {
            ViewAcademiesListBox.Visible = false;
            Namelabel.Visible = false;
            NameTextBox.Visible = false;
            AcademyByNamelistBox.Visible = false;
            ViewAcademyByNamebutton.Visible = false;
            ViewAcademyByCitybutton.Visible = false;
            AcademyVitylabel.Visible = false;
            CityTextBox.Visible = false;
            AcademyCitylistBox.Visible = false;

        }

        private void FindAcademyByNamebutton_Click(object sender, EventArgs e)
        {
            Namelabel.Show();
            NameTextBox.Show();
            AcademyByNamelistBox.Show();
            ViewAcademyByNamebutton.Show();
        }

        private void ViewAcademyByNamebutton_Click(object sender, EventArgs e)
        {

        }

        private async void ViewAcademyByNamebutton_Click_1(object sender, EventArgs e)
        {
            string name = NameTextBox.Text;
            var academy = await academyController.GetAcademyByName(name);
            AcademyByNamelistBox.Items.Add($"{academy.Name} {academy.City} {academy.YearEstablished}");

        }

        private void button3_Click(object sender, EventArgs e)
        {
            ViewAcademyByCitybutton.Show();
            AcademyVitylabel.Show();
            CityTextBox.Show();
            AcademyCitylistBox.Show();
        }

        private async void ViewAcademyByCitybutton_Click(object sender, EventArgs e)
        {
            string city = CityTextBox.Text;
            var academy = await academyController.GetAcademyByCity(city);
            AcademyCitylistBox.Items.Add(academy.Name);
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
