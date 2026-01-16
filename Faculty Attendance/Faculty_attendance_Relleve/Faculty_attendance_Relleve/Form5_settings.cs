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
    public partial class Form5_settings : Form
    {
        public Form5_settings()
        {
            InitializeComponent();
        }

        private void Form5_settings_Load(object sender, EventArgs e)
        {
            tbxNewMpin.Text = Credentials.MPIN;
            tbxNewPass.Text = Credentials.Password;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbxNewMpin.Text) || string.IsNullOrWhiteSpace(tbxNewPass.Text))
            {
                MessageBox.Show("Please enter both MPIN and Password.");
                return;
            }

            // Update global credentials
            Credentials.MPIN = tbxNewMpin.Text;
            Credentials.Password = tbxNewPass.Text;

            MessageBox.Show("Credentials updated successfully!");
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
