namespace Hotel_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Reception receptionForm = new Reception();
            receptionForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin adminForm = new Admin(this);
            adminForm.Show();
            this.Hide();
        }
    }
}
