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
    public partial class Form2 : Form
    {
        string constring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Tutorial-9\\Database1.mdf;Integrated Security=True";

        private void LoadAllRecords()
        {
            using (SqlConnection con = new SqlConnection(constring))
            {
                try
                {
                    con.Open();
                    string sql = "SELECT id, name, age FROM Profile"; // <-- use your table name
                    SqlDataAdapter da = new SqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
        public Form2()
        {
            InitializeComponent();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string searchText = textBoxSearch.Text.Trim();

            using (SqlConnection con = new SqlConnection(constring))
            {
                try
                {
                    con.Open();

                    // If search box is empty, show all records
                    if (string.IsNullOrEmpty(searchText))
                    {
                        LoadAllRecords();
                        return;
                    }

                    // Use parameterized query to avoid SQL injection
                    // Use LIKE for partial matches. COLLATE makes it case-insensitive if needed.
                    string sql = "SELECT id, name, age FROM Profile WHERE name LIKE @name COLLATE SQL_Latin1_General_CP1_CI_AS";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@name", "%" + searchText + "%");

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No records found for: " + searchText);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Search error: " + ex.Message);
                }
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
