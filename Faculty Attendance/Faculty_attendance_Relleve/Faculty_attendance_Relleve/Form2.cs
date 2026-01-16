using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Faculty_attendance_Relleve
{
    public partial class Form2 : Form
    {
        public static string MPIN { get; set; } = "123";  // default
        public static string Password { get; set; } = "123";
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {



        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string mpin = tbxMpin.Text;
            string pass = tbxPass.Text;

            if (mpin == Credentials.MPIN && pass == Credentials.Password)
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("WRONG PIN or PASSWORD!");
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
