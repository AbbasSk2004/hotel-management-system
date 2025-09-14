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
    public partial class Booking : Form
    {
        // Connection string from configuration
        private string connectionString = ConfigurationHelper.GetConnectionString();
        private SqlConnection connection;
        private SqlCommand command;
        private SqlDataAdapter adapter;
        private DataTable dataTable;

        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            // Initialize database connection
            connection = new SqlConnection(connectionString);

            // Set date pickers to current date
            dateTimePicker1.MinDate = DateTime.Today;
            dateTimePicker2.MinDate = DateTime.Today.AddDays(1);

            // Load available rooms
            LoadAvailableRooms();

            // Load customers
            LoadCustomers();

            // Load existing bookings
            LoadBookings();
        }

        private void LoadAvailableRooms()
        {
            try
            {
                connection.Open();
                string query = "SELECT RNum, RType, RSize, Price FROM dbo.Room WHERE RStatus = 'Available'";
                adapter = new SqlDataAdapter(query, connection);
                DataTable roomTable = new DataTable();
                adapter.Fill(roomTable);

                // Configure combobox to display room number but store all room data
                comboBox1.DisplayMember = "RNum";
                comboBox1.ValueMember = "RNum";
                comboBox1.DataSource = roomTable;

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms: " + ex.Message);
                connection.Close();
            }
        }

        private void LoadCustomers()
        {
            try
            {
                connection.Open();
                // Updated to match the actual table structure
                string query = "SELECT id, (CAST(id AS VARCHAR) + ' - ' + COALESCE(name, 'Unknown')) AS CustomerDisplay FROM dbo.Customer";
                adapter = new SqlDataAdapter(query, connection);
                DataTable customerTable = new DataTable();
                adapter.Fill(customerTable);

                // Configure combobox to display customer ID and name
                comboBox2.DisplayMember = "CustomerDisplay";
                comboBox2.ValueMember = "id";
                comboBox2.DataSource = customerTable;

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
                connection.Close();
            }
        }

        private void LoadBookings()
        {
            try
            {
                connection.Open();
                // Updated to match the actual table structure
                string query = @"SELECT b.ID, r.RNum, c.id AS CustomerId, c.name AS CustomerName, 
                                b.BDate AS BookingDate, b.EDate AS EndingDate, 
                                b.Cost, r.RType AS RoomType
                                FROM dbo.Booking b
                                JOIN dbo.Room r ON b.RNum = r.RNum
                                JOIN dbo.Customer c ON b.Cid = c.id";

                adapter = new SqlDataAdapter(query, connection);
                dataTable = new DataTable();
                adapter.Fill(dataTable);

                // Bind the data to the DataGridView
                dataGridView1.DataSource = dataTable;

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message);
                connection.Close();
            }
        }

        // Fetch button - Calculate the price
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedValue == null)
                {
                    MessageBox.Show("Please select a room first.");
                    return;
                }

                // Get the selected room's price
                int roomNum = Convert.ToInt32(comboBox1.SelectedValue);
                int roomPrice = GetRoomPrice(roomNum);

                // Calculate number of days
                TimeSpan duration = dateTimePicker2.Value.Date - dateTimePicker1.Value.Date;
                int days = (int)duration.TotalDays;

                if (days < 1)
                {
                    MessageBox.Show("End date must be after booking date.");
                    return;
                }

                // Calculate total cost (base price from configuration + room price)
                decimal basePrice = ConfigurationHelper.GetBasePrice();
                decimal totalCost = (basePrice + roomPrice) * days;

                // Display the result
                textBox1.Text = totalCost.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating price: " + ex.Message);
            }
        }

        private int GetRoomPrice(int roomNum)
        {
            int price = 0;
            try
            {
                connection.Open();
                string query = "SELECT Price FROM dbo.Room WHERE RNum = @RNum";
                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@RNum", roomNum);

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    price = Convert.ToInt32(result);
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting room price: " + ex.Message);
                connection.Close();
            }
            return price;
        }

        // Book button
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (comboBox1.SelectedValue == null || comboBox2.SelectedValue == null || string.IsNullOrEmpty(textBox1.Text))
                {
                    MessageBox.Show("Please fill all fields and calculate the price first.");
                    return;
                }

                // Validate dates
                if (dateTimePicker1.Value.Date < DateTime.Today)
                {
                    MessageBox.Show("Booking date cannot be in the past.");
                    return;
                }

                if (dateTimePicker2.Value.Date <= dateTimePicker1.Value.Date)
                {
                    MessageBox.Show("Ending date must be after booking date.");
                    return;
                }

                // Get values from form
                int roomNum = Convert.ToInt32(comboBox1.SelectedValue);
                int customerId = Convert.ToInt32(comboBox2.SelectedValue);
                DateTime bookingDate = dateTimePicker1.Value.Date;
                DateTime endingDate = dateTimePicker2.Value.Date;
                decimal cost = Convert.ToDecimal(textBox1.Text);

                // Save booking to database
                connection.Open();
                string query = @"INSERT INTO dbo.Booking (RNum, Cid, BDate, EDate, Cost) 
                       VALUES (@RNum, @Cid, @BDate, @EDate, @Cost)";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@RNum", roomNum);
                command.Parameters.AddWithValue("@Cid", customerId);
                command.Parameters.AddWithValue("@BDate", bookingDate);
                command.Parameters.AddWithValue("@EDate", endingDate);
                command.Parameters.AddWithValue("@Cost", cost);

                int result = command.ExecuteNonQuery();

                // Update room status to Booked
                string updateRoomQuery = "UPDATE dbo.Room SET RStatus = 'Booked' WHERE RNum = @RNum";
                command = new SqlCommand(updateRoomQuery, connection);
                command.Parameters.AddWithValue("@RNum", roomNum);
                command.ExecuteNonQuery();

                connection.Close();

                if (result > 0)
                {
                    MessageBox.Show("Booking created successfully!");
                    // Refresh data
                    LoadAvailableRooms();
                    LoadBookings();
                    ClearFields();

                    // Reset the combobox selection
                    if (comboBox1.Items.Count > 0)
                        comboBox1.SelectedIndex = 0;
                    else
                        comboBox1.SelectedIndex = -1; // No items left, clear selection
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating booking: " + ex.Message);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        // Cancel booking button
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a booking to cancel.");
                    return;
                }

                int bookingId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
                int roomNum = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["RNum"].Value);

                // Confirm cancellation
                DialogResult result = MessageBox.Show("Are you sure you want to cancel this booking?",
                                                     "Confirm Cancellation",
                                                     MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    connection.Open();

                    // Delete the booking
                    string deleteQuery = "DELETE FROM dbo.Booking WHERE ID = @ID";
                    command = new SqlCommand(deleteQuery, connection);
                    command.Parameters.AddWithValue("@ID", bookingId);
                    command.ExecuteNonQuery();

                    // Update room status back to Available
                    string updateRoomQuery = "UPDATE dbo.Room SET RStatus = 'Available' WHERE RNum = @RNum";
                    command = new SqlCommand(updateRoomQuery, connection);
                    command.Parameters.AddWithValue("@RNum", roomNum);
                    command.ExecuteNonQuery();

                    connection.Close();

                    MessageBox.Show("Booking cancelled successfully!");

                    // Refresh data
                    LoadAvailableRooms();
                    LoadBookings();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cancelling booking: " + ex.Message);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

    
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        private void ClearFields()
        {
            textBox1.Text = "";
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today.AddDays(1);
            comboBox1.Text = "";
            // Reset combobox selection if it has items
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
            else
                comboBox1.SelectedIndex = -1;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // When a row is clicked, enable the cancel button
            if (e.RowIndex >= 0)
            {
                button4.Enabled = true;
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
    }
}
