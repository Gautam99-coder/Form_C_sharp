using System;
using System.Linq;
using System.Windows.Forms;

namespace Gautam_23SOEIT11603_LL5.Tutorial_6
{
    public partial class Form3 : Form
    {
        // guard to avoid re-entrancy when we change Text inside TextChanged handlers
        private bool _isHandlingTextChanged = false;

        public Form3()
        {
            InitializeComponent();

            // wire KeyPress handlers (safe to call even if wired in Designer)
            textBox1.KeyPress += textBox1_KeyPress;
            textBox2.KeyPress += textBox2_KeyPress;
            textBox3.KeyPress += textBox3_KeyPress;

            // wire TextChanged handlers (your designer already had these methods, but ensure they're attached)
            textBox1.TextChanged += textBox1_TextChanged;
            textBox2.TextChanged += textBox2_TextChanged;
            textBox3.TextChanged += textBox3_TextChanged;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
        }

        // ---------------------------
        // TextBox1: Numeric only
        // ---------------------------
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allow control keys (backspace etc.) and digits only
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (_isHandlingTextChanged) return;
            _isHandlingTextChanged = true;

            var tb = sender as TextBox;
            if (tb != null)
            {
                int selStart = tb.SelectionStart;
                // keep only digits
                string filtered = new string(tb.Text.Where(char.IsDigit).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    // restore caret to a reasonable position
                    tb.SelectionStart = Math.Min(selStart, tb.Text.Length);
                }
            }

            _isHandlingTextChanged = false;
        }

        // ---------------------------
        // TextBox2: Uppercase letters & spaces only
        // ---------------------------
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allow control, letters, whitespace
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
            // Note: conversion to uppercase handled in TextChanged to preserve caret properly
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (_isHandlingTextChanged) return;
            _isHandlingTextChanged = true;

            var tb = sender as TextBox;
            if (tb != null)
            {
                int selStart = tb.SelectionStart;
                // keep only letters and spaces, then convert to uppercase
                string filtered = new string(tb.Text.Where(c => char.IsLetter(c) || char.IsWhiteSpace(c)).ToArray());
                string upper = filtered.ToUpperInvariant();
                if (tb.Text != upper)
                {
                    tb.Text = upper;
                    tb.SelectionStart = Math.Min(selStart, tb.Text.Length);
                }
            }

            _isHandlingTextChanged = false;
        }

        // ---------------------------
        // TextBox3: Letters & spaces only (preserve case)
        // ---------------------------
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allow control, letters, whitespace
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (_isHandlingTextChanged) return;
            _isHandlingTextChanged = true;

            var tb = sender as TextBox;
            if (tb != null)
            {
                int selStart = tb.SelectionStart;
                // keep only letters and spaces (preserve existing case)
                string filtered = new string(tb.Text.Where(c => char.IsLetter(c) || char.IsWhiteSpace(c)).ToArray());
                if (tb.Text != filtered)
                {
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(selStart, tb.Text.Length);
                }
            }

            _isHandlingTextChanged = false;
        }
    }
}
