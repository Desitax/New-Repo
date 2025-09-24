namespace AcademyForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(AddDate.Checked)
            {
                AddForm add = new AddForm();
                this.Hide();
                add.Show();
            }
            else if(ShowInfo.Checked)
            {
               InfoForm info = new InfoForm();
                this.Hide();
                info.Show();
            }
        }

        private void AddDate_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ShowInfo_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
