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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void okbtn_Click(object sender, EventArgs e)
        {
            // Get selected background color
            Color backColor = Color.White; // default
            if (checkBox1.Checked) backColor = Color.Red;
            else if (checkBox2.Checked) backColor = Color.Green;
            else if (checkBox3.Checked) backColor = Color.Blue;

            // Get selected foreground color
            Color foreColor = Color.Black; // default
            if (checkBox4.Checked) foreColor = Color.Red;
            else if (checkBox5.Checked) foreColor = Color.Green;
            else if (checkBox6.Checked) foreColor = Color.Blue;

            // Apply colors
            this.BackColor = backColor;
            this.ForeColor = foreColor;

            // Update all controls' ForeColor for visibility
            foreach (Control ctrl in this.Controls)
            {
                ctrl.ForeColor = foreColor;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox2.Checked = false;
                checkBox3.Checked = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox1.Checked = false;
                checkBox3.Checked = false;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                checkBox2.Checked = false;
                checkBox1.Checked = false;
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                checkBox5.Checked = false;
                checkBox6.Checked = false;
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                checkBox6.Checked = false;
                checkBox4.Checked = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                checkBox5.Checked = false;
                checkBox4.Checked = false;
            }
        }
    }
}
