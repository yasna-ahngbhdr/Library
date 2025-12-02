using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Book_Library
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            LoginPanel.Visible = true;
            BookPanel.Visible = false;
            //MemberPanel.Visible = false;
            TrustPanel.Visible = false;
            SearchPanel.Visible = false;


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Click(object sender, EventArgs e)
        {
            if (textuser1.Text == "root" && textpass.Text == "root12")
                LoginPanel.Visible = false;
            BookPanel.Visible = true;
        }

        private void regst_Click(object sender, EventArgs e)
        {
            File.AppendAllText("books.txt",
       nbook.Text + "|" + ntyping.Text + Environment.NewLine);
            nbook.Clear();
            ntyping.Clear();

            BookPanel.Visible = false;
            TrustPanel.Visible = true;
        }

        private void amanat_Click(object sender, EventArgs e)
        {
            File.AppendAllText("member.txt",
               textuser1.Text + "|" + textBox1.Text + Environment.NewLine);
            textuser1.Clear();
            textBox1.Clear();            TrustPanel.Visible = false;
            SearchPanel.Visible = true;
        }

        private void searchbtn_Click(object sender, EventArgs e)
        {
            File.AppendAllText("trust.txt",
          textBox5.Text + "|" +
          textBox3.Text + "|" +
          dateTimePicker1.Value.ToShortDateString() + "|" +
          dateTimePicker2.Value.ToShortDateString() + Environment.NewLine);


            textBox5.Clear();
            textBox3.Clear();



        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (string line in File.ReadAllLines("books.txt"))
            {
                if (line.Contains(textBox3.Text))
                    listBox1.Items.Add(line);

            }
        }
    }
}