namespace GymManagementSystem
{
    partial class NewMember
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewMember));
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            dateTimePickerDOB = new DateTimePicker();
            txtMobile = new TextBox();
            txtEmail = new TextBox();
            dateTimePickerJoinDate = new DateTimePicker();
            comboBoxMembership = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            btnSave = new Button();
            btnReset = new Button();
            label11 = new Label();
            label12 = new Label();
            comboBoxStart = new ComboBox();
            comboBoxEnd = new ComboBox();
            label13 = new Label();
            label14 = new Label();
            mySqlCommand1 = new MySql.Data.MySqlClient.MySqlCommand();
            txtStreet = new TextBox();
            txtCity = new TextBox();
            txtProvince = new TextBox();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(122, 87);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(122, 144);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 1;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.BackColor = Color.Transparent;
            radioButton1.ForeColor = Color.White;
            radioButton1.Location = new Point(110, 199);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(51, 19);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "Male";
            radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.BackColor = Color.Transparent;
            radioButton2.ForeColor = Color.White;
            radioButton2.Location = new Point(167, 199);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(63, 19);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "Female";
            radioButton2.UseVisualStyleBackColor = false;
            // 
            // dateTimePickerDOB
            // 
            dateTimePickerDOB.Format = DateTimePickerFormat.Short;
            dateTimePickerDOB.Location = new Point(122, 252);
            dateTimePickerDOB.Name = "dateTimePickerDOB";
            dateTimePickerDOB.Size = new Size(100, 23);
            dateTimePickerDOB.TabIndex = 4;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(122, 301);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(100, 23);
            txtMobile.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(460, 90);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 6;
            // 
            // dateTimePickerJoinDate
            // 
            dateTimePickerJoinDate.Format = DateTimePickerFormat.Short;
            dateTimePickerJoinDate.Location = new Point(460, 140);
            dateTimePickerJoinDate.Name = "dateTimePickerJoinDate";
            dateTimePickerJoinDate.Size = new Size(100, 23);
            dateTimePickerJoinDate.TabIndex = 7;
            // 
            // comboBoxMembership
            // 
            comboBoxMembership.FormattingEnabled = true;
            comboBoxMembership.Items.AddRange(new object[] { "1 Month", "2 Month", "3 Month", "6 Month", "12 Month" });
            comboBoxMembership.Location = new Point(302, 385);
            comboBoxMembership.Name = "comboBoxMembership";
            comboBoxMembership.Size = new Size(121, 23);
            comboBoxMembership.TabIndex = 11;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(24, 89);
            label1.Name = "label1";
            label1.Size = new Size(92, 21);
            label1.TabIndex = 12;
            label1.Text = "First Name";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Image = (Image)resources.GetObject("label2.Image");
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(24, 144);
            label2.Name = "label2";
            label2.Size = new Size(90, 21);
            label2.TabIndex = 13;
            label2.Text = "Last Name";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Image = (Image)resources.GetObject("label3.Image");
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(32, 200);
            label3.Name = "label3";
            label3.Size = new Size(72, 21);
            label3.TabIndex = 14;
            label3.Text = "Gender";
            label3.TextAlign = ContentAlignment.TopRight;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.ImageAlign = ContentAlignment.MiddleLeft;
            label4.Location = new Point(10, 254);
            label4.Name = "label4";
            label4.Size = new Size(104, 21);
            label4.TabIndex = 15;
            label4.Text = "Date of Birth";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Image = (Image)resources.GetObject("label5.Image");
            label5.ImageAlign = ContentAlignment.MiddleLeft;
            label5.Location = new Point(24, 303);
            label5.Name = "label5";
            label5.Size = new Size(82, 21);
            label5.TabIndex = 16;
            label5.Text = "Mobile #";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Image = (Image)resources.GetObject("label6.Image");
            label6.ImageAlign = ContentAlignment.MiddleLeft;
            label6.Location = new Point(386, 87);
            label6.Name = "label6";
            label6.Size = new Size(64, 21);
            label6.TabIndex = 17;
            label6.Text = "Email";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Image = (Image)resources.GetObject("label7.Image");
            label7.ImageAlign = ContentAlignment.MiddleLeft;
            label7.Location = new Point(362, 140);
            label7.Name = "label7";
            label7.Size = new Size(88, 22);
            label7.TabIndex = 18;
            label7.Text = "Join Date";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Image = (Image)resources.GetObject("label8.Image");
            label8.ImageAlign = ContentAlignment.MiddleLeft;
            label8.Location = new Point(407, 178);
            label8.Name = "label8";
            label8.Size = new Size(89, 21);
            label8.TabIndex = 19;
            label8.Text = "Gym Time";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Image = (Image)resources.GetObject("label9.Image");
            label9.ImageAlign = ContentAlignment.TopLeft;
            label9.Location = new Point(418, 256);
            label9.Name = "label9";
            label9.Size = new Size(77, 21);
            label9.TabIndex = 20;
            label9.Text = "Address";
            label9.TextAlign = ContentAlignment.TopRight;
            // 
            // label10
            // 
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Image = (Image)resources.GetObject("label10.Image");
            label10.ImageAlign = ContentAlignment.MiddleLeft;
            label10.Location = new Point(179, 387);
            label10.Name = "label10";
            label10.Size = new Size(117, 21);
            label10.TabIndex = 21;
            label10.Text = "Membership Time";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSave
            // 
            btnSave.Image = (Image)resources.GetObject("btnSave.Image");
            btnSave.ImageAlign = ContentAlignment.MiddleLeft;
            btnSave.Location = new Point(202, 424);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 22;
            btnSave.Text = "Save";
            btnSave.TextAlign = ContentAlignment.MiddleRight;
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnReset
            // 
            btnReset.Image = (Image)resources.GetObject("btnReset.Image");
            btnReset.ImageAlign = ContentAlignment.MiddleLeft;
            btnReset.Location = new Point(309, 424);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 23;
            btnReset.Text = "Reset";
            btnReset.TextAlign = ContentAlignment.MiddleRight;
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Lime;
            label11.Location = new Point(202, 9);
            label11.Name = "label11";
            label11.Size = new Size(0, 45);
            label11.TabIndex = 24;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Lime;
            label12.Location = new Point(190, 18);
            label12.Name = "label12";
            label12.Size = new Size(207, 45);
            label12.TabIndex = 25;
            label12.Text = "Gym Fitness";
            // 
            // comboBoxStart
            // 
            comboBoxStart.FormattingEnabled = true;
            comboBoxStart.Items.AddRange(new object[] { "6:00AM ", "7:00AM", "8:00AM", "9:00AM", "10:00AM", "11:00AM", "12:00PM", "1:00PM", "2:00PM", "3:00PM", "4:00PM", "5:00PM", "6:00PM" });
            comboBoxStart.Location = new Point(319, 211);
            comboBoxStart.Name = "comboBoxStart";
            comboBoxStart.Size = new Size(121, 23);
            comboBoxStart.TabIndex = 10;
            // 
            // comboBoxEnd
            // 
            comboBoxEnd.FormattingEnabled = true;
            comboBoxEnd.Items.AddRange(new object[] { "7:00AM", "8:00AM", "9:00AM", "10:00AM", "11:00AM", "12:00PM", "1:00PM", "2:00PM", "3:00PM", "4:00PM", "5:00PM", "6:00PM", "7:00PM", "8:00PM" });
            comboBoxEnd.Location = new Point(499, 213);
            comboBoxEnd.Name = "comboBoxEnd";
            comboBoxEnd.Size = new Size(121, 23);
            comboBoxEnd.TabIndex = 26;
            // 
            // label13
            // 
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.White;
            label13.Image = (Image)resources.GetObject("label13.Image");
            label13.ImageAlign = ContentAlignment.MiddleLeft;
            label13.Location = new Point(256, 211);
            label13.Name = "label13";
            label13.Size = new Size(57, 21);
            label13.TabIndex = 27;
            label13.Text = "Start";
            label13.TextAlign = ContentAlignment.TopRight;
            // 
            // label14
            // 
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.White;
            label14.Image = (Image)resources.GetObject("label14.Image");
            label14.ImageAlign = ContentAlignment.MiddleLeft;
            label14.Location = new Point(448, 212);
            label14.Name = "label14";
            label14.Size = new Size(47, 21);
            label14.TabIndex = 28;
            label14.Text = "End";
            label14.TextAlign = ContentAlignment.TopRight;
            // 
            // mySqlCommand1
            // 
            mySqlCommand1.CacheAge = 0;
            mySqlCommand1.Connection = null;
            mySqlCommand1.EnableCaching = false;
            mySqlCommand1.Transaction = null;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(297, 290);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(100, 23);
            txtStreet.TabIndex = 29;
            // 
            // txtCity
            // 
            txtCity.Location = new Point(407, 290);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(100, 23);
            txtCity.TabIndex = 30;
            // 
            // txtProvince
            // 
            txtProvince.Location = new Point(520, 290);
            txtProvince.Name = "txtProvince";
            txtProvince.Size = new Size(100, 23);
            txtProvince.TabIndex = 31;
            // 
            // label15
            // 
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Image = (Image)resources.GetObject("label15.Image");
            label15.ImageAlign = ContentAlignment.MiddleLeft;
            label15.Location = new Point(309, 331);
            label15.Name = "label15";
            label15.Size = new Size(62, 21);
            label15.TabIndex = 32;
            label15.Text = "Street";
            label15.TextAlign = ContentAlignment.TopRight;
            // 
            // label16
            // 
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.White;
            label16.Image = (Image)resources.GetObject("label16.Image");
            label16.ImageAlign = ContentAlignment.MiddleLeft;
            label16.Location = new Point(435, 331);
            label16.Name = "label16";
            label16.Size = new Size(49, 21);
            label16.TabIndex = 33;
            label16.Text = "City";
            label16.TextAlign = ContentAlignment.TopRight;
            // 
            // label17
            // 
            label17.BackColor = Color.Transparent;
            label17.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.White;
            label17.Image = (Image)resources.GetObject("label17.Image");
            label17.ImageAlign = ContentAlignment.MiddleLeft;
            label17.Location = new Point(532, 331);
            label17.Name = "label17";
            label17.Size = new Size(79, 21);
            label17.TabIndex = 34;
            label17.Text = "Province";
            label17.TextAlign = ContentAlignment.TopRight;
            // 
            // NewMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(632, 492);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(txtProvince);
            Controls.Add(txtCity);
            Controls.Add(txtStreet);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(comboBoxEnd);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(btnReset);
            Controls.Add(btnSave);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBoxMembership);
            Controls.Add(comboBoxStart);
            Controls.Add(dateTimePickerJoinDate);
            Controls.Add(txtEmail);
            Controls.Add(txtMobile);
            Controls.Add(dateTimePickerDOB);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewMember";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Member";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private DateTimePicker dateTimePickerDOB;
        private TextBox txtMobile;
        private TextBox txtEmail;
        private DateTimePicker dateTimePickerJoinDate;
        private ComboBox comboBoxMembership;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button btnSave;
        private Button btnReset;
        private Label label11;
        private Label label12;
        private ComboBox comboBoxStart;
        private ComboBox comboBoxEnd;
        private Label label13;
        private Label label14;
        private MySql.Data.MySqlClient.MySqlCommand mySqlCommand1;
        private TextBox txtStreet;
        private TextBox txtCity;
        private TextBox txtProvince;
        private Label label15;
        private Label label16;
        private Label label17;
    }
}