using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace Hotel_Management_System
{
    public partial class Reception : Form
    {
        public Reception()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 Form = new Form1();
            Form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Please enter both email and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Connection string from configuration
            string connectionString = ConfigurationHelper.GetConnectionString();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to check if the entered email and password match any employee in the database
                    string query = "SELECT COUNT(*) FROM dbo.Emp WHERE email = @email AND password = @password";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@email", textBox1.Text);
                    command.Parameters.AddWithValue("@password", textBox2.Text);

                    int userCount = (int)command.ExecuteScalar();

                    if (userCount > 0)
                    {
                        // If the login is successful, show the Room form and hide the current Reception form
                        Room roomForm = new Room();
                        roomForm.Show();
                        this.Hide(); // Hide the Reception form
                    }
                    else
                    {
                        // If the login fails, show an error message
                        MessageBox.Show("Invalid email or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    }

