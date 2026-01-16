namespace Faculty_attendance_Relleve
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnSettingsform = new Button();
            btnAddstudent_form = new Button();
            btnReport_form = new Button();
            btnAttendance_form = new Button();
            button4 = new Button();
            tbxName = new TextBox();
            lblSection = new Label();
            label6 = new Label();
            btnDelete = new Button();
            btnAbsent = new Button();
            btnPresent = new Button();
            label1 = new Label();
            lstpresent = new ListBox();
            btnSubmit = new Button();
            label2 = new Label();
            lstabsent = new ListBox();
            lststudent = new ListBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dateTimePicker1 = new DateTimePicker();
            tbxDate = new TextBox();
            lblGender = new Label();
            lblCourse = new Label();
            cbxCourse = new ComboBox();
            cbxGender = new ComboBox();
            cbxSection = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnSettingsform);
            panel1.Controls.Add(btnAddstudent_form);
            panel1.Controls.Add(btnReport_form);
            panel1.Controls.Add(btnAttendance_form);
            panel1.Controls.Add(button4);
            panel1.Location = new Point(0, -5);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(319, 1093);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(39, 33);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(226, 212);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 39;
            pictureBox1.TabStop = false;
            // 
            // btnSettingsform
            // 
            btnSettingsform.BackColor = Color.Lavender;
            btnSettingsform.Location = new Point(31, 574);
            btnSettingsform.Margin = new Padding(3, 4, 3, 4);
            btnSettingsform.Name = "btnSettingsform";
            btnSettingsform.Size = new Size(257, 56);
            btnSettingsform.TabIndex = 16;
            btnSettingsform.Text = "Settings";
            btnSettingsform.UseVisualStyleBackColor = false;
            btnSettingsform.Click += button3_Click;
            // 
            // btnAddstudent_form
            // 
            btnAddstudent_form.BackColor = Color.Lavender;
            btnAddstudent_form.Location = new Point(31, 474);
            btnAddstudent_form.Margin = new Padding(3, 4, 3, 4);
            btnAddstudent_form.Name = "btnAddstudent_form";
            btnAddstudent_form.Size = new Size(257, 56);
            btnAddstudent_form.TabIndex = 15;
            btnAddstudent_form.Text = "Add Student";
            btnAddstudent_form.UseVisualStyleBackColor = false;
            btnAddstudent_form.Click += button2_Click;
            // 
            // btnReport_form
            // 
            btnReport_form.BackColor = Color.Lavender;
            btnReport_form.Location = new Point(31, 377);
            btnReport_form.Margin = new Padding(3, 4, 3, 4);
            btnReport_form.Name = "btnReport_form";
            btnReport_form.Size = new Size(257, 56);
            btnReport_form.TabIndex = 14;
            btnReport_form.Text = "Reports";
            btnReport_form.UseVisualStyleBackColor = false;
            btnReport_form.Click += button1_Click;
            // 
            // btnAttendance_form
            // 
            btnAttendance_form.BackColor = Color.Lavender;
            btnAttendance_form.Location = new Point(31, 292);
            btnAttendance_form.Margin = new Padding(3, 4, 3, 4);
            btnAttendance_form.Name = "btnAttendance_form";
            btnAttendance_form.Size = new Size(257, 56);
            btnAttendance_form.TabIndex = 13;
            btnAttendance_form.Text = "Attendance";
            btnAttendance_form.UseVisualStyleBackColor = false;
            btnAttendance_form.Click += btnRep_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.Location = new Point(64, 677);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(201, 47);
            button4.TabIndex = 4;
            button4.Text = "Logout";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // tbxName
            // 
            tbxName.Location = new Point(394, 287);
            tbxName.Margin = new Padding(3, 4, 3, 4);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(270, 27);
            tbxName.TabIndex = 13;
            // 
            // lblSection
            // 
            lblSection.AutoSize = true;
            lblSection.Location = new Point(394, 413);
            lblSection.Name = "lblSection";
            lblSection.Size = new Size(65, 20);
            lblSection.TabIndex = 12;
            lblSection.Text = "Section: ";
            lblSection.Click += lblSection_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(394, 247);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 11;
            label6.Text = "Name:";
            label6.Click += label6_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(914, 632);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(210, 35);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Remove Student";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAbsent
            // 
            btnAbsent.BackColor = Color.Yellow;
            btnAbsent.Location = new Point(654, 632);
            btnAbsent.Margin = new Padding(3, 4, 3, 4);
            btnAbsent.Name = "btnAbsent";
            btnAbsent.Size = new Size(210, 35);
            btnAbsent.TabIndex = 7;
            btnAbsent.Text = "Add Absent";
            btnAbsent.UseVisualStyleBackColor = false;
            btnAbsent.Click += btnAbsent_Click;
            // 
            // btnPresent
            // 
            btnPresent.BackColor = Color.FromArgb(192, 255, 192);
            btnPresent.Location = new Point(394, 632);
            btnPresent.Margin = new Padding(3, 4, 3, 4);
            btnPresent.Name = "btnPresent";
            btnPresent.Size = new Size(210, 35);
            btnPresent.TabIndex = 6;
            btnPresent.Text = "Add Present";
            btnPresent.UseVisualStyleBackColor = false;
            btnPresent.Click += button1_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(394, 56);
            label1.Name = "label1";
            label1.Size = new Size(424, 62);
            label1.TabIndex = 1;
            label1.Text = "Faculty Attendance";
            label1.Click += label1_Click;
            // 
            // lstpresent
            // 
            lstpresent.BackColor = SystemColors.Info;
            lstpresent.FormattingEnabled = true;
            lstpresent.Location = new Point(747, 247);
            lstpresent.Margin = new Padding(3, 4, 3, 4);
            lstpresent.Name = "lstpresent";
            lstpresent.Size = new Size(226, 344);
            lstpresent.TabIndex = 3;
            lstpresent.SelectedIndexChanged += button1_Click_1;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(192, 255, 192);
            btnSubmit.Location = new Point(1281, 620);
            btnSubmit.Margin = new Padding(3, 4, 3, 4);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(201, 47);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit Report";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(1148, 64);
            label2.Name = "label2";
            label2.Size = new Size(115, 54);
            label2.TabIndex = 2;
            label2.Text = "Date:";
            // 
            // lstabsent
            // 
            lstabsent.BackColor = SystemColors.Info;
            lstabsent.FormattingEnabled = true;
            lstabsent.Location = new Point(997, 247);
            lstabsent.Margin = new Padding(3, 4, 3, 4);
            lstabsent.Name = "lstabsent";
            lstabsent.Size = new Size(226, 344);
            lstabsent.TabIndex = 6;
            lstabsent.SelectedIndexChanged += lstabsent_SelectedIndexChanged;
            // 
            // lststudent
            // 
            lststudent.BackColor = SystemColors.Info;
            lststudent.FormattingEnabled = true;
            lststudent.Location = new Point(1256, 247);
            lststudent.Margin = new Padding(3, 4, 3, 4);
            lststudent.Name = "lststudent";
            lststudent.Size = new Size(226, 344);
            lststudent.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(737, 175);
            label3.Name = "label3";
            label3.Size = new Size(155, 54);
            label3.TabIndex = 8;
            label3.Text = "Present";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(1004, 175);
            label4.Name = "label4";
            label4.Size = new Size(148, 54);
            label4.TabIndex = 9;
            label4.Text = "Absent";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(1257, 175);
            label5.Name = "label5";
            label5.Size = new Size(179, 54);
            label5.TabIndex = 10;
            label5.Text = "Students";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(1263, 53);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(228, 27);
            dateTimePicker1.TabIndex = 11;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // tbxDate
            // 
            tbxDate.Location = new Point(1263, 92);
            tbxDate.Margin = new Padding(3, 4, 3, 4);
            tbxDate.Name = "tbxDate";
            tbxDate.Size = new Size(228, 27);
            tbxDate.TabIndex = 12;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(394, 497);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(60, 20);
            lblGender.TabIndex = 16;
            lblGender.Text = "Gender:";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(394, 331);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(57, 20);
            lblCourse.TabIndex = 15;
            lblCourse.Text = "Course:";
            lblCourse.Click += label8_Click;
            // 
            // cbxCourse
            // 
            cbxCourse.FormattingEnabled = true;
            cbxCourse.Items.AddRange(new object[] { "BSIT", "BSCS", "BSCPE", "DIT", "DCPET" });
            cbxCourse.Location = new Point(394, 360);
            cbxCourse.Margin = new Padding(3, 4, 3, 4);
            cbxCourse.Name = "cbxCourse";
            cbxCourse.Size = new Size(270, 28);
            cbxCourse.TabIndex = 17;
            cbxCourse.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cbxGender
            // 
            cbxGender.FormattingEnabled = true;
            cbxGender.Items.AddRange(new object[] { "MALE", "FEMALE" });
            cbxGender.Location = new Point(394, 549);
            cbxGender.Margin = new Padding(3, 4, 3, 4);
            cbxGender.Name = "cbxGender";
            cbxGender.Size = new Size(270, 28);
            cbxGender.TabIndex = 18;
            // 
            // cbxSection
            // 
            cbxSection.FormattingEnabled = true;
            cbxSection.Items.AddRange(new object[] { "1-1", "1-2", "2-1", "2-1", "3-1", "3-2", "4-1", "4-2" });
            cbxSection.Location = new Point(394, 459);
            cbxSection.Margin = new Padding(3, 4, 3, 4);
            cbxSection.Name = "cbxSection";
            cbxSection.Size = new Size(270, 28);
            cbxSection.TabIndex = 19;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1515, 733);
            Controls.Add(cbxSection);
            Controls.Add(cbxGender);
            Controls.Add(cbxCourse);
            Controls.Add(lblGender);
            Controls.Add(lblCourse);
            Controls.Add(tbxDate);
            Controls.Add(tbxName);
            Controls.Add(lblSection);
            Controls.Add(dateTimePicker1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnDelete);
            Controls.Add(label3);
            Controls.Add(btnAbsent);
            Controls.Add(lststudent);
            Controls.Add(btnPresent);
            Controls.Add(lstabsent);
            Controls.Add(btnSubmit);
            Controls.Add(lstpresent);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Faculty Attendance";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button4;
        private ListBox lstpresent;
        private Button btnSubmit;
        private Label label2;
        private ListBox lstabsent;
        private ListBox lststudent;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button btnPresent;
        private Label label6;
        private TextBox textBox3;
        private TextBox tbxSec;
        private Button btnDelete;
        private Button btnAbsent;
        private Label lblSection;
        private TextBox tbxName;
        private TextBox tbxDate;
        private Button btnAttendance_form;
        private TextBox tbxCourse;
        private Label lblGender;
        private Label lblCourse;
        private TextBox tbxGender;
        private Button btnSettingsform;
        private Button btnAddstudent_form;
        private Button btnReport_form;
        private ComboBox cbxCourse;
        private ComboBox cbxGender;
        private ComboBox cbxSection;
        private PictureBox pictureBox1;
    }
}
