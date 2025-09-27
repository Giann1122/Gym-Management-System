namespace GymManagementSystem
{
    partial class Equipment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Equipment));
            label12 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtEquipName = new TextBox();
            txtMuscleUsed = new TextBox();
            txtDescription = new RichTextBox();
            dateTimePickerDeliveryDate = new DateTimePicker();
            txtCost = new TextBox();
            btnSave = new Button();
            btnReset = new Button();
            btnViewEquipment = new Button();
            SuspendLayout();
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Lime;
            label12.Location = new Point(182, 23);
            label12.Name = "label12";
            label12.Size = new Size(207, 45);
            label12.TabIndex = 27;
            label12.Text = "Gym Fitness";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(49, 95);
            label1.Name = "label1";
            label1.Size = new Size(115, 17);
            label1.TabIndex = 28;
            label1.Text = "Equipment Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(71, 150);
            label2.Name = "label2";
            label2.Size = new Size(79, 17);
            label2.TabIndex = 29;
            label2.Text = "Description";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(71, 257);
            label3.Name = "label3";
            label3.Size = new Size(85, 17);
            label3.TabIndex = 30;
            label3.Text = "Mucles Used";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(71, 299);
            label4.Name = "label4";
            label4.Size = new Size(93, 17);
            label4.TabIndex = 31;
            label4.Text = "Delivery Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(85, 341);
            label5.Name = "label5";
            label5.Size = new Size(35, 17);
            label5.TabIndex = 32;
            label5.Text = "Cost";
            // 
            // txtEquipName
            // 
            txtEquipName.Location = new Point(174, 94);
            txtEquipName.Name = "txtEquipName";
            txtEquipName.Size = new Size(215, 23);
            txtEquipName.TabIndex = 33;
            // 
            // txtMuscleUsed
            // 
            txtMuscleUsed.Location = new Point(174, 257);
            txtMuscleUsed.Name = "txtMuscleUsed";
            txtMuscleUsed.Size = new Size(215, 23);
            txtMuscleUsed.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(174, 149);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(289, 96);
            txtDescription.TabIndex = 34;
            txtDescription.Text = "";
            // 
            // dateTimePickerDeliveryDate
            // 
            dateTimePickerDeliveryDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDeliveryDate.Location = new Point(174, 299);
            dateTimePickerDeliveryDate.Name = "dateTimePickerDeliveryDate";
            dateTimePickerDeliveryDate.Size = new Size(215, 23);
            dateTimePickerDeliveryDate.TabIndex = 35;
            // 
            // txtCost
            // 
            txtCost.Location = new Point(174, 335);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(215, 23);
            txtCost.TabIndex = 36;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(151, 445);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 37;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(244, 445);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 38;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnViewEquipment
            // 
            btnViewEquipment.Location = new Point(333, 445);
            btnViewEquipment.Name = "btnViewEquipment";
            btnViewEquipment.Size = new Size(109, 23);
            btnViewEquipment.TabIndex = 39;
            btnViewEquipment.Text = "View Equipment";
            btnViewEquipment.UseVisualStyleBackColor = true;
            btnViewEquipment.Click += btnViewEquipment_Click;
            // 
            // Equipment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(632, 492);
            Controls.Add(btnViewEquipment);
            Controls.Add(btnReset);
            Controls.Add(btnSave);
            Controls.Add(txtCost);
            Controls.Add(dateTimePickerDeliveryDate);
            Controls.Add(txtDescription);
            Controls.Add(txtMuscleUsed);
            Controls.Add(txtEquipName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(label12);
            Name = "Equipment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Equipment";
            Load += Equipment_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label12;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtEquipName;
        private TextBox txtMuscleUsed;
        private RichTextBox txtDescription;
        private DateTimePicker dateTimePickerDeliveryDate;
        private TextBox txtCost;
        private Button btnSave;
        private Button btnReset;
        private Button btnViewEquipment;
    }
}