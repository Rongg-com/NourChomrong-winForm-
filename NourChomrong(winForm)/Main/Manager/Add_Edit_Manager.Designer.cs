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
            tabControl1 = new TabControl();
            Lisiting = new TabPage();
            Title = new TextBox();
            label13 = new Label();
            Maximun = new NumericUpDown();
            label12 = new Label();
            Mininum = new NumericUpDown();
            HostRules = new TextBox();
            Description = new TextBox();
            ExactAddress = new TextBox();
            ApproximateAddress = new TextBox();
            Bathroom = new NumericUpDown();
            label11 = new Label();
            Bedroom = new NumericUpDown();
            label10 = new Label();
            Bed = new NumericUpDown();
            label9 = new Label();
            Capacity = new NumericUpDown();
            label8 = new Label();
            Type = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Amenities = new TabPage();
            label14 = new Label();
            AmentiesDataView = new DataGridView();
            tabPage1 = new TabPage();
            AttractionDataView = new DataGridView();
            label15 = new Label();
            nextbtn = new Button();
            tabControl1.SuspendLayout();
            Lisiting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Maximun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Mininum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bathroom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bedroom).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Capacity).BeginInit();
            Amenities.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AmentiesDataView).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)AttractionDataView).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(940, 505);
            button1.Name = "button1";
            button1.Size = new Size(197, 39);
            button1.TabIndex = 12;
            button1.Text = "Close";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Lisiting);
            tabControl1.Controls.Add(Amenities);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Location = new Point(13, 26);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1141, 470);
            tabControl1.TabIndex = 13;
            // 
            // Lisiting
            // 
            Lisiting.Controls.Add(Title);
            Lisiting.Controls.Add(label13);
            Lisiting.Controls.Add(Maximun);
            Lisiting.Controls.Add(label12);
            Lisiting.Controls.Add(Mininum);
            Lisiting.Controls.Add(HostRules);
            Lisiting.Controls.Add(Description);
            Lisiting.Controls.Add(ExactAddress);
            Lisiting.Controls.Add(ApproximateAddress);
            Lisiting.Controls.Add(Bathroom);
            Lisiting.Controls.Add(label11);
            Lisiting.Controls.Add(Bedroom);
            Lisiting.Controls.Add(label10);
            Lisiting.Controls.Add(Bed);
            Lisiting.Controls.Add(label9);
            Lisiting.Controls.Add(Capacity);
            Lisiting.Controls.Add(label8);
            Lisiting.Controls.Add(Type);
            Lisiting.Controls.Add(label7);
            Lisiting.Controls.Add(label6);
            Lisiting.Controls.Add(label5);
            Lisiting.Controls.Add(label4);
            Lisiting.Controls.Add(label3);
            Lisiting.Controls.Add(label2);
            Lisiting.Controls.Add(label1);
            Lisiting.Location = new Point(4, 29);
            Lisiting.Name = "Lisiting";
            Lisiting.Padding = new Padding(3);
            Lisiting.Size = new Size(1133, 437);
            Lisiting.TabIndex = 0;
            Lisiting.Text = "Lisiting Detail";
            Lisiting.UseVisualStyleBackColor = true;
            // 
            // Title
            // 
            Title.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Title.Location = new Point(678, 15);
            Title.Name = "Title";
            Title.Size = new Size(405, 38);
            Title.TabIndex = 26;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(622, 382);
            label13.Name = "label13";
            label13.Size = new Size(115, 31);
            label13.TabIndex = 25;
            label13.Text = "Maximun:";
            // 
            // Maximun
            // 
            Maximun.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Maximun.Location = new Point(743, 382);
            Maximun.Maximum = new decimal(new int[] { -1530494976, 232830, 0, 0 });
            Maximun.Name = "Maximun";
            Maximun.Size = new Size(63, 38);
            Maximun.TabIndex = 24;
            Maximun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(346, 382);
            label12.Name = "label12";
            label12.Size = new Size(111, 31);
            label12.TabIndex = 23;
            label12.Text = "Mininum:";
            // 
            // Mininum
            // 
            Mininum.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Mininum.Location = new Point(463, 380);
            Mininum.Maximum = new decimal(new int[] { -1530494976, 232830, 0, 0 });
            Mininum.Name = "Mininum";
            Mininum.Size = new Size(63, 38);
            Mininum.TabIndex = 15;
            Mininum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // HostRules
            // 
            HostRules.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            HostRules.Location = new Point(313, 318);
            HostRules.Name = "HostRules";
            HostRules.Size = new Size(817, 38);
            HostRules.TabIndex = 22;
            // 
            // Description
            // 
            Description.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Description.Location = new Point(313, 257);
            Description.Name = "Description";
            Description.Size = new Size(817, 38);
            Description.TabIndex = 21;
            // 
            // ExactAddress
            // 
            ExactAddress.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ExactAddress.Location = new Point(313, 196);
            ExactAddress.Name = "ExactAddress";
            ExactAddress.Size = new Size(817, 38);
            ExactAddress.TabIndex = 20;
            // 
            // ApproximateAddress
            // 
            ApproximateAddress.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ApproximateAddress.Location = new Point(313, 135);
            ApproximateAddress.Name = "ApproximateAddress";
            ApproximateAddress.Size = new Size(817, 38);
            ApproximateAddress.TabIndex = 19;
            // 
            // Bathroom
            // 
            Bathroom.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bathroom.Location = new Point(1063, 77);
            Bathroom.Name = "Bathroom";
            Bathroom.Size = new Size(63, 38);
            Bathroom.TabIndex = 18;
            Bathroom.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
            // Bedroom
            // 
            Bedroom.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bedroom.Location = new Point(729, 77);
            Bedroom.Name = "Bedroom";
            Bedroom.Size = new Size(63, 38);
            Bedroom.TabIndex = 16;
            Bedroom.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
            // Bed
            // 
            Bed.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Bed.Location = new Point(406, 75);
            Bed.Name = "Bed";
            Bed.Size = new Size(63, 38);
            Bed.TabIndex = 14;
            Bed.Value = new decimal(new int[] { 1, 0, 0, 0 });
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
            // Capacity
            // 
            Capacity.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Capacity.Location = new Point(137, 77);
            Capacity.Name = "Capacity";
            Capacity.Size = new Size(63, 38);
            Capacity.TabIndex = 12;
            Capacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            Capacity.ValueChanged += Capacity_ValueChanged;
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
            // Type
            // 
            Type.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Type.FormattingEnabled = true;
            Type.Location = new Point(113, 13);
            Type.Name = "Type";
            Type.Size = new Size(405, 39);
            Type.TabIndex = 9;
            Type.SelectedIndexChanged += Type_SelectedIndexChanged;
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
            // Amenities
            // 
            Amenities.Controls.Add(label14);
            Amenities.Controls.Add(AmentiesDataView);
            Amenities.Location = new Point(4, 29);
            Amenities.Name = "Amenities";
            Amenities.Padding = new Padding(3);
            Amenities.Size = new Size(1133, 437);
            Amenities.TabIndex = 1;
            Amenities.Text = "Amenities";
            Amenities.UseVisualStyleBackColor = true;
            Amenities.Click += Amenities_Click;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(34, 15);
            label14.Name = "label14";
            label14.Size = new Size(405, 31);
            label14.TabIndex = 4;
            label14.Text = "Choose Available Amenities:(Optional)";
            // 
            // AmentiesDataView
            // 
            AmentiesDataView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AmentiesDataView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AmentiesDataView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AmentiesDataView.Location = new Point(34, 64);
            AmentiesDataView.Name = "AmentiesDataView";
            AmentiesDataView.RowHeadersWidth = 51;
            AmentiesDataView.Size = new Size(532, 347);
            AmentiesDataView.TabIndex = 0;
            AmentiesDataView.CellContentClick += AmentiesDataView_CellContentClick;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(AttractionDataView);
            tabPage1.Controls.Add(label15);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1133, 437);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Distance to Attraction";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // AttractionDataView
            // 
            AttractionDataView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AttractionDataView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            AttractionDataView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            AttractionDataView.Location = new Point(24, 63);
            AttractionDataView.Name = "AttractionDataView";
            AttractionDataView.RowHeadersWidth = 51;
            AttractionDataView.Size = new Size(1086, 347);
            AttractionDataView.TabIndex = 6;
            AttractionDataView.CellClick += AttractionDataView_CellClick;
            AttractionDataView.CellContentClick += AttractionDataView_CellContentClick;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(24, 17);
            label15.Name = "label15";
            label15.Size = new Size(882, 31);
            label15.TabIndex = 5;
            label15.Text = "Specity the distance from each close by attrction and the time it takes to get to them:";
            // 
            // nextbtn
            // 
            nextbtn.Font = new Font("Product Sans Medium", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nextbtn.Location = new Point(720, 505);
            nextbtn.Name = "nextbtn";
            nextbtn.Size = new Size(197, 39);
            nextbtn.TabIndex = 14;
            nextbtn.Text = "Next";
            nextbtn.UseVisualStyleBackColor = true;
            nextbtn.Click += nextbtn_Click;
            // 
            // Add_Edit_Manager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 556);
            Controls.Add(nextbtn);
            Controls.Add(tabControl1);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Add_Edit_Manager";
            Text = "Add_Edit_Manager";
            Load += Add_Edit_Manager_Load;
            tabControl1.ResumeLayout(false);
            Lisiting.ResumeLayout(false);
            Lisiting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Maximun).EndInit();
            ((System.ComponentModel.ISupportInitialize)Mininum).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bathroom).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bedroom).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bed).EndInit();
            ((System.ComponentModel.ISupportInitialize)Capacity).EndInit();
            Amenities.ResumeLayout(false);
            Amenities.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AmentiesDataView).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)AttractionDataView).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private TabControl tabControl1;
        private TabPage Lisiting;
        private Label label1;
        private TabPage Amenities;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private NumericUpDown Capacity;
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
        private TextBox HostRules;
        private Label label12;
        private NumericUpDown Mininum;
        private Label label13;
        private NumericUpDown Maximun;
        private TextBox Title;
        private DataGridView AmentiesDataView;
        private Label label14;
        private TabPage tabPage1;
        private Label label15;
        private DataGridView AttractionDataView;
        private Button nextbtn;
    }
}