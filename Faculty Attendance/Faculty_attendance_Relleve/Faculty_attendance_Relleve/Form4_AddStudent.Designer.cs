namespace Faculty_attendance_Relleve
{
    partial class Form4_AddStudent
    {
        private const string V = "Form4_AddStudent";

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4_AddStudent));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnSettings_f4 = new Button();
            btnReports_f4 = new Button();
            btnAddStudent_f4 = new Button();
            logout_f4 = new Button();
            btnAttendance_f4 = new Button();
            cbxSection_f4 = new ComboBox();
            cbxGender_f4 = new ComboBox();
            cbxCourse_f4 = new ComboBox();
            lblGender = new Label();
            lblCourse = new Label();
            lblSection = new Label();
            label6 = new Label();
            linkLabel1 = new LinkLabel();
            label1 = new Label();
            cbxSort = new ComboBox();
            listViewStudentlist_f4 = new ListView();
            name = new ColumnHeader();
            course = new ColumnHeader();
            section = new ColumnHeader();
            gender = new ColumnHeader();
            btnDelete_f4 = new Button();
            btnAddStudent__f4 = new Button();
            tbxName_f4 = new TextBox();
            lblSort = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnSettings_f4);
            panel1.Controls.Add(btnReports_f4);
            panel1.Controls.Add(btnAddStudent_f4);
            panel1.Controls.Add(logout_f4);
            panel1.Controls.Add(btnAttendance_f4);
            panel1.Location = new Point(2, -72);
            panel1.Name = "panel1";
            panel1.Size = new Size(295, 929);
            panel1.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(46, 116);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(198, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 37;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // btnSettings_f4
            // 
            btnSettings_f4.BackColor = Color.Lavender;
            btnSettings_f4.Location = new Point(26, 538);
            btnSettings_f4.Name = "btnSettings_f4";
            btnSettings_f4.Size = new Size(238, 41);
            btnSettings_f4.TabIndex = 21;
            btnSettings_f4.Text = "Settings";
            btnSettings_f4.UseVisualStyleBackColor = false;
            btnSettings_f4.Click += btnSettings_f4_Click;
            // 
            // btnReports_f4
            // 
            btnReports_f4.BackColor = Color.Lavender;
            btnReports_f4.Location = new Point(26, 402);
            btnReports_f4.Name = "btnReports_f4";
            btnReports_f4.Size = new Size(238, 41);
            btnReports_f4.TabIndex = 19;
            btnReports_f4.Text = "Reports";
            btnReports_f4.UseVisualStyleBackColor = false;
            btnReports_f4.Click += btnReports_f4_Click;
            // 
            // btnAddStudent_f4
            // 
            btnAddStudent_f4.BackColor = Color.Lavender;
            btnAddStudent_f4.Location = new Point(26, 470);
            btnAddStudent_f4.Name = "btnAddStudent_f4";
            btnAddStudent_f4.Size = new Size(238, 41);
            btnAddStudent_f4.TabIndex = 20;
            btnAddStudent_f4.Text = "Add Student";
            btnAddStudent_f4.UseVisualStyleBackColor = false;
            btnAddStudent_f4.Click += btnAddStudent_Click;
            // 
            // logout_f4
            // 
            logout_f4.BackColor = Color.Red;
            logout_f4.Location = new Point(55, 629);
            logout_f4.Name = "logout_f4";
            logout_f4.Size = new Size(176, 35);
            logout_f4.TabIndex = 17;
            logout_f4.Text = "Logout";
            logout_f4.UseVisualStyleBackColor = false;
            logout_f4.Click += button4_Click;
            // 
            // btnAttendance_f4
            // 
            btnAttendance_f4.BackColor = Color.Lavender;
            btnAttendance_f4.Location = new Point(26, 328);
            btnAttendance_f4.Name = "btnAttendance_f4";
            btnAttendance_f4.Size = new Size(238, 41);
            btnAttendance_f4.TabIndex = 18;
            btnAttendance_f4.Text = "Attendance";
            btnAttendance_f4.UseVisualStyleBackColor = false;
            btnAttendance_f4.Click += btnAttendance_f4_Click;
            // 
            // cbxSection_f4
            // 
            cbxSection_f4.FormattingEnabled = true;
            cbxSection_f4.Items.AddRange(new object[] { "1-1", "1-2", "2-1", "2-1", "3-1", "3-2", "4-1", "4-2" });
            cbxSection_f4.Location = new Point(852, 124);
            cbxSection_f4.Name = "cbxSection_f4";
            cbxSection_f4.Size = new Size(232, 23);
            cbxSection_f4.TabIndex = 27;
            // 
            // cbxGender_f4
            // 
            cbxGender_f4.FormattingEnabled = true;
            cbxGender_f4.Items.AddRange(new object[] { "MALE", "FEMALE" });
            cbxGender_f4.Location = new Point(852, 183);
            cbxGender_f4.Name = "cbxGender_f4";
            cbxGender_f4.Size = new Size(232, 23);
            cbxGender_f4.TabIndex = 26;
            cbxGender_f4.SelectedIndexChanged += cbxGender_SelectedIndexChanged_1;
            // 
            // cbxCourse_f4
            // 
            cbxCourse_f4.FormattingEnabled = true;
            cbxCourse_f4.Items.AddRange(new object[] { "BSIT", "BSCS", "BSCPE", "DIT", "DCPET" });
            cbxCourse_f4.Location = new Point(453, 186);
            cbxCourse_f4.Name = "cbxCourse_f4";
            cbxCourse_f4.Size = new Size(232, 23);
            cbxCourse_f4.TabIndex = 25;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(762, 183);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(48, 15);
            lblGender.TabIndex = 24;
            lblGender.Text = "Gender:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(369, 186);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(47, 15);
            lblCourse.TabIndex = 23;
            lblCourse.Text = "Course:";
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(762, 124);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(52, 15);
            lblSection.TabIndex = 21;
            lblSection.Text = "Section: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(369, 124);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 20;
            label6.Text = "Name:";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(442, 53);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(0, 15);
            linkLabel1.TabIndex = 28;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(369, 40);
            label1.Name = "label1";
            label1.Size = new Size(264, 50);
            label1.TabIndex = 29;
            label1.Text = "ADD STUDENT";
            // 
            // cbxSort
            // 
            cbxSort.FormattingEnabled = true;
            cbxSort.Items.AddRange(new object[] { "Name", "Course", "Section", "Gender" });
            cbxSort.Location = new Point(451, 259);
            cbxSort.Name = "cbxSort";
            cbxSort.Size = new Size(200, 23);
            cbxSort.TabIndex = 31;
            cbxSort.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // listViewStudentlist_f4
            // 
            listViewStudentlist_f4.BackColor = SystemColors.Info;
            listViewStudentlist_f4.Columns.AddRange(new ColumnHeader[] { name, course, section, gender });
            listViewStudentlist_f4.GridLines = true;
            listViewStudentlist_f4.Location = new Point(360, 292);
            listViewStudentlist_f4.Name = "listViewStudentlist_f4";
            listViewStudentlist_f4.Size = new Size(754, 248);
            listViewStudentlist_f4.TabIndex = 30;
            listViewStudentlist_f4.UseCompatibleStateImageBehavior = false;
            listViewStudentlist_f4.View = View.Details;
            listViewStudentlist_f4.SelectedIndexChanged += listViewStudentlist__f4_SelectedIndexChanged;
            // 
            // name
            // 
            name.Text = "Names:";
            name.Width = 300;
            // 
            // course
            // 
            course.Text = "Course";
            course.Width = 190;
            // 
            // section
            // 
            section.Text = "Section";
            section.Width = 190;
            // 
            // gender
            // 
            gender.Text = "Gender";
            gender.Width = 190;
            // 
            // btnDelete_f4
            // 
            btnDelete_f4.BackColor = Color.Red;
            btnDelete_f4.Location = new Point(930, 557);
            btnDelete_f4.Name = "btnDelete_f4";
            btnDelete_f4.Size = new Size(184, 35);
            btnDelete_f4.TabIndex = 34;
            btnDelete_f4.Text = "Remove Student";
            btnDelete_f4.UseVisualStyleBackColor = false;
            btnDelete_f4.Click += btnDelete_Click;
            // 
            // btnAddStudent__f4
            // 
            btnAddStudent__f4.BackColor = Color.FromArgb(192, 255, 192);
            btnAddStudent__f4.Location = new Point(900, 228);
            btnAddStudent__f4.Name = "btnAddStudent__f4";
            btnAddStudent__f4.Size = new Size(185, 32);
            btnAddStudent__f4.TabIndex = 33;
            btnAddStudent__f4.Text = "Add Student";
            btnAddStudent__f4.UseVisualStyleBackColor = false;
            btnAddStudent__f4.Click += btnAddStudent__f4_Click;
            // 
            // tbxName_f4
            // 
            tbxName_f4.Location = new Point(453, 124);
            tbxName_f4.Name = "tbxName_f4";
            tbxName_f4.Size = new Size(232, 23);
            tbxName_f4.TabIndex = 35;
            tbxName_f4.TextChanged += textBox1_TextChanged;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(367, 259);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(31, 15);
            lblSort.TabIndex = 36;
            lblSort.Text = "Sort:";
            lblSort.Click += lblSort_Click;
            // 
            // Form4_AddStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 625);
            Controls.Add(lblSort);
            Controls.Add(tbxName_f4);
            Controls.Add(btnDelete_f4);
            Controls.Add(btnAddStudent__f4);
            Controls.Add(cbxSort);
            Controls.Add(listViewStudentlist_f4);
            Controls.Add(label1);
            Controls.Add(linkLabel1);
            Controls.Add(cbxSection_f4);
            Controls.Add(cbxGender_f4);
            Controls.Add(cbxCourse_f4);
            Controls.Add(lblGender);
            Controls.Add(lblCourse);
            Controls.Add(lblSection);
            Controls.Add(label6);
            Controls.Add(panel1);
            Name = "Form4_AddStudent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form4_AddStudent";
            Load += Form4_AddStudent_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnSettings_f4;
        private Button btnReports_f4;
        private Button btnAddStudent_f4;
        private Button logout_f4;
        private Button btnAttendance_f4;
        private ComboBox cbxSection_f4;
        private ComboBox cbxGender_f4;
        private ComboBox cbxCourse_f4;
        private Label lblGender;
        private Label lblCourse;
        private Label lblSection;
        private Label label6;
        private LinkLabel linkLabel1;
        private Label label1;
        private ComboBox cbxSort;
        private ListView listViewStudentlist_f4;
        private Button btnDelete_f4;
        private Button btnAddStudent__f4;
        private TextBox tbxName_f4;
        private ColumnHeader name;
        private ColumnHeader course;
        private ColumnHeader section;
        private ColumnHeader gender;
        private Label lblSort;
        private PictureBox pictureBox1;
    }
}