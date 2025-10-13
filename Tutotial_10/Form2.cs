using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    public partial class Form2 : Form
    {
        private string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Tutotial_10\\Tutorial10DB.mdf;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form02_Load(object sender, EventArgs e)
        {
            cmbQueryNo.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            lblFrom.Visible = false;
            dtpFrom.Visible = false;
            lblTo.Visible = false;
            dtpTo.Visible = false;
        }

        private void cmbQueryNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbQueryNo.SelectedItem.ToString() == "8")
            {
                lblFrom.Visible = true;
                dtpFrom.Visible = true;
                lblTo.Visible = true;
                dtpTo.Visible = true;
            }
            else
            {
                lblFrom.Visible = false;
                dtpFrom.Visible = false;
                lblTo.Visible = false;
                dtpTo.Visible = false;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbQueryNo.SelectedItem == null)
            {
                MessageBox.Show("Please select a Query No.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string queryNo = cmbQueryNo.SelectedItem.ToString();
            string query = "";

            switch (queryNo)
            {
                case "1":
                    query = @"SELECT o.OrderID, o.CustID, c.Name, c.City, c.State, o.OrderAmount 
                              FROM Customer c INNER JOIN Orders o ON c.CustID = o.CustID";
                    break;
                case "2":
                    query = @"SELECT o.OrderID, o.CustID, c.Name, c.City, c.State, o.OrderAmount 
                              FROM Customer c INNER JOIN Orders o ON c.CustID = o.CustID 
                              WHERE o.OrderAmount > 10000";
                    break;
                case "3":
                    query = @"SELECT c.CustID, c.Name, c.City, c.State, c.Email, c.ContactNo, c.Profession, 
                              SUM(o.OrderAmount) AS TotalOrderAmount 
                              FROM Customer c LEFT JOIN Orders o ON c.CustID = o.CustID 
                              GROUP BY c.CustID, c.Name, c.City, c.State, c.Email, c.ContactNo, c.Profession";
                    break;
                case "4":
                    query = @"SELECT c.CustID, c.Name, YEAR(o.OrderDate) AS Year, MONTH(o.OrderDate) AS Month, 
                              SUM(o.OrderAmount) AS OrderAmount 
                              FROM Customer c INNER JOIN Orders o ON c.CustID = o.CustID 
                              GROUP BY c.CustID, c.Name, YEAR(o.OrderDate), MONTH(o.OrderDate)";
                    break;
                case "5":
                    query = @"SELECT PaymentMode, SUM(OrderAmount) AS TotalOrderAmount 
                              FROM Orders GROUP BY PaymentMode";
                    break;
                case "6":
                    query = @"SELECT PaymentMode, SUM(OrderAmount) AS TotalOrderAmount 
                              FROM Orders WHERE YEAR(OrderDate) = YEAR(GETDATE()) 
                              GROUP BY PaymentMode";
                    break;
                case "7":
                    query = @"SELECT PaymentMode, SUM(OrderAmount) AS TotalOrderAmount 
                              FROM Orders WHERE YEAR(OrderDate) = YEAR(GETDATE()) - 1 
                              GROUP BY PaymentMode";
                    break;
                case "8":
                    query = @"SELECT PaymentMode, SUM(OrderAmount) AS TotalOrderAmount 
                              FROM Orders WHERE OrderDate BETWEEN @FromDate AND @ToDate 
                              GROUP BY PaymentMode";
                    break;
                case "9":
                    // Decide at your level: Display customers with no orders
                    query = @"SELECT c.* FROM Customer c LEFT JOIN Orders o ON c.CustID = o.CustID 
                              WHERE o.OrderID IS NULL";
                    break;
                case "10":
                    // Decide at your level: Display average order amount per payment mode
                    query = @"SELECT PaymentMode, AVG(OrderAmount) AS AverageOrderAmount 
                              FROM Orders GROUP BY PaymentMode";
                    break;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);

                    if (queryNo == "8")
                    {
                        cmd.Parameters.AddWithValue("@FromDate", dtpFrom.Value.Date);
                        cmd.Parameters.AddWithValue("@ToDate", dtpTo.Value.Date.AddDays(1).AddSeconds(-1)); // End of day
                    }

                    SqlDataAdapter adp = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adp.Fill(dt);
                    dgvResults.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing query: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
