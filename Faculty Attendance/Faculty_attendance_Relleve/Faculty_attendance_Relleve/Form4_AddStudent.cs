using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Faculty_attendance_Relleve
{
    public partial class Form4_AddStudent : Form
    {
        public Form4_AddStudent()
        {
            InitializeComponent();
        }

        private void Form4_AddStudent_Load(object sender, EventArgs e)
        {

        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();

            // Hide the current form (Form4)
            this.Hide();
        }

        private void cbxGender_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewStudentlist_f4.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.");
                return;
            }

            listViewStudentlist_f4.Items.Remove(
                listViewStudentlist_f4.SelectedItems[0]
            );
        }

        private void tbxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAttendance_f4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int columnIndex = cbxSort.SelectedIndex;

            if (columnIndex < 0) return;

            listViewStudentlist_f4.ListViewItemSorter =
                new ListViewItemComparer(columnIndex);

            listViewStudentlist_f4.Sort();
        }

        private void listViewStudentlist__f4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddStudent__f4_Click(object sender, EventArgs e)
        {



            if (string.IsNullOrWhiteSpace(tbxName_f4.Text)) return;

            ListViewItem item = new ListViewItem(tbxName_f4.Text); // Name column

            item.SubItems.Add(cbxCourse_f4.Text);   // Course
            item.SubItems.Add(cbxSection_f4.Text);  // Section
            item.SubItems.Add(cbxGender_f4.Text);   // Gender

            listViewStudentlist_f4.Items.Add(item);

            tbxName_f4.Clear();
            cbxCourse_f4.SelectedIndex = -1;
            cbxSection_f4.SelectedIndex = -1;
            cbxGender_f4.SelectedIndex = -1;
            tbxName_f4.Focus();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReports_f4_Click(object sender, EventArgs e)
        {
            Form3_Reports form3 = new Form3_Reports();

            form3.Show();
            this.Hide();
        }

        private void btnSettings_f4_Click(object sender, EventArgs e)
        {
            Form5_settings form5 = new Form5_settings();
            form5.Show();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblSort_Click(object sender, EventArgs e)
        {

        }
    }
}
class ListViewItemComparer : System.Collections.IComparer
{
    private int col;

    public ListViewItemComparer(int column)
    {
        col = column;
    }

    public int Compare(object x, object y)
    {
        return string.Compare(
            ((ListViewItem)x).SubItems[col].Text,
            ((ListViewItem)y).SubItems[col].Text
        );
    }
}