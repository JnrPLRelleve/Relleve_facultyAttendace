namespace Faculty_attendance_Relleve
{
    partial class Form2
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
            lblWelcom = new Label();
            tbxMpin = new TextBox();
            btnEnter = new Button();
            tbxPass = new TextBox();
            lblpass = new Label();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblWelcom
            // 
            lblWelcom.AutoSize = true;
            lblWelcom.Font = new Font("Segoe UI Semibold", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcom.Location = new Point(237, 35);
            lblWelcom.Name = "lblWelcom";
            lblWelcom.Size = new Size(265, 62);
            lblWelcom.TabIndex = 2;
            lblWelcom.Text = "TYPE MPIN";
            // 
            // tbxMpin
            // 
            tbxMpin.Font = new Font("Segoe UI", 16.2F);
            tbxMpin.Location = new Point(137, 116);
            tbxMpin.Margin = new Padding(3, 4, 3, 4);
            tbxMpin.Name = "tbxMpin";
            tbxMpin.Size = new Size(447, 43);
            tbxMpin.TabIndex = 3;
            tbxMpin.TextChanged += textBox1_TextChanged;
            // 
            // btnEnter
            // 
            btnEnter.BackColor = Color.Lime;
            btnEnter.Location = new Point(470, 367);
            btnEnter.Margin = new Padding(3, 4, 3, 4);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(107, 30);
            btnEnter.TabIndex = 4;
            btnEnter.Text = "ENTER";
            btnEnter.UseVisualStyleBackColor = false;
            btnEnter.Click += btnEnter_Click;
            // 
            // tbxPass
            // 
            tbxPass.Font = new Font("Segoe UI", 16.2F);
            tbxPass.Location = new Point(137, 275);
            tbxPass.Margin = new Padding(3, 4, 3, 4);
            tbxPass.Name = "tbxPass";
            tbxPass.Size = new Size(447, 43);
            tbxPass.TabIndex = 5;
            tbxPass.TextChanged += textBox1_TextChanged_1;
            // 
            // lblpass
            // 
            lblpass.AutoSize = true;
            lblpass.Font = new Font("Segoe UI Semibold", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblpass.Location = new Point(188, 193);
            lblpass.Name = "lblpass";
            lblpass.Size = new Size(368, 62);
            lblpass.TabIndex = 6;
            lblpass.Text = "TYPE PASSWOD";
            lblpass.Click += label1_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Red;
            btnExit.Location = new Point(143, 367);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(107, 30);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit Application";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 429);
            Controls.Add(btnExit);
            Controls.Add(lblpass);
            Controls.Add(tbxPass);
            Controls.Add(btnEnter);
            Controls.Add(tbxMpin);
            Controls.Add(lblWelcom);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblWelcom;
        private TextBox tbxMpin;
        private Button btnEnter;
        private TextBox tbxPass;
        private Label lblpass;
        private Button btnExit;
    }
}