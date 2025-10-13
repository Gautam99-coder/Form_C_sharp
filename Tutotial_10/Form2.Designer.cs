using System;

namespace Gautam_23SOEIT11603_LL5.Tutotial_10
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblQueryNo;
        private System.Windows.Forms.ComboBox cmbQueryNo;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblQueryNo = new System.Windows.Forms.Label();
            this.cmbQueryNo = new System.Windows.Forms.ComboBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQueryNo
            // 
            this.lblQueryNo.AutoSize = true;
            this.lblQueryNo.Location = new System.Drawing.Point(40, 40);
            this.lblQueryNo.Name = "lblQueryNo";
            this.lblQueryNo.Size = new System.Drawing.Size(67, 16);
            this.lblQueryNo.TabIndex = 0;
            this.lblQueryNo.Text = "Query No:";
            // 
            // cmbQueryNo
            // 
            this.cmbQueryNo.FormattingEnabled = true;
            this.cmbQueryNo.Location = new System.Drawing.Point(120, 37);
            this.cmbQueryNo.Name = "cmbQueryNo";
            this.cmbQueryNo.Size = new System.Drawing.Size(100, 24);
            this.cmbQueryNo.TabIndex = 1;
            this.cmbQueryNo.SelectedIndexChanged += new System.EventHandler(this.cmbQueryNo_SelectedIndexChanged);
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(240, 37);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(100, 28);
            this.btnSubmit.TabIndex = 2;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // dgvResults
            // 
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new System.Drawing.Point(12, 80);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.RowHeadersWidth = 51;
            this.dgvResults.Size = new System.Drawing.Size(1076, 460);
            this.dgvResults.TabIndex = 3;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(40, 70);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(41, 16);
            this.lblFrom.TabIndex = 4;
            this.lblFrom.Text = "From:";
            this.lblFrom.Visible = false;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Location = new System.Drawing.Point(120, 67);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(200, 22);
            this.dtpFrom.TabIndex = 5;
            this.dtpFrom.Visible = false;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(340, 70);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(27, 16);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "To:";
            this.lblTo.Visible = false;
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(380, 67);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 22);
            this.dtpTo.TabIndex = 7;
            this.dtpTo.Visible = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 582);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.cmbQueryNo);
            this.Controls.Add(this.lblQueryNo);
            this.Name = "Form2";
            this.Text = "Customer Order Details";
            this.Load += new System.EventHandler(this.Form02_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void CmbQueryNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}