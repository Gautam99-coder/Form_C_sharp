using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("Salary", typeof(decimal));

            dt.Rows.Add(1, "Ramesh", 32, "Ahmedabad", 2000.00);
            dt.Rows.Add(2, "Khilan", 25, "Delhi", 1500.00);
            dt.Rows.Add(3, "Kaushik", 23, "Kota", 2000.00);
            dt.Rows.Add(4, "Chaitali", 25, "Mumbai", 6500.00);
            dt.Rows.Add(5, "Hardik", 27, "Bhopal", 8500.00);

            dgvTable.DataSource = dt;
        }
    }
}
