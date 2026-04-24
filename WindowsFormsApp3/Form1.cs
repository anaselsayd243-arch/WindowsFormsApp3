using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter all information.","Validation,Erroe",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            string correctUsername = "5V";
            string correctPasswared = "fg444";

            if (textBox1.Text == correctUsername && textBox2.Text == correctPasswared)
            {

                MessageBox.Show("Login successful.", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Invalid username or passwared.","Login failed",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }


        }





    }
}
