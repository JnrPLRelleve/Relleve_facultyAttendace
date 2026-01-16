namespace Faculty_attendance_Relleve
{
    partial class Form5_settings
    {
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
            lblSettingss = new Label();
            label1 = new Label();
            label2 = new Label();
            tbxNewMpin = new TextBox();
            tbxNewPass = new TextBox();
            button1 = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblSettingss
            // 
            lblSettingss.AutoSize = true;
            lblSettingss.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSettingss.Location = new Point(147, 46);
            lblSettingss.Name = "lblSettingss";
            lblSettingss.Size = new Size(373, 62);
            lblSettingss.TabIndex = 0;
            lblSettingss.Text = "Security Settings";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F);
            label1.Location = new Point(147, 162);
            label1.Name = "label1";
            label1.Size = new Size(133, 37);
            label1.TabIndex = 1;
            label1.Text = "Set MPIN:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F);
            label2.Location = new Point(147, 282);
            label2.Name = "label2";
            label2.Size = new Size(178, 37);
            label2.TabIndex = 2;
            label2.Text = "Set Password:";
            // 
            // tbxNewMpin
            // 
            tbxNewMpin.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbxNewMpin.Location = new Point(323, 162);
            tbxNewMpin.Margin = new Padding(3, 4, 3, 4);
            tbxNewMpin.Name = "tbxNewMpin";
            tbxNewMpin.Size = new Size(411, 47);
            tbxNewMpin.TabIndex = 3;
            tbxNewMpin.TextChanged += textBox1_TextChanged;
            // 
            // tbxNewPass
            // 
            tbxNewPass.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbxNewPass.Location = new Point(323, 270);
            tbxNewPass.Margin = new Padding(3, 4, 3, 4);
            tbxNewPass.Name = "tbxNewPass";
            tbxNewPass.Size = new Size(411, 47);
            tbxNewPass.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 255, 128);
            button1.Location = new Point(543, 378);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(191, 61);
            button1.TabIndex = 5;
            button1.Text = "SAVE";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(147, 378);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(191, 61);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // Form5_settings
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 128, 255);
            ClientSize = new Size(881, 486);
            Controls.Add(btnCancel);
            Controls.Add(button1);
            Controls.Add(tbxNewPass);
            Controls.Add(tbxNewMpin);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblSettingss);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form5_settings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form5_settings";
            Load += Form5_settings_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSettingss;
        private Label label1;
        private Label label2;
        private TextBox tbxNewMpin;
        private TextBox tbxNewPass;
        private Button button1;
        private Button btnCancel;
    }
}