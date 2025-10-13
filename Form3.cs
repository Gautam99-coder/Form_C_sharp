using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5
{
    public partial class Form3 : Form
    {
        string conString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Studentdata.mdf;Integrated Security=True";

        public Form3()
        {
            InitializeComponent();
        }

        // Load data into DataGridView on button click
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conString))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT id,name,age FROM Register ", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind DataTable to DataGridView
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // You can add code here if you want to handle row clicks
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
