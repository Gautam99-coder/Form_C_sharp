using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5
{
    public partial class Form1 : Form
    {
        string gender;
        string connectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;" +
            "AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Studentdata.mdf;" +
            "Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate before inserting
            if (string.IsNullOrWhiteSpace(name.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(password.Text) ||
                branch_box.SelectedItem == null ||
                city_box.SelectedItem == null ||
                string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please fill in all the fields before registering.", "Validation Error");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string query = @"INSERT INTO register 
                                     (Name, Email, [Password], Branch, City, Gender) 
                                     VALUES (@Name, @Email, @Password, @Branch, @City, @Gender)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", email.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", password.Text.Trim());
                        cmd.Parameters.AddWithValue("@Branch", branch_box.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@City", city_box.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@Gender", gender);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registered Successfully!!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error");
                }
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            gender = "male";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            gender = "female";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void insertBtn_Click(object sender, EventArgs e)
        {

        }
    }
}
