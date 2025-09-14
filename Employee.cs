using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel_Management_System
{
    public partial class Employee : Form
    {
        // Connection string from configuration
        private string connectionString = ConfigurationHelper.GetConnectionString();

        // DataTable to hold employee data
        private DataTable employeeTable = new DataTable();

        public Employee()
        {
            InitializeComponent();
            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT id, username, email, gender, password, phone, address FROM dbo.Emp";
                    var adapter = new SqlDataAdapter(query, connection);

                    // Clear previous data
                    employeeTable.Clear();

                    // Fill the DataTable with data from database
                    adapter.Fill(employeeTable);

                    // Bind the DataTable to DataGridView
                    dataGridView1.DataSource = employeeTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employee data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







        /*  private void butto_Click(object sender, EventArgs e)
          {
              try
              {
                  // Ensure a row is selected
                  if (dataGridView1.CurrentRow == null)
                  {
                      MessageBox.Show("Please select an employee to delete", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                      return;
                  }

                  // Get the ID of the selected employee
                  int employeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

                  // Confirm deletion
                  DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete",
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                  if (result == DialogResult.Yes)
                  {
                      using (SqlConnection connection = new SqlConnection(connectionString))
                      {
                          connection.Open();

                          // Delete the employee
                          string query = "DELETE FROM dbo.Emp WHERE id = @id";

                          SqlCommand command = new SqlCommand(query, connection);
                          command.Parameters.AddWithValue("@id", employeeId);

                          int rowsAffected = command.ExecuteNonQuery();

                          if (rowsAffected > 0)
                          {
                              MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                              ClearInputFields();
                              LoadEmployeeData();
                          }
                          else
                          {
                              MessageBox.Show("Failed to delete employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                          }
                      }
                  }
              }
              catch (Exception ex)
              {
                  MessageBox.Show("Error deleting employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
              }
          }*/

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    // Get the selected row
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Fill the input fields with data from the selected row
                    textBox1.Text = row.Cells["username"].Value.ToString();
                    textBox2.Text = row.Cells["email"].Value.ToString();
                    comboBox1.Text = row.Cells["gender"].Value.ToString();
                    textBox3.Text = row.Cells["password"].Value.ToString();
                    textBox4.Text = row.Cells["phone"].Value.ToString();
                    textBox5.Text = row.Cells["address"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting row: " + ex.Message, "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1; // Reset the ComboBox selection
            textBox1.Focus();
        }

        // Wire up the buttons in the Designer.cs file or using this approach


        private void label7_Click(object sender, EventArgs e)
        {
            // Your existing code
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
                {
                    MessageBox.Show("Please fill all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Insert new employee
                    string query = "INSERT INTO dbo.Emp (username, email, gender, password, phone, address) " +
                                   "VALUES (@username, @email, @gender, @password, @phone, @address)";

                    SqlCommand command = new SqlCommand(query, connection);


                    command.Parameters.AddWithValue("@username", textBox1.Text);
                    command.Parameters.AddWithValue("@email", textBox2.Text);
                    command.Parameters.AddWithValue("@gender", comboBox1.Text);
                    command.Parameters.AddWithValue("@password", textBox3.Text);
                    command.Parameters.AddWithValue("@phone", textBox4.Text);
                    command.Parameters.AddWithValue("@address", textBox5.Text);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        LoadEmployeeData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select an employee to update", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the ID of the selected employee
                int employeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

                // Validate input fields
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox4.Text))
                {
                    MessageBox.Show("Please fill all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Update employee information in the database
                    string query = "UPDATE dbo.Emp SET username = @username, email = @email, gender = @gender, " +
                                   "password = @password, phone = @phone, address = @address WHERE id = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", employeeId);
                    command.Parameters.AddWithValue("@username", textBox1.Text);
                    command.Parameters.AddWithValue("@email", textBox2.Text);
                    command.Parameters.AddWithValue("@gender", comboBox1.SelectedItem?.ToString() ?? ""); // Get selected value from ComboBox
                    command.Parameters.AddWithValue("@password", textBox3.Text);
                    command.Parameters.AddWithValue("@phone", textBox4.Text);
                    command.Parameters.AddWithValue("@address", textBox5.Text);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Employee updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        LoadEmployeeData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    // Get the selected row
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Fill the input fields with data from the selected row
                    textBox1.Text = row.Cells["username"].Value.ToString();
                    textBox2.Text = row.Cells["email"].Value.ToString();
                    comboBox1.SelectedItem = row.Cells["gender"].Value.ToString(); // Set ComboBox value
                    textBox3.Text = row.Cells["password"].Value.ToString();
                    textBox4.Text = row.Cells["phone"].Value.ToString();
                    textBox5.Text = row.Cells["address"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting row: " + ex.Message, "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select an employee to delete", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the ID of the selected employee
                int employeeId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

                // Confirm deletion
                DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Delete the employee
                        string query = "DELETE FROM dbo.Emp WHERE id = @id";

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", employeeId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Employee deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearInputFields();
                            LoadEmployeeData();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting employee: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Employee_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Room roomForm = new Room();
            roomForm.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

            Customer customerForm = new Customer();
            customerForm.Show();
            this.Hide();

        }

        private void label4_Click(object sender, EventArgs e)
        {

            Booking bookingForm = new Booking();
            bookingForm.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Employee employeeForm = new Employee();
            employeeForm.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Statistic statisticForm = new Statistic();
            statisticForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }
    }
}
