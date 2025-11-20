using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.pratices
{
    public partial class Form1 : Form
    {
        string con = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\gthar\\source\\repos\\Gautam_23SOEIT11603_LL5\\pratices\\demoDb.mdf;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Show_Data();
        }

        void Show_Data()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM demoDB", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvStudents.DataSource = dt;
        }

        void Run(string query)
        {
            SqlConnection c = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand(query, c);
            c.Open();
            cmd.ExecuteNonQuery();
            c.Close();
            Show_Data();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run($"INSERT INTO demoDB VALUES('{txtName.Text}',{txtAge.Text},'{txtEmail.Text}','{txtCourse.Text}')");
            MessageBox.Show("Added!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Run($"UPDATE demoDB SET Name='{txtName.Text}',Age={txtAge.Text},Email='{txtEmail.Text}',Course='{txtCourse.Text}' WHERE Id={txtId.Text}");
            MessageBox.Show("Updated!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Run($"DELETE FROM demoDB WHERE Id={txtId.Text}");
            MessageBox.Show("Deleted!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string s = Microsoft.VisualBasic.Interaction.InputBox("Search:", "", "");
            SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM demoDB WHERE Name LIKE '%{s}%'", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvStudents.DataSource = dt;
        }

        private void btnDisplay_Click(object sender, EventArgs e) => Show_Data();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Text = txtName.Text = txtAge.Text = txtEmail.Text = txtCourse.Text = "";
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvStudents.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtName.Text = dgvStudents.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtAge.Text = dgvStudents.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtEmail.Text = dgvStudents.Rows[e.RowIndex].Cells[3].Value.ToString();
                txtCourse.Text = dgvStudents.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }
    }
}