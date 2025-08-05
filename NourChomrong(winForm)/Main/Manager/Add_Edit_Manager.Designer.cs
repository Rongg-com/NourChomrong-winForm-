namespace NourChomrong_winForm_.Main.Manager
{
    partial class Add_Edit_Manager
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
            button1 = new Button();
            savebtn = new Button();
            tabControl1 = new TabControl();
            Main = new TabPage();
            tabPage2 = new TabPage();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            Type = new ComboBox();
            Title = new ComboBox();
            label8 = new Label();
            Capacity = new NumericUpDown();
            Bed = new NumericUpDown();
            label9 = new Label();
            Bedroom = new NumericUpDown();
            label10 = new Label();
            Bathroom = new NumericUpDown();
            label11 = new Label();
            ApproximateAddress = new TextBox();
            ExactAddress = new TextBox();
            Description = new TextBox();
            HostRules = new TextBox();
            ReservationTime = new TextBox();
            tabControl1.SuspendLayout();
            Main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Capacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bedroom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bathroom).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(940, 505);
            button1.Name = "button1";
            button1.Size = new Size(197, 39);
            button1.TabIndex = 12;
            button1.Text = "Close / Finish";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // savebtn
            // 
            savebtn.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            savebtn.Location = new Point(705, 505);
            savebtn.Name = "savebtn";
            savebtn.Size = new Size(197, 39);
            savebtn.TabIndex = 11;
            savebtn.Text = "Save";
            savebtn.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Main);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(13, 26);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1141, 470);
            tabControl1.TabIndex = 13;
            // 
            // Main
            // 
            Main.Controls.Add(ReservationTime);
            Main.Controls.Add(HostRules);
            Main.Controls.Add(Description);
            Main.Controls.Add(ExactAddress);
            Main.Controls.Add(ApproximateAddress);
            Main.Controls.Add(Bathroom);
            Main.Controls.Add(label11);
            Main.Controls.Add(Bedroom);
            Main.Controls.Add(label10);
            Main.Controls.Add(Bed);
            Main.Controls.Add(label9);
            Main.Controls.Add(Capacity);
            Main.Controls.Add(Title);
            Main.Controls.Add(label8);
            Main.Controls.Add(Type);
            Main.Controls.Add(label7);
            Main.Controls.Add(label6);
            Main.Controls.Add(label5);
            Main.Controls.Add(label4);
            Main.Controls.Add(label3);
            Main.Controls.Add(label2);
            Main.Controls.Add(label1);
            Main.Location = new Point(4, 29);
            Main.Name = "Main";
            Main.Padding = new Padding(3);
            Main.Size = new Size(1133, 437);
            Main.TabIndex = 0;
            Main.Text = "Lisiting Detail";
            Main.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1133, 437);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 16);
            label1.Name = "label1";
            label1.Size = new Size(67, 31);
            label1.TabIndex = 2;
            label1.Text = "Type:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(19, 77);
            label2.Name = "label2";
            label2.Size = new Size(107, 31);
            label2.TabIndex = 3;
            label2.Text = "Capacity:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(19, 138);
            label3.Name = "label3";
            label3.Size = new Size(241, 31);
            label3.TabIndex = 4;
            label3.Text = "Approximate Address:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(19, 199);
            label4.Name = "label4";
            label4.Size = new Size(162, 31);
            label4.TabIndex = 5;
            label4.Text = "Exact Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(19, 260);
            label5.Name = "label5";
            label5.Size = new Size(136, 31);
            label5.TabIndex = 6;
            label5.Text = "Description:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(19, 321);
            label6.Name = "label6";
            label6.Size = new Size(127, 31);
            label6.TabIndex = 7;
            label6.Text = "Host Rules:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(19, 382);
            label7.Name = "label7";
            label7.Size = new Size(281, 31);
            label7.TabIndex = 8;
            label7.Text = "Reservation Time (Nights):";
            // 
            // Type
            // 
            Type.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Type.FormattingEnabled = true;
            Type.Location = new Point(113, 13);
            Type.Name = "Type";
            Type.Size = new Size(405, 39);
            Type.TabIndex = 9;
            // 
            // Title
            // 
            Title.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Title.FormattingEnabled = true;
            Title.Location = new Point(675, 13);
            Title.Name = "Title";
            Title.Size = new Size(405, 39);
            Title.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(581, 16);
            label8.Name = "label8";
            label8.Size = new Size(63, 31);
            label8.TabIndex = 10;
            label8.Text = "Title:";
            // 
            // Capacity
            // 
            Capacity.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Capacity.Location = new Point(137, 77);
            Capacity.Name = "Capacity";
            Capacity.Size = new Size(63, 38);
            Capacity.TabIndex = 12;
            // 
            // Bed
            // 
            Bed.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bed.Location = new Point(406, 75);
            Bed.Name = "Bed";
            Bed.Size = new Size(63, 38);
            Bed.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(211, 77);
            label9.Name = "label9";
            label9.Size = new Size(184, 31);
            label9.TabIndex = 13;
            label9.Text = "Number of Beds:";
            // 
            // Bedroom
            // 
            Bedroom.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bedroom.Location = new Point(729, 77);
            Bedroom.Name = "Bedroom";
            Bedroom.Size = new Size(63, 38);
            Bedroom.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(480, 79);
            label10.Name = "label10";
            label10.Size = new Size(238, 31);
            label10.TabIndex = 15;
            label10.Text = "Number of Bedrooms:";
            // 
            // Bathroom
            // 
            Bathroom.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bathroom.Location = new Point(1063, 77);
            Bathroom.Name = "Bathroom";
            Bathroom.Size = new Size(63, 38);
            Bathroom.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(803, 79);
            label11.Name = "label11";
            label11.Size = new Size(245, 31);
            label11.TabIndex = 17;
            label11.Text = "Number of Bathrooms:";
            // 
            // ApproximateAddress
            // 
            ApproximateAddress.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ApproximateAddress.Location = new Point(313, 135);
            ApproximateAddress.Name = "ApproximateAddress";
            ApproximateAddress.Size = new Size(817, 38);
            ApproximateAddress.TabIndex = 19;
            // 
            // ExactAddress
            // 
            ExactAddress.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExactAddress.Location = new Point(313, 196);
            ExactAddress.Name = "ExactAddress";
            ExactAddress.Size = new Size(817, 38);
            ExactAddress.TabIndex = 20;
            // 
            // Description
            // 
            Description.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Description.Location = new Point(313, 257);
            Description.Name = "Description";
            Description.Size = new Size(817, 38);
            Description.TabIndex = 21;
            // 
            // HostRules
            // 
            HostRules.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HostRules.Location = new Point(313, 318);
            HostRules.Name = "HostRules";
            HostRules.Size = new Size(817, 38);
            HostRules.TabIndex = 22;
            // 
            // ReservationTime
            // 
            ReservationTime.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReservationTime.Location = new Point(313, 379);
            ReservationTime.Name = "ReservationTime";
            ReservationTime.Size = new Size(817, 38);
            ReservationTime.TabIndex = 23;
            // 
            // Add_Edit_Manager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 556);
            Controls.Add(tabControl1);
            Controls.Add(button1);
            Controls.Add(savebtn);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Add_Edit_Manager";
            Text = "Add_Edit_Manager";
            Load += Add_Edit_Manager_Load;
            tabControl1.ResumeLayout(false);
            Main.ResumeLayout(false);
            Main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Capacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bed).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bedroom).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bathroom).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private Button savebtn;
        private TabControl tabControl1;
        private TabPage Main;
        private Label label1;
        private TabPage tabPage2;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private NumericUpDown Capacity;
        private ComboBox Title;
        private Label label8;
        private ComboBox Type;
        private NumericUpDown Bathroom;
        private Label label11;
        private NumericUpDown Bedroom;
        private Label label10;
        private NumericUpDown Bed;
        private Label label9;
        private TextBox Description;
        private TextBox ExactAddress;
        private TextBox ApproximateAddress;
        private TextBox ReservationTime;
        private TextBox HostRules;
    }
}