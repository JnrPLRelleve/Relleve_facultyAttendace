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
    public partial class Form3_Reports : Form
    {
        private Dictionary<string, List<string>> reports = new Dictionary<string, List<string>>();
        private Dictionary<string, string> reportDates = new Dictionary<string, string>();
        private int reportCounter = 1;

        public Form3_Reports()
        {
            InitializeComponent();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {

        }

        private void lstview_student_f3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void LoadData(
            List<string> student,
            string reportDate)
        {
            string reportName = "Report" + reportCounter;
            reportCounter++;

            List<string> reportData = new List<string>();
            reportData.AddRange(student.Select(s => "Student: " + s));

            reports[reportName] = reportData;
            reportDates[reportName] = reportDate;

            // Add report to ListView (with date)
            ListViewItem item = new ListViewItem(reportName);
            item.SubItems.Add(reportDate);   // Date column
            lstviewReports_f3.Items.Add(item);
        }


        private void Form3_Reports_Load(object sender, EventArgs e)
        {

        }

        private void lstviewReports_f3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstviewReports_f3.SelectedItems.Count == 0) return;

            string reportName = lstviewReports_f3.SelectedItems[0].Text;

            lstview_student_f3.Items.Clear();

            if (reports.ContainsKey(reportName))
            {
                foreach (var student in reports[reportName])
                {
                    lstview_student_f3.Items.Add(new ListViewItem(student));
                }
            }
        }

        private void btnAddStudent_f3_Click(object sender, EventArgs e)
        {
            Form4_AddStudent form4 = new Form4_AddStudent();

            form4.Show();
            this.Hide();
        }

        private void btnAttendance_f3_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();
            this.Hide();
        }

        private void btnSettings_f3_Click(object sender, EventArgs e)
        {
            Form5_settings form5 = new Form5_settings();
            form5.Show();
        }

        private void logout_f3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();

            // Hide the current form (Form4)
            this.Hide();
        }
    }
}
