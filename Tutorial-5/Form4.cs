using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_5
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter both numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            double temp;
            if (!double.TryParse(textBox1.Text, out temp) || !double.TryParse(textBox2.Text, out temp))
            {
                MessageBox.Show("Please enter valid numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                double num1 = double.Parse(textBox1.Text);
                double num2 = double.Parse(textBox2.Text);
                answer.Text = "Result: " + (num1 - num2);
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                double num1 = double.Parse(textBox1.Text);
                double num2 = double.Parse(textBox2.Text);
                answer.Text = "Result: " + (num1 * num2);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                double num1 = double.Parse(textBox1.Text);
                double num2 = double.Parse(textBox2.Text);
                answer.Text = "Result: " + (num1 / num2);
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
      
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
         
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
       
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter both numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Only calculate when this button is clicked
            double num1, num2;
            if (!double.TryParse(textBox1.Text, out num1) || !double.TryParse(textBox2.Text, out num2))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double result = 0;

            if (radioButton1.Checked)
                result = num1 + num2;
            else if (radioButton2.Checked)
                result = num1 - num2;
            else if (radioButton3.Checked)
                result = num1 * num2;
            else if (radioButton4.Checked)
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.");
                    return;
                }
                result = num1 / num2;
            }
            else
            {
                MessageBox.Show("Please select an operation.");
                return;
            }

            answer.Text = result.ToString();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void answer_Click(object sender, EventArgs e)
        {

        }
    }
}
