using Microsoft.VisualBasic.Logging;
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
    public partial class Room : Form
    {
        // Connection string from configuration
        private string connectionString = ConfigurationHelper.GetConnectionString();

        public Room()
        {
            InitializeComponent();
            DisplayRooms();
            FillRoomTypeComboBox();
            FillRoomStatusComboBox();
            FillRoomSizeComboBox();
        }

        private void DisplayRooms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT RNum, RType, RStatus, RSize, Price FROM dbo.Room";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Bind the DataTable to the DataGridView
                    dataGridView1.DataSource = dt;

                    // Change column headers to user-friendly names
                    dataGridView1.Columns["RNum"].HeaderText = "Room Number";
                    dataGridView1.Columns["RType"].HeaderText = "Type";
                    dataGridView1.Columns["RStatus"].HeaderText = "Status";
                    dataGridView1.Columns["RSize"].HeaderText = "Size";
                    dataGridView1.Columns["Price"].HeaderText = "Price";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error displaying rooms: " + ex.Message);
            }
        }

        private void FillRoomTypeComboBox()
        {
            try
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("Standard");
                comboBox1.Items.Add("Deluxe");
                comboBox1.Items.Add("Suite");
                comboBox1.Items.Add("Executive");
                comboBox1.Items.Add("Presidential");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room types: " + ex.Message);
            }
        }

        private void FillRoomStatusComboBox()
        {
            try
            {
                comboBox2.Items.Clear();
                comboBox2.Items.Add("Available");
                comboBox2.Items.Add("Occupied");
                comboBox2.Items.Add("Under Maintenance");
                comboBox2.Items.Add("Reserved");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room statuses: " + ex.Message);
            }
        }

        private void FillRoomSizeComboBox()
        {
            try
            {
                comboBox3.Items.Clear();
                comboBox3.Items.Add("Single");
                comboBox3.Items.Add("Double");
                comboBox3.Items.Add("Triple");
                comboBox3.Items.Add("Quad");
                comboBox3.Items.Add("King");
                comboBox3.Items.Add("Queen");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room sizes: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            textBox2.Text = "";
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Statistic statisticForm = new Statistic();
            statisticForm.Show();
            this.Hide();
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

        // Add Button
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox1.Text) || comboBox1.SelectedIndex == -1 ||
                    comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 ||
                    string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO dbo.Room (RNum, RType, RStatus, RSize, Price) VALUES (@RNum, @RType, @RStatus, @RSize, @Price)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RNum", int.Parse(textBox1.Text));
                        cmd.Parameters.AddWithValue("@RType", comboBox1.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@RStatus", comboBox2.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@RSize", comboBox3.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@Price", int.Parse(textBox2.Text));

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Room added successfully!");
                DisplayRooms();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding room: " + ex.Message);
            }
        }

        // Edit Button
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox1.Text) || comboBox1.SelectedIndex == -1 ||
                    comboBox2.SelectedIndex == -1 || comboBox3.SelectedIndex == -1 ||
                    string.IsNullOrEmpty(textBox2.Text))
                {
                    MessageBox.Show("Please select a room to edit.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE dbo.Room SET RType = @RType, RStatus = @RStatus, RSize = @RSize, Price = @Price WHERE RNum = @RNum";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RNum", int.Parse(textBox1.Text));
                        cmd.Parameters.AddWithValue("@RType", comboBox1.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@RStatus", comboBox2.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@RSize", comboBox3.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@Price", int.Parse(textBox2.Text));

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Room updated successfully!");
                            DisplayRooms();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("No room found with that number.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating room: " + ex.Message);
            }
        }

        // Delete Button
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBox1.Text))
                {
                    MessageBox.Show("Please select a room to delete.");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to delete this room?", "Confirmation",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM dbo.Room WHERE RNum = @RNum";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@RNum", int.Parse(textBox1.Text));

                            int result = cmd.ExecuteNonQuery();

                            if (result > 0)
                            {
                                MessageBox.Show("Room deleted successfully!");
                                DisplayRooms();
                                ClearFields();
                            }
                            else
                            {
                                MessageBox.Show("No room found with that number.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting room: " + ex.Message);
            }
        }

        // Search Button
       

        // When a cell in the DataGridView is clicked
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0) // Make sure a valid row is clicked
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Display values in respective fields
                    textBox1.Text = row.Cells["RNum"].Value.ToString();

                    // Set the selected item in comboboxes
                    string roomType = row.Cells["RType"].Value?.ToString() ?? "";
                    string roomStatus = row.Cells["RStatus"].Value?.ToString() ?? "";
                    string roomSize = row.Cells["RSize"].Value?.ToString() ?? "";

                    comboBox1.SelectedItem = roomType;
                    comboBox2.SelectedItem = roomStatus;
                    comboBox3.SelectedItem = roomSize;

                    textBox2.Text = row.Cells["Price"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting row data: " + ex.Message);
            }
        }

        // Assuming there may be a Form_Load event
        private void Room_Load(object sender, EventArgs e)
        {
            DisplayRooms();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }
    }
}