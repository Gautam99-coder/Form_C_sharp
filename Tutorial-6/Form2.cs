using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_6
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // Example items used by the Fill button
        private readonly string[] sampleItems = new string[]
        {
            "Education",
            "Food for all",
            "Freedom of speech",
            "Good Books",
            "Good Movies"
        };

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: you could update a label on the form here.
            // For now we won't show anything automatically to avoid referencing unknown label names.
        }

        // button1 -> Fill (fills the list with sample items)
        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
            {
                DialogResult dr = MessageBox.Show("List box already contains items. Do you want to refill (this will clear existing items)?",
                    "Refill?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No) return;
                listBox1.Items.Clear();
            }

            listBox1.Items.AddRange(sampleItems);
        }

        // button2 -> Sort (arranges items in ascending order)
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("No items to sort. Please fill the list first.", "Sort", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Use LINQ to sort, create an array and re-add
            var sorted = listBox1.Items.Cast<object>()
                                       .Select(o => o.ToString())
                                       .OrderBy(s => s, StringComparer.CurrentCultureIgnoreCase)
                                       .ToArray();

            listBox1.Items.Clear();
            listBox1.Items.AddRange(sorted);
        }

        // button3 -> Clear (clears all items)
        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("List is already empty.", "Clear", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show("Are you sure you want to clear all items?", "Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                listBox1.Items.Clear();
            }
        }

        // button4 -> Count (shows total number of items)
        private void button4_Click(object sender, EventArgs e)
        {
            int total = listBox1.Items.Count;
            label1.Text = total.ToString();
        }

        // button5 -> Remove Items (removes the selected item(s))
        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select one or more item(s) to remove.", "Remove", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var toRemove = listBox1.SelectedItems.Cast<object>().Select(o => o.ToString()).ToList();

            foreach (var item in toRemove)
            {
                listBox1.Items.Remove(item);
            }

            // Display removed items under "Your Selection"
            label2.Text = string.Join(", ", toRemove);

            // Update count
            //label1.Text = listBox1.Items.Count.ToString();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Optional: set selection mode or initial state
            // listBox1.SelectionMode = SelectionMode.MultiExtended; // if you want to enable multi-select
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
