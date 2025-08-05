namespace NourChomrong_winForm_.Auth
{
    partial class Register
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
            TermsCheckbox = new CheckBox();
            FullnameTextBox = new TextBox();
            label2 = new Label();
            UsernameTextBox = new TextBox();
            label1 = new Label();
            label3 = new Label();
            PasswordTextBox = new TextBox();
            label4 = new Label();
            DOB = new DateTimePicker();
            label5 = new Label();
            RetypeTextBox = new TextBox();
            Male = new RadioButton();
            Female = new RadioButton();
            label6 = new Label();
            FamilyMember = new ListBox();
            linkLabel1 = new LinkLabel();
            groupBox1 = new GroupBox();
            FamilyError = new Label();
            FamilyCount = new NumericUpDown();
            GenderError = new Label();
            RetypeError = new Label();
            PasswordError = new Label();
            FullnameError = new Label();
            UsernameError = new Label();
            ErrorLabel = new Label();
            loginbtn = new Button();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FamilyCount).BeginInit();
            SuspendLayout();
            // 
            // TermsCheckbox
            // 
            TermsCheckbox.AutoSize = true;
            TermsCheckbox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TermsCheckbox.Location = new Point(86, 322);
            TermsCheckbox.Name = "TermsCheckbox";
            TermsCheckbox.Size = new Size(309, 29);
            TermsCheckbox.TabIndex = 6;
            TermsCheckbox.Text = "I agree to the Term and Conditions";
            TermsCheckbox.UseVisualStyleBackColor = true;
            TermsCheckbox.CheckedChanged += TermsCheckbox_CheckedChanged;
            // 
            // FullnameTextBox
            // 
            FullnameTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FullnameTextBox.Location = new Point(163, 108);
            FullnameTextBox.Name = "FullnameTextBox";
            FullnameTextBox.Size = new Size(290, 38);
            FullnameTextBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 111);
            label2.Name = "label2";
            label2.Size = new Size(122, 31);
            label2.TabIndex = 2;
            label2.Text = "Full Name:";
            // 
            // UsernameTextBox
            // 
            UsernameTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UsernameTextBox.Location = new Point(163, 42);
            UsernameTextBox.Name = "UsernameTextBox";
            UsernameTextBox.Size = new Size(290, 38);
            UsernameTextBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(25, 45);
            label1.Name = "label1";
            label1.Size = new Size(122, 31);
            label1.TabIndex = 0;
            label1.Text = "Username:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 235);
            label3.Name = "label3";
            label3.Size = new Size(115, 31);
            label3.TabIndex = 4;
            label3.Text = "Password:";
            label3.Click += label3_Click;
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTextBox.Location = new Point(163, 232);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(290, 38);
            PasswordTextBox.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(26, 175);
            label4.Name = "label4";
            label4.Size = new Size(104, 31);
            label4.TabIndex = 7;
            label4.Text = "Birthday:";
            // 
            // DOB
            // 
            DOB.CalendarFont = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DOB.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DOB.Format = DateTimePickerFormat.Short;
            DOB.Location = new Point(163, 172);
            DOB.Name = "DOB";
            DOB.Size = new Size(158, 34);
            DOB.TabIndex = 8;
            DOB.Value = new DateTime(2025, 7, 24, 19, 46, 32, 0);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(479, 237);
            label5.Name = "label5";
            label5.Size = new Size(191, 31);
            label5.TabIndex = 9;
            label5.Text = "Retype Password:";
            // 
            // RetypeTextBox
            // 
            RetypeTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RetypeTextBox.Location = new Point(694, 233);
            RetypeTextBox.Name = "RetypeTextBox";
            RetypeTextBox.Size = new Size(290, 38);
            RetypeTextBox.TabIndex = 10;
            // 
            // Male
            // 
            Male.AutoSize = true;
            Male.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Male.Location = new Point(547, 49);
            Male.Name = "Male";
            Male.Size = new Size(68, 27);
            Male.TabIndex = 11;
            Male.TabStop = true;
            Male.Text = "Male";
            Male.UseVisualStyleBackColor = true;
            // 
            // Female
            // 
            Female.AutoSize = true;
            Female.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Female.Location = new Point(663, 49);
            Female.Name = "Female";
            Female.Size = new Size(85, 27);
            Female.TabIndex = 12;
            Female.TabStop = true;
            Female.Text = "Female";
            Female.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(523, 111);
            label6.Name = "label6";
            label6.Size = new Size(303, 31);
            label6.TabIndex = 13;
            label6.Text = "Number of Family Members:";
            // 
            // FamilyMember
            // 
            FamilyMember.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FamilyMember.FormatString = "N0";
            FamilyMember.FormattingEnabled = true;
            FamilyMember.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7" });
            FamilyMember.Location = new Point(832, 111);
            FamilyMember.Name = "FamilyMember";
            FamilyMember.Size = new Size(0, 4);
            FamilyMember.TabIndex = 14;
            FamilyMember.SelectedIndexChanged += FamilyMember_SelectedIndexChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(640, 325);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(209, 23);
            linkLabel1.TabIndex = 15;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "View Term and Conditions";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(FamilyError);
            groupBox1.Controls.Add(FamilyCount);
            groupBox1.Controls.Add(GenderError);
            groupBox1.Controls.Add(RetypeError);
            groupBox1.Controls.Add(PasswordError);
            groupBox1.Controls.Add(FullnameError);
            groupBox1.Controls.Add(UsernameError);
            groupBox1.Controls.Add(ErrorLabel);
            groupBox1.Controls.Add(linkLabel1);
            groupBox1.Controls.Add(FamilyMember);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(Female);
            groupBox1.Controls.Add(Male);
            groupBox1.Controls.Add(RetypeTextBox);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(DOB);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(TermsCheckbox);
            groupBox1.Controls.Add(FullnameTextBox);
            groupBox1.Controls.Add(PasswordTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(UsernameTextBox);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(46, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1093, 415);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Your Information";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // FamilyError
            // 
            FamilyError.AutoSize = true;
            FamilyError.Location = new Point(533, 151);
            FamilyError.Name = "FamilyError";
            FamilyError.Size = new Size(0, 20);
            FamilyError.TabIndex = 23;
            // 
            // FamilyCount
            // 
            FamilyCount.Location = new Point(832, 118);
            FamilyCount.Name = "FamilyCount";
            FamilyCount.Size = new Size(100, 27);
            FamilyCount.TabIndex = 22;
            FamilyCount.ValueChanged += FamilyCount_ValueChanged;
            // 
            // GenderError
            // 
            GenderError.AutoSize = true;
            GenderError.Location = new Point(552, 80);
            GenderError.Name = "GenderError";
            GenderError.Size = new Size(0, 20);
            GenderError.TabIndex = 21;
            // 
            // RetypeError
            // 
            RetypeError.AutoSize = true;
            RetypeError.Location = new Point(696, 274);
            RetypeError.Name = "RetypeError";
            RetypeError.Size = new Size(0, 20);
            RetypeError.TabIndex = 20;
            // 
            // PasswordError
            // 
            PasswordError.AutoSize = true;
            PasswordError.Location = new Point(165, 273);
            PasswordError.Name = "PasswordError";
            PasswordError.Size = new Size(0, 20);
            PasswordError.TabIndex = 19;
            // 
            // FullnameError
            // 
            FullnameError.AutoSize = true;
            FullnameError.Location = new Point(164, 148);
            FullnameError.Name = "FullnameError";
            FullnameError.Size = new Size(0, 20);
            FullnameError.TabIndex = 18;
            // 
            // UsernameError
            // 
            UsernameError.AutoSize = true;
            UsernameError.Location = new Point(165, 82);
            UsernameError.Name = "UsernameError";
            UsernameError.Size = new Size(0, 20);
            UsernameError.TabIndex = 17;
            // 
            // ErrorLabel
            // 
            ErrorLabel.AutoSize = true;
            ErrorLabel.Location = new Point(166, 84);
            ErrorLabel.Name = "ErrorLabel";
            ErrorLabel.Size = new Size(0, 20);
            ErrorLabel.TabIndex = 16;
            // 
            // loginbtn
            // 
            loginbtn.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.Location = new Point(648, 501);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(248, 39);
            loginbtn.TabIndex = 17;
            loginbtn.Text = "Register && Login";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(915, 501);
            button1.Name = "button1";
            button1.Size = new Size(233, 39);
            button1.TabIndex = 18;
            button1.Text = "Return to login";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 603);
            Controls.Add(button1);
            Controls.Add(loginbtn);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Register";
            Text = "Register";
            Load += Register_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FamilyCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CheckBox TermsCheckbox;
        private TextBox FullnameTextBox;
        private Label label2;
        private TextBox UsernameTextBox;
        private Label label1;
        private Label label3;
        private TextBox PasswordTextBox;
        private Label label4;
        private DateTimePicker DOB;
        private Label label5;
        private TextBox RetypeTextBox;
        private RadioButton Male;
        private RadioButton Female;
        private Label label6;
        private ListBox FamilyMember;
        private LinkLabel linkLabel1;
        private GroupBox groupBox1;
        private Button loginbtn;
        private Button button1;
        private ComboBox comboBox2;
        private Label ErrorLabel;
        private Label PasswordError;
        private Label FullnameError;
        private Label UsernameError;
        private Label RetypeError;
        private Label GenderError;
        private NumericUpDown FamilyCount;
        private Label FamilyError;
    }
}