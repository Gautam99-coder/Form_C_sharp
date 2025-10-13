using System;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gautam_23SOEIT11603_LL5
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Add country items dynamically (if not added in Designer)
            checkedListBox1.Items.Add("India");
            checkedListBox1.Items.Add("China");
            checkedListBox1.Items.Add("Nepal");
            checkedListBox1.Items.Add("USA");
            checkedListBox1.Items.Add("Japan");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Collect Name and Password
            //string name = textBox1.Text.Trim();
            //string password = textBox2.Text.Trim();

            // Collect selected countries
            StringBuilder countries = new StringBuilder();
            foreach (object item in checkedListBox1.CheckedItems)
            {
                countries.Append(item.ToString() + " ");
            }

            // Collect Gender
            //string gender = "";
            //if (radioButton1.Checked)
            //    gender = "Male";
            //else if (radioButton2.Checked)
            //    gender = "Female";

            // Validate before showing
            //if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(gender))
            //{
            //    MessageBox.Show("Please fill all required fields and select gender.", "Validation Error");
            //    return;
            //}

            //// Show all collected info
            //MessageBox.Show(
            //    $"Name: {name}\nPassword: {password}\nCountries: {countries}\nGender: {gender}",
            //    "Submitted Data"
            //);
        }
    }
}
