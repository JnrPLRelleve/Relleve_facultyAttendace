namespace Faculty_attendance_Relleve
{
    partial class Form3_Reports
    {
        private const string V = "Form3_Reports";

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3_Reports));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnSettings_f3 = new Button();
            btnAddStudent_f3 = new Button();
            btnReports_f3 = new Button();
            btnAttendance_f3 = new Button();
            logout_f3 = new Button();
            lstview_student_f3 = new ListView();
            Name = new ColumnHeader();
            lstviewReports_f3 = new ListView();
            ReporList = new ColumnHeader();
            DateReport = new ColumnHeader();
            dateTimePicker1 = new DateTimePicker();
            lblReports = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnSettings_f3);
            panel1.Controls.Add(btnAddStudent_f3);
            panel1.Controls.Add(btnReports_f3);
            panel1.Controls.Add(btnAttendance_f3);
            panel1.Controls.Add(logout_f3);
            panel1.Location = new Point(3, -38);
            panel1.Name = "panel1";
            panel1.Size = new Size(279, 861);
            panel1.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(37, 64);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            // 
            // btnSettings_f3
            // 
            btnSettings_f3.BackColor = Color.Lavender;
            btnSettings_f3.Location = new Point(24, 473);
            btnSettings_f3.Name = "btnSettings_f3";
            btnSettings_f3.Size = new Size(232, 40);
            btnSettings_f3.TabIndex = 16;
            btnSettings_f3.Text = "Settings";
            btnSettings_f3.UseVisualStyleBackColor = false;
            btnSettings_f3.Click += btnSettings_f3_Click;
            // 
            // btnAddStudent_f3
            // 
            btnAddStudent_f3.BackColor = Color.Lavender;
            btnAddStudent_f3.Location = new Point(24, 401);
            btnAddStudent_f3.Name = "btnAddStudent_f3";
            btnAddStudent_f3.Size = new Size(232, 40);
            btnAddStudent_f3.TabIndex = 15;
            btnAddStudent_f3.Text = "Add Student";
            btnAddStudent_f3.UseVisualStyleBackColor = false;
            btnAddStudent_f3.Click += btnAddStudent_f3_Click;
            // 
            // btnReports_f3
            // 
            btnReports_f3.BackColor = Color.Lavender;
            btnReports_f3.Location = new Point(24, 328);
            btnReports_f3.Name = "btnReports_f3";
            btnReports_f3.Size = new Size(232, 40);
            btnReports_f3.TabIndex = 14;
            btnReports_f3.Text = "Reports";
            btnReports_f3.UseVisualStyleBackColor = false;
            btnReports_f3.Click += btnReports_Click;
            // 
            // btnAttendance_f3
            // 
            btnAttendance_f3.BackColor = Color.Lavender;
            btnAttendance_f3.Location = new Point(24, 256);
            btnAttendance_f3.Name = "btnAttendance_f3";
            btnAttendance_f3.Size = new Size(232, 40);
            btnAttendance_f3.TabIndex = 13;
            btnAttendance_f3.Text = "Attendance";
            btnAttendance_f3.UseVisualStyleBackColor = false;
            btnAttendance_f3.Click += btnAttendance_f3_Click;
            // 
            // logout_f3
            // 
            logout_f3.BackColor = Color.Red;
            logout_f3.Location = new Point(48, 557);
            logout_f3.Name = "logout_f3";
            logout_f3.Size = new Size(176, 35);
            logout_f3.TabIndex = 4;
            logout_f3.Text = "Logout";
            logout_f3.UseVisualStyleBackColor = false;
            logout_f3.Click += logout_f3_Click;
            // 
            // lstview_student_f3
            // 
            lstview_student_f3.BackColor = SystemColors.Info;
            lstview_student_f3.Columns.AddRange(new ColumnHeader[] { Name });
            lstview_student_f3.GridLines = true;
            lstview_student_f3.Location = new Point(742, 171);
            lstview_student_f3.Name = "lstview_student_f3";
            lstview_student_f3.Size = new Size(584, 351);
            lstview_student_f3.TabIndex = 8;
            lstview_student_f3.UseCompatibleStateImageBehavior = false;
            lstview_student_f3.View = View.Details;
            lstview_student_f3.SelectedIndexChanged += lstview_student_f3_SelectedIndexChanged;
            // 
            // Name
            // 
            Name.Text = "STUDENT LIST REPORT";
            Name.Width = 900;
            // 
            // lstviewReports_f3
            // 
            lstviewReports_f3.BackColor = SystemColors.Info;
            lstviewReports_f3.Columns.AddRange(new ColumnHeader[] { ReporList, DateReport });
            lstviewReports_f3.GridLines = true;
            lstviewReports_f3.Location = new Point(335, 171);
            lstviewReports_f3.Name = "lstviewReports_f3";
            lstviewReports_f3.Size = new Size(356, 355);
            lstviewReports_f3.TabIndex = 10;
            lstviewReports_f3.UseCompatibleStateImageBehavior = false;
            lstviewReports_f3.View = View.Details;
            lstviewReports_f3.SelectedIndexChanged += lstviewReports_f3_SelectedIndexChanged;
            // 
            // ReporList
            // 
            ReporList.Text = "Report List";
            ReporList.Width = 150;
            // 
            // DateReport
            // 
            DateReport.Text = "Report Date";
            DateReport.Width = 300;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(335, 127);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 11;
            // 
            // lblReports
            // 
            lblReports.AutoSize = true;
            lblReports.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReports.Location = new Point(335, 36);
            lblReports.Name = "lblReports";
            lblReports.Size = new Size(346, 50);
            lblReports.TabIndex = 12;
            lblReports.Text = "Attendance Reports";
            // 
            // Form3_Reports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1366, 581);
            Controls.Add(lblReports);
            Controls.Add(dateTimePicker1);
            Controls.Add(lstviewReports_f3);
            Controls.Add(lstview_student_f3);
            Controls.Add(panel1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3_Reports";
            Load += Form3_Reports_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Panel panel1;
        private Button btnSettings_f3;
        private Button btnAddStudent_f3;
        private Button btnReports_f3;
        private Button btnAttendance_f3;
        private Button logout_f3;
        private ListView lstview_student_f3;
        private ColumnHeader Name;
        private ListView lstviewReports_f3;
        private ColumnHeader ReporList;
        private ColumnHeader DateReport;
        private DateTimePicker dateTimePicker1;
        private Label lblReports;
        private PictureBox pictureBox1;
    }
}