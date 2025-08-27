using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Gautam_23SOEIT11603_LL5.Tutorial_5
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Get values from text boxes
            string name = textBox1.Text.Trim();
            string organization = textBox2.Text.Trim();
            string comment = textBox3.Text.Trim();

            // Validate input (optional)
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(organization) || string.IsNullOrEmpty(comment))
            {
                MessageBox.Show("Please fill all fields before sending the message.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Combine the message
            string combinedMessage = $"Message of {name} from {organization} with {comment}";

            // Display the message on label
            labelResult.Text = combinedMessage;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
