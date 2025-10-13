using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\Tutotial_10\\Tutorial10DB.mdf;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCustomerIDs();
            LoadOrders();

            // Default UI state (for new entry)
            txtOrderID.Visible = false;
            lblOrderID.Visible = false;
            btnSearch.Visible = false;
        }

        // ✅ Load Customer IDs into ComboBox
        private void LoadCustomerIDs()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT CustID FROM Customer", con);
                SqlDataReader dr = cmd.ExecuteReader();
                cmbCustomerID.Items.Clear();
                while (dr.Read())
                {
                    cmbCustomerID.Items.Add(dr["CustID"].ToString());
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Customer IDs: " + ex.Message);
            }
        }

        // ✅ Change Customer Name automatically
        private void cmbCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT Name FROM Customer WHERE CustID = @CustID", con);
                cmd.Parameters.AddWithValue("@CustID", cmbCustomerID.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtCustomerName.Text = dr["Name"].ToString();
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching customer name: " + ex.Message);
            }
        }

        // ✅ Load Orders into DataGridView
        private void LoadOrders()
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                    SELECT o.OrderID, o.CustID, c.Name AS CustomerName, 
                           o.OrderAmount, o.PaymentMode 
                    FROM Orders o 
                    INNER JOIN Customer c ON o.CustID = c.CustID", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrders.DataSource = dt;
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        // ✅ Clear all input fields
        private void ClearForm()
        {
            txtOrderID.Clear();
            cmbCustomerID.SelectedIndex = -1;
            txtCustomerName.Clear();
            txtOrderAmount.Clear();
            cmbPaymentMode.SelectedIndex = -1;
            txtRemarks.Clear();
            dtpOrderDate.Value = DateTime.Now;
            dtpShipDate.Value = DateTime.Now;
        }

        // ✅ New button (for fresh entry)
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();

            txtOrderID.Visible = false;
            lblOrderID.Visible = false;
            btnSearch.Visible = false;
        }

        // ✅ Save button (Insert new record)
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Orders (CustID, OrderAmount, PaymentMode, OrderDate, ShipDate, Remark)
                    VALUES (@CustID, @OrderAmount, @PaymentMode, @OrderDate, @ShipDate, @Remark)", con);

                cmd.Parameters.AddWithValue("@CustID", cmbCustomerID.Text);
                cmd.Parameters.AddWithValue("@OrderAmount", txtOrderAmount.Text);
                cmd.Parameters.AddWithValue("@PaymentMode", cmbPaymentMode.Text);
                cmd.Parameters.AddWithValue("@OrderDate", dtpOrderDate.Value);
                cmd.Parameters.AddWithValue("@ShipDate", dtpShipDate.Value);
                cmd.Parameters.AddWithValue("@Remark", txtRemarks.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Order Saved Successfully!");
                LoadOrders();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving order: " + ex.Message);
            }
        }

        // ✅ Edit button (show search option)
        private void Editbtn_Click(object sender, EventArgs e)
        {
            txtOrderID.Visible = true;
            lblOrderID.Visible = true;
            btnSearch.Visible = true;
        }

        // ✅ Search button (find order by OrderID)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Orders WHERE OrderID=@OrderID", con);
                cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    cmbCustomerID.Text = dr["CustID"].ToString();
                    txtOrderAmount.Text = dr["OrderAmount"].ToString();
                    cmbPaymentMode.Text = dr["PaymentMode"].ToString();
                    dtpOrderDate.Value = Convert.ToDateTime(dr["OrderDate"]);
                    dtpShipDate.Value = Convert.ToDateTime(dr["ShipDate"]);
                    txtRemarks.Text = dr["Remark"].ToString();
                }
                else
                {
                    MessageBox.Show("No order found!");
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching order: " + ex.Message);
            }
        }

        // ✅ Update existing record
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                    UPDATE Orders SET 
                        CustID=@CustID, 
                        OrderAmount=@OrderAmount, 
                        PaymentMode=@PaymentMode,
                        OrderDate=@OrderDate, 
                        ShipDate=@ShipDate, 
                        Remark=@Remark
                    WHERE OrderID=@OrderID", con);

                cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                cmd.Parameters.AddWithValue("@CustID", cmbCustomerID.Text);
                cmd.Parameters.AddWithValue("@OrderAmount", txtOrderAmount.Text);
                cmd.Parameters.AddWithValue("@PaymentMode", cmbPaymentMode.Text);
                cmd.Parameters.AddWithValue("@OrderDate", dtpOrderDate.Value);
                cmd.Parameters.AddWithValue("@ShipDate", dtpShipDate.Value);
                cmd.Parameters.AddWithValue("@Remark", txtRemarks.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Order Updated Successfully!");
                LoadOrders();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order: " + ex.Message);
            }
        }

        // ✅ Delete record
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Orders WHERE OrderID=@OrderID", con);
                cmd.Parameters.AddWithValue("@OrderID", txtOrderID.Text);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Order Deleted Successfully!");
                LoadOrders();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting order: " + ex.Message);
            }
        }

        // ✅ Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
