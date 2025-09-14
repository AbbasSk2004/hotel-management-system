using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hotel_Management_System
{
    public partial class Statistic : Form
    {
        private string connectionString = ConfigurationHelper.GetConnectionString();
        private SqlConnection connection;

        private Label lblTotalRevenue;
        private Label lblCustomerCount;
        private Label lblAvailableRooms;
        private Label lblOccupiedRooms;
        private Label lblTotalRooms;
        private Label lblEmployeeCount;

        public Statistic()
        {
            InitializeComponent();
        }

        private void Statistic_Load(object sender, EventArgs e)
        {
            connection = new SqlConnection(connectionString);

            // Create and display statistics layout
            CreateStatisticsLayout();

            // Load statistics from the database
            LoadStatistics();
        }

        private void CreateStatisticsLayout()
        {
            // Create a TableLayoutPanel for statistics
            TableLayoutPanel statsPanel = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 6,
                Size = new Size(500, 250), // Set a fixed size
                Anchor = AnchorStyles.None, // Prevent full expansion
                Location = new Point((this.ClientSize.Width - 400) / 2, (this.ClientSize.Height - 250) / 2), // Center it
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                BackColor = Color.White
            };

            // Keep existing UI elements (Do NOT clear controls)
            this.Controls.Add(statsPanel);

            // Configure column widths
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            statsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Configure row heights
            for (int i = 0; i < 6; i++)
            {
                statsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Fixed row height
            }

            // Add header labels
            AddStyledLabel(statsPanel, "Total Revenue:", 0, 0, ContentAlignment.MiddleRight);
            AddStyledLabel(statsPanel, "Total Customers:", 1, 0, ContentAlignment.MiddleRight);
            AddStyledLabel(statsPanel, "Available Rooms:", 2, 0, ContentAlignment.MiddleRight);
            AddStyledLabel(statsPanel, "Occupied Rooms:", 3, 0, ContentAlignment.MiddleRight);
            AddStyledLabel(statsPanel, "Total Rooms:", 4, 0, ContentAlignment.MiddleRight);
            AddStyledLabel(statsPanel, "Total Employees:", 5, 0, ContentAlignment.MiddleRight);

            // Add value labels
            lblTotalRevenue = AddStyledLabel(statsPanel, "Loading...", 0, 1, ContentAlignment.MiddleLeft);
            lblCustomerCount = AddStyledLabel(statsPanel, "Loading...", 1, 1, ContentAlignment.MiddleLeft);
            lblAvailableRooms = AddStyledLabel(statsPanel, "Loading...", 2, 1, ContentAlignment.MiddleLeft);
            lblOccupiedRooms = AddStyledLabel(statsPanel, "Loading...", 3, 1, ContentAlignment.MiddleLeft);
            lblTotalRooms = AddStyledLabel(statsPanel, "Loading...", 4, 1, ContentAlignment.MiddleLeft);
            lblEmployeeCount = AddStyledLabel(statsPanel, "Loading...", 5, 1, ContentAlignment.MiddleLeft);
        }


        private Label AddStyledLabel(TableLayoutPanel panel, string text, int row, int col, ContentAlignment alignment)
        {
            Label label = new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = alignment,
                Font = new Font("Arial", 12, FontStyle.Regular),
                Margin = new Padding(10),
                BackColor = col == 0 ? Color.LightSteelBlue : Color.WhiteSmoke
            };

            if (col == 0)
            {
                label.Font = new Font("Arial", 12, FontStyle.Bold);
            }

            panel.Controls.Add(label, col, row);
            return label;
        }

        private void LoadStatistics()
        {
            try
            {
                connection.Open();

                lblTotalRevenue.Text = "$" + GetTotalRevenue().ToString("N2");
                lblCustomerCount.Text = GetCustomerCount().ToString();
                lblAvailableRooms.Text = GetRoomCountByStatus("Available").ToString();
                lblOccupiedRooms.Text = GetRoomCountByStatus("Booked").ToString();

                int totalRooms = GetRoomCountByStatus("Available") + GetRoomCountByStatus("Booked");
                lblTotalRooms.Text = totalRooms.ToString();

                lblEmployeeCount.Text = GetEmployeeCount().ToString();

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message);
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        private decimal GetTotalRevenue()
        {
            string query = "SELECT COALESCE(SUM(Cost), 0) FROM dbo.Booking";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                object result = command.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }
        }

        private int GetCustomerCount()
        {
            string query = "SELECT COUNT(*) FROM dbo.Customer";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private int GetRoomCountByStatus(string status)
        {
            string query = "SELECT COUNT(*) FROM dbo.Room WHERE RStatus = @Status";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Status", status);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private int GetEmployeeCount()
        {
            string query = "SELECT COUNT(*) FROM dbo.Emp";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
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

        private void label6_Click(object sender, EventArgs e)
        {
            Statistic statisticForm = new Statistic();
            statisticForm.Show();
            this.Hide();
        }
    }
}

