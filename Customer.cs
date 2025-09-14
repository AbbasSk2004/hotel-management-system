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

namespace Hotel_Management_System
{
    public partial class Customer : Form
    {
        // Connection string from configuration
        private string connectionString = ConfigurationHelper.GetConnectionString();

        // DataTable to hold customer data
        private DataTable customerTable = new DataTable();

        public Customer()
        {
            InitializeComponent();
            LoadCustomerData();

        }
        private void Customer_Load(object sender, EventArgs e)
        {

        }


        private void LoadCustomerData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT id, name, email, phone, gender, dob FROM dbo.Customer";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    // Clear previous data
                    customerTable.Clear();

                    // Fill the DataTable with data from database
                    adapter.Fill(customerTable);

                    // Bind the DataTable to DataGridView
                    dataGridView1.DataSource = customerTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsCustomerAgeValid(DateTime dob)
        {
            // Check if customer is at least 18 years old
            int age = DateTime.Today.Year - dob.Year;

            // Adjust age if birthday hasn't occurred yet this year
            if (dob.Date > DateTime.Today.AddYears(-age))
                age--;

            return age >= 18;
        }

        private void button2_Click(object sender, EventArgs e) // Add button
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(textBox3.Text) || comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get date of birth from date picker
                DateTime dob = dateTimePicker1.Value;

                // Validate age
                if (!IsCustomerAgeValid(dob))
                {
                    MessageBox.Show("Customer must be at least 18 years old.", "Age Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Insert new customer
                    string query = "INSERT INTO dbo.Customer (name, email, phone, gender, dob) " +
                                   "VALUES (@name, @email, @phone, @gender, @dob)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@name", textBox1.Text);
                    command.Parameters.AddWithValue("@email", textBox2.Text);
                    command.Parameters.AddWithValue("@phone", textBox3.Text);
                    command.Parameters.AddWithValue("@gender", comboBox1.SelectedItem?.ToString() ?? "");
                    command.Parameters.AddWithValue("@dob", dob);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        LoadCustomerData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e) // Edit button
        {
            try
            {
                // Ensure a row is selected
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer to update", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate input
                if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) ||
                    string.IsNullOrEmpty(textBox3.Text) || comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please fill all required fields", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get date of birth from date picker
                DateTime dob = dateTimePicker1.Value;

                // Validate age
                if (!IsCustomerAgeValid(dob))
                {
                    MessageBox.Show("Customer must be at least 18 years old.", "Age Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the ID of the selected customer
                int customerId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Update customer information
                    string query = "UPDATE dbo.Customer SET name = @name, email = @email, phone = @phone, " +
                                   "gender = @gender, dob = @dob WHERE id = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", customerId);
                    command.Parameters.AddWithValue("@name", textBox1.Text);
                    command.Parameters.AddWithValue("@email", textBox2.Text);
                    command.Parameters.AddWithValue("@phone", textBox3.Text);
                    command.Parameters.AddWithValue("@gender", comboBox1.SelectedItem?.ToString() ?? "");
                    command.Parameters.AddWithValue("@dob", dob);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputFields();
                        LoadCustomerData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e) // Delete button
        {
            try
            {
                // Ensure a row is selected
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select a customer to delete", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                int customerId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);


                DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();


                        string query = "DELETE FROM dbo.Customer WHERE id = @id";

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@id", customerId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearInputFields();
                            LoadCustomerData();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete customer", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ClearInputFields()
        {

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
            textBox1.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {

                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                    textBox1.Text = row.Cells["name"].Value.ToString();
                    textBox2.Text = row.Cells["email"].Value.ToString();
                    textBox3.Text = row.Cells["phone"].Value.ToString();


                    string gender = row.Cells["gender"].Value?.ToString() ?? "";
                    comboBox1.SelectedItem = gender;


                    if (row.Cells["dob"].Value != DBNull.Value)
                    {
                        dateTimePicker1.Value = Convert.ToDateTime(row.Cells["dob"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting row: " + ex.Message, "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
