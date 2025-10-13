namespace Gautam_23SOEIT11603_LL5
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label6 = new System.Windows.Forms.Label();
            this.city_box = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.branch_box = new System.Windows.Forms.ListBox();
            this.Branch = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.email = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Updatabtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.insertBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(435, 276);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(74, 20);
            this.radioButton2.TabIndex = 30;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Female";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(296, 276);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(58, 20);
            this.radioButton1.TabIndex = 29;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Male";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(237, 275);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 16);
            this.label6.TabIndex = 28;
            this.label6.Text = "Gender";
            // 
            // city_box
            // 
            this.city_box.FormattingEnabled = true;
            this.city_box.ItemHeight = 16;
            this.city_box.Items.AddRange(new object[] {
            "MUMBAI",
            "CHANNI",
            "DEHLI",
            "GUJRATE"});
            this.city_box.Location = new System.Drawing.Point(461, 185);
            this.city_box.Name = "city_box";
            this.city_box.Size = new System.Drawing.Size(97, 84);
            this.city_box.TabIndex = 27;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(421, 185);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(27, 16);
            this.label5.TabIndex = 26;
            this.label5.Text = "city";
            // 
            // branch_box
            // 
            this.branch_box.FormattingEnabled = true;
            this.branch_box.ItemHeight = 16;
            this.branch_box.Items.AddRange(new object[] {
            "BTECH-IT",
            "BTECH-CE",
            "BTECH-CV",
            "BTECH-EL"});
            this.branch_box.Location = new System.Drawing.Point(291, 185);
            this.branch_box.Name = "branch_box";
            this.branch_box.Size = new System.Drawing.Size(97, 84);
            this.branch_box.TabIndex = 25;
            // 
            // Branch
            // 
            this.Branch.AutoSize = true;
            this.Branch.Location = new System.Drawing.Point(240, 185);
            this.Branch.Name = "Branch";
            this.Branch.Size = new System.Drawing.Size(49, 16);
            this.Branch.TabIndex = 24;
            this.Branch.Text = "Branch";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(334, 313);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(138, 38);
            this.button1.TabIndex = 23;
            this.button1.Text = "Register";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // email
            // 
            this.email.Location = new System.Drawing.Point(296, 128);
            this.email.Name = "email";
            this.email.Size = new System.Drawing.Size(267, 22);
            this.email.TabIndex = 22;
            // 
            // password
            // 
            this.password.Location = new System.Drawing.Point(312, 156);
            this.password.Name = "password";
            this.password.PasswordChar = '*';
            this.password.Size = new System.Drawing.Size(251, 22);
            this.password.TabIndex = 21;
            // 
            // name
            // 
            this.name.Location = new System.Drawing.Point(296, 100);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(267, 22);
            this.name.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(240, 159);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 16);
            this.label3.TabIndex = 19;
            this.label3.Text = "password";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.Info;
            this.label2.Location = new System.Drawing.Point(245, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 18;
            this.label2.Text = "Email";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Wheat;
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(245, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 17;
            this.label1.Text = "Name";
            // 
            // Updatabtn
            // 
            this.Updatabtn.Location = new System.Drawing.Point(371, 381);
            this.Updatabtn.Name = "Updatabtn";
            this.Updatabtn.Size = new System.Drawing.Size(77, 38);
            this.Updatabtn.TabIndex = 31;
            this.Updatabtn.Text = "Update";
            this.Updatabtn.UseVisualStyleBackColor = true;
            this.Updatabtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(454, 381);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(77, 38);
            this.deletebtn.TabIndex = 32;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // insertBtn
            // 
            this.insertBtn.Location = new System.Drawing.Point(288, 381);
            this.insertBtn.Name = "insertBtn";
            this.insertBtn.Size = new System.Drawing.Size(77, 38);
            this.insertBtn.TabIndex = 33;
            this.insertBtn.Text = "Insert";
            this.insertBtn.UseVisualStyleBackColor = true;
            this.insertBtn.Click += new System.EventHandler(this.insertBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 618);
            this.Controls.Add(this.insertBtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.Updatabtn);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.city_box);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.branch_box);
            this.Controls.Add(this.Branch);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.email);
            this.Controls.Add(this.password);
            this.Controls.Add(this.name);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListBox city_box;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ListBox branch_box;
        private System.Windows.Forms.Label Branch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Updatabtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button insertBtn;
    }
}

