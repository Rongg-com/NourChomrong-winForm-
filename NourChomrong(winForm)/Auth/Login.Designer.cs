namespace NourChomrong_winForm_.Auth
{
    partial class Login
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
            label1 = new Label();
            EmployeeTextBox = new TextBox();
            UserTextBox = new TextBox();
            label2 = new Label();
            PasswordTextBox = new TextBox();
            label3 = new Label();
            checkKeepMe = new CheckBox();
            checkShowwPassword = new CheckBox();
            groupBox1 = new GroupBox();
            PasswordError = new Label();
            UserError = new Label();
            loginbtn = new Button();
            button1 = new Button();
            label4 = new Label();
            linkLabel1 = new LinkLabel();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(39, 52);
            label1.Name = "label1";
            label1.Size = new Size(119, 31);
            label1.TabIndex = 0;
            label1.Text = "Employee:";
            // 
            // EmployeeTextBox
            // 
            EmployeeTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            EmployeeTextBox.Location = new Point(177, 49);
            EmployeeTextBox.Name = "EmployeeTextBox";
            EmployeeTextBox.Size = new Size(389, 38);
            EmployeeTextBox.TabIndex = 1;
            // 
            // UserTextBox
            // 
            UserTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            UserTextBox.Location = new Point(177, 115);
            UserTextBox.Name = "UserTextBox";
            UserTextBox.Size = new Size(389, 38);
            UserTextBox.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 118);
            label2.Name = "label2";
            label2.Size = new Size(65, 31);
            label2.TabIndex = 2;
            label2.Text = "User:";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PasswordTextBox.Location = new Point(177, 181);
            PasswordTextBox.Name = "PasswordTextBox";
            PasswordTextBox.Size = new Size(389, 38);
            PasswordTextBox.TabIndex = 5;
            PasswordTextBox.TextChanged += PasswordTextBox_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(40, 184);
            label3.Name = "label3";
            label3.Size = new Size(115, 31);
            label3.TabIndex = 4;
            label3.Text = "Password:";
            // 
            // checkKeepMe
            // 
            checkKeepMe.AutoSize = true;
            checkKeepMe.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkKeepMe.Location = new Point(642, 86);
            checkKeepMe.Name = "checkKeepMe";
            checkKeepMe.Size = new Size(160, 29);
            checkKeepMe.TabIndex = 6;
            checkKeepMe.Text = "Keep me sign in";
            checkKeepMe.UseVisualStyleBackColor = true;
            checkKeepMe.CheckedChanged += checkKeepMe_CheckedChanged;
            // 
            // checkShowwPassword
            // 
            checkShowwPassword.AutoSize = true;
            checkShowwPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkShowwPassword.Location = new Point(643, 143);
            checkShowwPassword.Name = "checkShowwPassword";
            checkShowwPassword.Size = new Size(160, 29);
            checkShowwPassword.TabIndex = 7;
            checkShowwPassword.Text = "Show password";
            checkShowwPassword.UseVisualStyleBackColor = true;
            checkShowwPassword.CheckedChanged += checkShowwPassword_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(PasswordError);
            groupBox1.Controls.Add(UserError);
            groupBox1.Controls.Add(checkShowwPassword);
            groupBox1.Controls.Add(checkKeepMe);
            groupBox1.Controls.Add(PasswordTextBox);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(UserTextBox);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(EmployeeTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(116, 142);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(956, 270);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Login";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // PasswordError
            // 
            PasswordError.AutoSize = true;
            PasswordError.Location = new Point(179, 223);
            PasswordError.Name = "PasswordError";
            PasswordError.Size = new Size(0, 20);
            PasswordError.TabIndex = 9;
            // 
            // UserError
            // 
            UserError.AutoSize = true;
            UserError.Location = new Point(182, 158);
            UserError.Name = "UserError";
            UserError.Size = new Size(0, 20);
            UserError.TabIndex = 8;
            // 
            // loginbtn
            // 
            loginbtn.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.Location = new Point(357, 438);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(197, 39);
            loginbtn.TabIndex = 9;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(605, 438);
            button1.Name = "button1";
            button1.Size = new Size(197, 39);
            button1.TabIndex = 10;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(357, 526);
            label4.Name = "label4";
            label4.Size = new Size(216, 28);
            label4.TabIndex = 11;
            label4.Text = "Don't have an account?";
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabel1.Location = new Point(591, 526);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(106, 28);
            linkLabel1.TabIndex = 12;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Create one";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icon;
            pictureBox1.Location = new Point(442, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(230, 121);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 603);
            Controls.Add(pictureBox1);
            Controls.Add(linkLabel1);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(loginbtn);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Login";
            Text = "Login";
            Load += Login_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox EmployeeTextBox;
        private TextBox UserTextBox;
        private Label label2;
        private TextBox PasswordTextBox;
        private Label label3;
        private CheckBox checkKeepMe;
        private CheckBox checkShowwPassword;
        private GroupBox groupBox1;
        private Button loginbtn;
        private Button button1;
        private Label label4;
        private LinkLabel linkLabel1;
        private PictureBox pictureBox1;
        private Label PasswordError;
        private Label UserError;
    }
}