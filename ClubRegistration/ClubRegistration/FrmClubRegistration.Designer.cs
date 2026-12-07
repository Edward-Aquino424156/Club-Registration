namespace ClubRegistration
{
    partial class FrmClubRegistration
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
            groupBox1 = new GroupBox();
            cmbGender = new ComboBox();
            cmbProgram = new ComboBox();
            txtAge = new TextBox();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtStudentID = new TextBox();
            lblGender = new Label();
            lblAge = new Label();
            lblProgram = new Label();
            lblMiddleName = new Label();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblStudentID = new Label();
            btnRegister = new Button();
            btnUpdate = new Button();
            groupBox2 = new GroupBox();
            btnRefresh = new Button();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbGender);
            groupBox1.Controls.Add(cmbProgram);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(txtMiddleName);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(txtStudentID);
            groupBox1.Controls.Add(lblGender);
            groupBox1.Controls.Add(lblAge);
            groupBox1.Controls.Add(lblProgram);
            groupBox1.Controls.Add(lblMiddleName);
            groupBox1.Controls.Add(lblFirstName);
            groupBox1.Controls.Add(lblLastName);
            groupBox1.Controls.Add(lblStudentID);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(683, 195);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(228, 153);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(144, 28);
            cmbGender.TabIndex = 13;
            // 
            // cmbProgram
            // 
            cmbProgram.AutoCompleteMode = AutoCompleteMode.Suggest;
            cmbProgram.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbProgram.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbProgram.FormattingEnabled = true;
            cmbProgram.Location = new Point(444, 42);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(233, 28);
            cmbProgram.TabIndex = 12;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(6, 153);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(136, 27);
            txtAge.TabIndex = 11;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(444, 96);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(161, 27);
            txtMiddleName.TabIndex = 10;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(228, 96);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(210, 27);
            txtFirstName.TabIndex = 9;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(6, 96);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(216, 27);
            txtLastName.TabIndex = 8;
            // 
            // txtStudentID
            // 
            txtStudentID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.Location = new Point(6, 42);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(216, 27);
            txtStudentID.TabIndex = 7;
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGender.Location = new Point(228, 130);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(60, 20);
            lblGender.TabIndex = 6;
            lblGender.Text = "Gender:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAge.Location = new Point(6, 130);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(39, 20);
            lblAge.TabIndex = 5;
            lblAge.Text = "Age:";
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblProgram.Location = new Point(444, 19);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(69, 20);
            lblProgram.TabIndex = 4;
            lblProgram.Text = "Program:";
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMiddleName.Location = new Point(444, 73);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(103, 20);
            lblMiddleName.TabIndex = 3;
            lblMiddleName.Text = "Middle Name:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(228, 73);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(83, 20);
            lblFirstName.TabIndex = 2;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(6, 73);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(82, 20);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentID.Location = new Point(6, 19);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(82, 20);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID:";
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(701, 19);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(112, 32);
            btnRegister.TabIndex = 1;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(701, 57);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 32);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRefresh);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 213);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(801, 214);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "List Of Club Members";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(689, 26);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(112, 31);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(677, 182);
            dataGridView1.TabIndex = 0;
            // 
            // FrmClubRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 450);
            Controls.Add(groupBox2);
            Controls.Add(btnUpdate);
            Controls.Add(btnRegister);
            Controls.Add(groupBox1);
            Name = "FrmClubRegistration";
            Text = "FrmClubRegistration";
            Load += FrmClubRegistration_Load_1;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblMiddleName;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblStudentID;
        private Label lblProgram;
        private Label lblGender;
        private Label lblAge;
        private ComboBox cmbGender;
        private ComboBox cmbProgram;
        private TextBox txtAge;
        private TextBox txtMiddleName;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtStudentID;
        private Button btnRegister;
        private Button btnUpdate;
        private GroupBox groupBox2;
        public DataGridView dataGridView1;
        private Button btnRefresh;
    }
}
