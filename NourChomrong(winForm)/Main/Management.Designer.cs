namespace NourChomrong_winForm_.Main
{
    partial class Management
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
            components = new System.ComponentModel.Container();
            toolTip = new ToolTip(components);
            Main = new TabControl();
            tabMyTraveler = new TabPage();
            tabPageManager = new TabPage();
            panel1 = new Panel();
            label1 = new Label();
            button1 = new Button();
            loginbtn = new Button();
            Main.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Main
            // 
            Main.Controls.Add(tabMyTraveler);
            Main.Controls.Add(tabPageManager);
            Main.Location = new Point(25, 100);
            Main.Name = "Main";
            Main.SelectedIndex = 0;
            Main.Size = new Size(1114, 386);
            Main.TabIndex = 1;
            Main.Click += Main_Click;
            // 
            // tabMyTraveler
            // 
            tabMyTraveler.Location = new Point(4, 29);
            tabMyTraveler.Name = "tabMyTraveler";
            tabMyTraveler.Padding = new Padding(3);
            tabMyTraveler.Size = new Size(1106, 353);
            tabMyTraveler.TabIndex = 1;
            tabMyTraveler.Text = "I'm Traveler";
            tabMyTraveler.UseVisualStyleBackColor = true;
            tabMyTraveler.Click += Main_Click;
            // 
            // tabPageManager
            // 
            tabPageManager.Location = new Point(4, 29);
            tabPageManager.Name = "tabPageManager";
            tabPageManager.Padding = new Padding(3);
            tabPageManager.Size = new Size(1106, 353);
            tabPageManager.TabIndex = 2;
            tabPageManager.Text = "Manager";
            tabPageManager.UseVisualStyleBackColor = true;
            tabPageManager.Click += tabPage1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 507);
            panel1.Name = "panel1";
            panel1.Size = new Size(1166, 54);
            panel1.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 16);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 0;
            label1.Text = "0 items found";
            // 
            // button1
            // 
            button1.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(1009, 73);
            button1.Name = "button1";
            button1.Size = new Size(130, 39);
            button1.TabIndex = 12;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // loginbtn
            // 
            loginbtn.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.Location = new Point(873, 73);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(130, 39);
            loginbtn.TabIndex = 11;
            loginbtn.Text = "Logout";
            loginbtn.UseVisualStyleBackColor = true;
            loginbtn.Click += loginbtn_Click;
            // 
            // Management
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 556);
            Controls.Add(button1);
            Controls.Add(panel1);
            Controls.Add(loginbtn);
            Controls.Add(Main);
            FormBorderStyle = FormBorderStyle.None;
            IsMdiContainer = true;
            Margin = new Padding(4, 5, 4, 5);
            Name = "Management";
            Text = "Management";
            Load += Management_Load;
            Main.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip;
        private TabControl Main;
        private TabPage tabMyTraveler;
        private Panel panel1;
        private Label label1;
        private Button button1;
        private Button loginbtn;
        private TabPage tabPageManager;
    }
}



