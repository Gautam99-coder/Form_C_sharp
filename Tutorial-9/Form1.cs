using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_9
{
    public partial class Form1 : Form
    {
        // Use your LocalDB file (you already had this path)
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\gthar\source\repos\Gautam_23SOEIT11603_LL5\Studentdata.mdf;Integrated Security=True";

        // currently selected student's Id (0 = none)
        private int selectedId = 0;

        public Form1()
        {
            InitializeComponent();

            // Wire up event handlers simply and explicitly
            this.Load += Form1_Load;

            button1.Click += ViewButton_Click;    // View
            button2.Click += ResetButton_Click;   // Reset
            button3.Click += AddButton_Click;     // Add
            button4.Click += UpdateButton_Click;  // Update
            button5.Click += DeleteButton_Click;  // Delete

            dataGridView1.CellClick += DataGridView1_CellClick;

            // UI choices
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        // (Designer referenced this click) keep a no-op or remove reference from designer
        private void label1_Click(object sender, EventArgs e)
        {
            // intentionally left blank
        }

        // --- Button handlers (simple, direct) ---

        private void ViewButton_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            const string query = @"
                INSERT INTO students (Name, Course, dob, [address], mob)
                VALUES (@Name, @Course, @dob, @address, @mob)";

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@Course", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@dob", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@address", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@mob", textBox5.Text.Trim());

                try
                {
                    con.Open();
                    var rows = cmd.ExecuteNonQuery();
                    MessageBox.Show($"{rows} record(s) added.", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while adding: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a record from the grid to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            const string query = @"
                UPDATE students
                SET Name = @Name,
                    Course = @Course,
                    dob = @dob,
                    [address] = @address,
                    mob = @mob
                WHERE Id = @Id";

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", textBox1.Text.Trim());
                cmd.Parameters.AddWithValue("@Course", textBox2.Text.Trim());
                cmd.Parameters.AddWithValue("@dob", textBox3.Text.Trim());
                cmd.Parameters.AddWithValue("@address", textBox4.Text.Trim());
                cmd.Parameters.AddWithValue("@mob", textBox5.Text.Trim());
                cmd.Parameters.AddWithValue("@Id", selectedId);

                try
                {
                    con.Open();
                    var rows = cmd.ExecuteNonQuery();
                    MessageBox.Show($"{rows} record(s) updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while updating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Please select a record from the grid to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete the selected record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            const string query = "DELETE FROM students WHERE Id = @Id";

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Id", selectedId);

                try
                {
                    con.Open();
                    var rows = cmd.ExecuteNonQuery();
                    MessageBox.Show($"{rows} record(s) deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrid();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // When a grid row is clicked fill the fields
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            // Extract Id safely
            selectedId = 0;
            if (row.Cells["Id"].Value != null)
            {
                int.TryParse(row.Cells["Id"].Value.ToString(), out selectedId);
            }

            textBox1.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            textBox2.Text = row.Cells["Course"].Value?.ToString() ?? string.Empty;
            textBox3.Text = row.Cells["dob"].Value?.ToString() ?? string.Empty;
            textBox4.Text = row.Cells["address"].Value?.ToString() ?? string.Empty;
            textBox5.Text = row.Cells["mob"].Value?.ToString() ?? string.Empty;
        }

        // Load DB data into the DataGridView
        private void LoadGrid()
        {
            const string query = "SELECT Id, Name, Course, dob, [address], mob FROM students ORDER BY Id";

            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(query, con))
            using (var da = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                try
                {
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns["Id"] != null) dataGridView1.Columns["Id"].HeaderText = "ID";
                    if (dataGridView1.Columns["Name"] != null) dataGridView1.Columns["Name"].HeaderText = "Name";
                    if (dataGridView1.Columns["Course"] != null) dataGridView1.Columns["Course"].HeaderText = "Course";
                    if (dataGridView1.Columns["dob"] != null) dataGridView1.Columns["dob"].HeaderText = "DOB";
                    if (dataGridView1.Columns["address"] != null) dataGridView1.Columns["address"].HeaderText = "Address";
                    if (dataGridView1.Columns["mob"] != null) dataGridView1.Columns["mob"].HeaderText = "Contact";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Clear form fields and selection
        private void ResetFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            selectedId = 0;

            if (dataGridView1.DataSource != null)
                dataGridView1.ClearSelection();
        }

        // Simple validation
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Enter Course.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Enter DOB.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Enter Address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Enter Contact.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            var digitsOnly = Regex.Replace(textBox5.Text, @"\D", "");
            if (digitsOnly.Length < 7 || digitsOnly.Length > 15)
            {
                MessageBox.Show("Enter valid contact (7-15 digits).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return false;
            }

            return true;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
