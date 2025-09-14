using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class Admin : Form
    {
        private Form1 form1;
        public Admin(Form1 form)
        {
            InitializeComponent();
            this.form1 = form;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            form1.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text; 
            string password = textBox2.Text; 

            var (adminUsername, adminPassword) = ConfigurationHelper.GetAdminCredentials();
            if (username == adminUsername && password == adminPassword)
            {
                

               
                Room roomForm = new Room();
                roomForm.Show();

                this.Hide(); 
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
        
    }
    }
}
