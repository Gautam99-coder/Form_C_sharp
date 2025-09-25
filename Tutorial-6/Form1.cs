using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Ensure the Other-specify textbox starts disabled if the Others checkbox is unchecked
            textBox2.Enabled = checkBox5.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Read and validate name
            string name = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            // Determine title from selected gender
            string title = "";
            if (radioButton1.Checked) title = "Mr.";
            else if (radioButton2.Checked) title = "Miss";

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please select a gender (Male or Female).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Collect selected sources
            List<string> sources = new List<string>();
            if (checkBox2.Checked) sources.Add("Newspaper");
            if (checkBox3.Checked) sources.Add("Friends");
            if (checkBox4.Checked) sources.Add("Website");
            if (checkBox5.Checked)
            {
                string otherText = textBox2.Text.Trim();
                if (!string.IsNullOrEmpty(otherText))
                    sources.Add("Other: " + otherText);
                else
                    sources.Add("Other");
            }

            // Build output message
            string sourcePart = (sources.Count > 0) ? string.Join(", ", sources) : "None selected";
            string message = $"{title} {name}\nSource(s) of information: {sourcePart}";

            // Show result (you can also assign to a Label if you prefer)
            MessageBox.Show(message, "Output", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // When user checks/unchecks the Others checkbox enable/disable the Other textbox
        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.Enabled = checkBox5.Checked;
            if (!checkBox5.Checked)
                textBox2.Text = ""; // clear when disabled
        }

        // (Optional) you can leave the other empty handlers in place or remove them if unused.
        private void label1_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox3_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox4_CheckedChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
