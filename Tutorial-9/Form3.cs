using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_9
{
    public partial class Form3 : Form
    {
        string conString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Tutorial-9\\Database1.mdf;Integrated Security=True";
        public Form3()
        {
            InitializeComponent();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            // Get values from textboxes
            string name = textBox1.Text.Trim();
            string ageText = textBox2.Text.Trim();
            int age;

            // Validation
            if (string.IsNullOrEmpty(name) || !int.TryParse(ageText, out age))
            {
                MessageBox.Show("Please enter a valid Name and Age.");
                return;
            }

            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Profile (Id, name, age) VALUES (@id, @name, @age)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", 1);   // you must track IDs yourself
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@age", age);

                    int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record inserted successfully!");
                            textBox1.Clear();
                            textBox2.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Insert failed.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting data: " + ex.Message);
                }
            }
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
