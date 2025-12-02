namespace Book_Library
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textpass = new System.Windows.Forms.TextBox();
            this.Login = new System.Windows.Forms.Button();
            this.BookPanel = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.nbook = new System.Windows.Forms.TextBox();
            this.ntyping = new System.Windows.Forms.TextBox();
            this.regst = new System.Windows.Forms.Button();
            this.TrustPanel = new System.Windows.Forms.Panel();
            this.textuser1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.amanat = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.SearchPanel = new System.Windows.Forms.Panel();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.search = new System.Windows.Forms.Label();
            this.searching = new System.Windows.Forms.Label();
            this.searchbtn = new System.Windows.Forms.Button();
            this.textuser = new System.Windows.Forms.TextBox();
            this.Panel = new System.Windows.Forms.Panel();
            this.LoginPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.BookPanel.SuspendLayout();
            this.TrustPanel.SuspendLayout();
            this.SearchPanel.SuspendLayout();
            this.Panel.SuspendLayout();
            this.LoginPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(139, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام کاربری";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(161, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "پسورد";
            // 
            // textpass
            // 
            this.textpass.Location = new System.Drawing.Point(13, 41);
            this.textpass.Name = "textpass";
            this.textpass.Size = new System.Drawing.Size(100, 20);
            this.textpass.TabIndex = 3;
            // 
            // Login
            // 
            this.Login.Location = new System.Drawing.Point(54, 71);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(139, 45);
            this.Login.TabIndex = 4;
            this.Login.Text = "ورود";
            this.Login.UseVisualStyleBackColor = true;
            this.Login.Click += new System.EventHandler(this.Login_Click);
            // 
            // BookPanel
            // 
            this.BookPanel.Controls.Add(this.regst);
            this.BookPanel.Controls.Add(this.ntyping);
            this.BookPanel.Controls.Add(this.nbook);
            this.BookPanel.Controls.Add(this.label4);
            this.BookPanel.Controls.Add(this.label3);
            this.BookPanel.Location = new System.Drawing.Point(306, 145);
            this.BookPanel.Name = "BookPanel";
            this.BookPanel.Size = new System.Drawing.Size(192, 210);
            this.BookPanel.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(136, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "نام کتاب";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(122, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "نام نوبسنده";
            // 
            // nbook
            // 
            this.nbook.Location = new System.Drawing.Point(3, 15);
            this.nbook.Name = "nbook";
            this.nbook.Size = new System.Drawing.Size(100, 20);
            this.nbook.TabIndex = 6;
            // 
            // ntyping
            // 
            this.ntyping.Location = new System.Drawing.Point(3, 44);
            this.ntyping.Name = "ntyping";
            this.ntyping.Size = new System.Drawing.Size(100, 20);
            this.ntyping.TabIndex = 7;
            // 
            // regst
            // 
            this.regst.Location = new System.Drawing.Point(43, 84);
            this.regst.Name = "regst";
            this.regst.Size = new System.Drawing.Size(139, 45);
            this.regst.TabIndex = 8;
            this.regst.Text = "ثبت";
            this.regst.UseVisualStyleBackColor = true;
            this.regst.Click += new System.EventHandler(this.regst_Click);
            // 
            // TrustPanel
            // 
            this.TrustPanel.Controls.Add(this.label8);
            this.TrustPanel.Controls.Add(this.label7);
            this.TrustPanel.Controls.Add(this.dateTimePicker2);
            this.TrustPanel.Controls.Add(this.dateTimePicker1);
            this.TrustPanel.Controls.Add(this.amanat);
            this.TrustPanel.Controls.Add(this.textBox1);
            this.TrustPanel.Controls.Add(this.label6);
            this.TrustPanel.Controls.Add(this.label5);
            this.TrustPanel.Controls.Add(this.textuser1);
            this.TrustPanel.Location = new System.Drawing.Point(18, 23);
            this.TrustPanel.Name = "TrustPanel";
            this.TrustPanel.Size = new System.Drawing.Size(271, 157);
            this.TrustPanel.TabIndex = 6;
            // 
            // textuser1
            // 
            this.textuser1.Location = new System.Drawing.Point(73, 19);
            this.textuser1.Name = "textuser1";
            this.textuser1.Size = new System.Drawing.Size(100, 20);
            this.textuser1.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(195, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 1;
            this.label5.Text = "نام کاربری";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(207, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "نام کتاب";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(73, 45);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 9;
            // 
            // amanat
            // 
            this.amanat.Location = new System.Drawing.Point(73, 122);
            this.amanat.Name = "amanat";
            this.amanat.Size = new System.Drawing.Size(139, 31);
            this.amanat.TabIndex = 9;
            this.amanat.Text = "امانت";
            this.amanat.UseVisualStyleBackColor = true;
            this.amanat.Click += new System.EventHandler(this.amanat_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(12, 71);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 10;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(12, 96);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(218, 71);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "امانت";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(218, 96);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "تحویل";
            // 
            // SearchPanel
            // 
            this.SearchPanel.Controls.Add(this.listBox1);
            this.SearchPanel.Controls.Add(this.button1);
            this.SearchPanel.Controls.Add(this.searchbtn);
            this.SearchPanel.Controls.Add(this.searching);
            this.SearchPanel.Controls.Add(this.search);
            this.SearchPanel.Controls.Add(this.textBox3);
            this.SearchPanel.Controls.Add(this.textBox5);
            this.SearchPanel.Location = new System.Drawing.Point(27, 196);
            this.SearchPanel.Name = "SearchPanel";
            this.SearchPanel.Size = new System.Drawing.Size(261, 159);
            this.SearchPanel.TabIndex = 7;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(80, 21);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 14;
            // 
            // search
            // 
            this.search.AutoSize = true;
            this.search.Location = new System.Drawing.Point(189, 21);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(29, 13);
            this.search.TabIndex = 16;
            this.search.Text = "سرچ";
            // 
            // searching
            // 
            this.searching.AutoSize = true;
            this.searching.Location = new System.Drawing.Point(189, 77);
            this.searching.Name = "searching";
            this.searching.Size = new System.Drawing.Size(46, 13);
            this.searching.TabIndex = 17;
            this.searching.Text = "جستوچو";
            // 
            // searchbtn
            // 
            this.searchbtn.Location = new System.Drawing.Point(61, 47);
            this.searchbtn.Name = "searchbtn";
            this.searchbtn.Size = new System.Drawing.Size(119, 21);
            this.searchbtn.TabIndex = 18;
            this.searchbtn.Text = "ذخیره";
            this.searchbtn.UseVisualStyleBackColor = true;
            this.searchbtn.Click += new System.EventHandler(this.searchbtn_Click);
            // 
            // textuser
            // 
            this.textuser.Location = new System.Drawing.Point(13, 14);
            this.textuser.Name = "textuser";
            this.textuser.Size = new System.Drawing.Size(100, 20);
            this.textuser.TabIndex = 8;
            // 
            // Panel
            // 
            this.Panel.Controls.Add(this.LoginPanel);
            this.Panel.Controls.Add(this.SearchPanel);
            this.Panel.Controls.Add(this.TrustPanel);
            this.Panel.Controls.Add(this.BookPanel);
            this.Panel.Location = new System.Drawing.Point(-1, 0);
            this.Panel.Name = "Panel";
            this.Panel.Size = new System.Drawing.Size(501, 358);
            this.Panel.TabIndex = 1;
            // 
            // LoginPanel
            // 
            this.LoginPanel.Controls.Add(this.textuser);
            this.LoginPanel.Controls.Add(this.textpass);
            this.LoginPanel.Controls.Add(this.label2);
            this.LoginPanel.Controls.Add(this.Login);
            this.LoginPanel.Controls.Add(this.label1);
            this.LoginPanel.Location = new System.Drawing.Point(295, 23);
            this.LoginPanel.Name = "LoginPanel";
            this.LoginPanel.Size = new System.Drawing.Size(204, 128);
            this.LoginPanel.TabIndex = 9;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(18, 125);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(63, 25);
            this.button1.TabIndex = 19;
            this.button1.Text = "سرچ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(89, 133);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(151, 17);
            this.listBox1.TabIndex = 20;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(18, 74);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(165, 43);
            this.textBox3.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(501, 358);
            this.Controls.Add(this.Panel);
            this.IsMdiContainer = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.BookPanel.ResumeLayout(false);
            this.BookPanel.PerformLayout();
            this.TrustPanel.ResumeLayout(false);
            this.TrustPanel.PerformLayout();
            this.SearchPanel.ResumeLayout(false);
            this.SearchPanel.PerformLayout();
            this.Panel.ResumeLayout(false);
            this.LoginPanel.ResumeLayout(false);
            this.LoginPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textpass;
        private System.Windows.Forms.Button Login;
        private System.Windows.Forms.Panel BookPanel;
        private System.Windows.Forms.Button regst;
        private System.Windows.Forms.TextBox ntyping;
        private System.Windows.Forms.TextBox nbook;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel TrustPanel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button amanat;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textuser1;
        private System.Windows.Forms.Panel SearchPanel;
        private System.Windows.Forms.Button searchbtn;
        private System.Windows.Forms.Label searching;
        private System.Windows.Forms.Label search;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textuser;
        private System.Windows.Forms.Panel Panel;
        private System.Windows.Forms.Panel LoginPanel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox textBox3;
    }
}

