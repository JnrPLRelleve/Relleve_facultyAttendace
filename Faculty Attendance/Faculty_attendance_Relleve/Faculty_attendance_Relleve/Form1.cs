using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Faculty_attendance_Relleve
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            // Your code here, e.g., add to ListBox
        
            string name = tbxName.Text;
            string course = cbxCourse.Text;
            string section = cbxSection.Text;
            string gender = cbxGender.Text;
            string Attendance_present = "PRESENT";


            lstpresent.Items.Add("Name: " + name + " Course: " + course + " Section: " + section);
            lststudent.Items.Add(Attendance_present + "| Name: " + name + " Course: " + course + " Section:" + section + " Gender:" + gender);

            tbxName.Clear();
            cbxCourse.Text = "";
            cbxGender.Text = "";
            cbxSection.Text = "";

        }

        private void btnAbsent_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;
            string course = cbxCourse.Text;
            string section = cbxSection.Text;
            string gender = cbxGender.Text;
            string Attendance_absent = "ABSENT";

            lstabsent.Items.Add("Name: " + name + " Course: " + course + " Section: " + section);
            lststudent.Items.Add(Attendance_absent + "| Name: " + name + " Course: " + course + " Section:" + section + " Gender:" + gender);

            tbxName.Clear();
            cbxCourse.Text = "";
            cbxGender.Text = "";
            cbxSection.Text = "";
            tbxName.Focus();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstpresent.SelectedItem != null || lstabsent.SelectedItem != null || lststudent.SelectedItem != null)
            {
                if (lstpresent.SelectedItem != null)
                {
                    lstpresent.Items.Remove(lstpresent.SelectedItem);
                    MessageBox.Show("Student Removed from Present List!");
                }

                if (lstabsent.SelectedItem != null)
                {
                    lstabsent.Items.Remove(lstabsent.SelectedItem);
                    MessageBox.Show("Student Removed from Absent List!");
                }

                if (lststudent.SelectedItem != null)
                {
                    lststudent.Items.Remove(lststudent.SelectedItem);
                    MessageBox.Show("Student Removed from Student List!");
                }

            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value;
            string datee = selectedDate.ToString("yyyy-MM-dd");

            tbxDate.Text = datee;
            tbxDate.ReadOnly = true;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();

            // Hide the current form (Form4)
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRep_Click(object sender, EventArgs e)
        {

            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstabsent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void lblSection_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Create Form3
            Form3_Reports form3 = new Form3_Reports();

            List<string> presentList = lstpresent.Items.Cast<string>().ToList();
            List<string> absentList = lstabsent.Items.Cast<string>().ToList();
            List<string> studentList = lststudent.Items.Cast<string>().ToList();

            // Get date from DateTimePicker
            string reportDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Pass date together with lists
            form3.LoadData(studentList, reportDate);

            form3.StartPosition = FormStartPosition.CenterScreen;
            form3.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3_Reports form3 = new Form3_Reports();

            form3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4_AddStudent form4 = new Form4_AddStudent();

            form4.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5_settings form5 = new Form5_settings();
            form5.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form5_settings form5 = new Form5_settings();
            form5.Show();
        }

       
    }
}
