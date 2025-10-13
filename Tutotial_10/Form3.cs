using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    public partial class Form3 : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Tutotial_10\\Tutorial10DB.mdf;Integrated Security=True";

        public Form3()
        {
            InitializeComponent();
        }

        private void btnFill1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"SELECT o.OrderID, o.CustID, c.Name as CustomerName, o.OrderAmount, o.PaymentMode 
                                     FROM Orders o INNER JOIN Customer c ON o.CustID = c.CustID";
                    SqlDataAdapter adp = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvData.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filling data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}