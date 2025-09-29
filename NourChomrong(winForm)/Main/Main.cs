using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NourChomrong_winForm_.DbConnection;

namespace NourChomrong_winForm_.Main
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ID = -1;
            Properties.Settings.Default.Username = string.Empty;
            Properties.Settings.Default.Isloggedin = false;
            Properties.Settings.Default.Save();

            MessageBox.Show("You have been logged out successfully.");
            openform();
        }
        private void openform()
        {
            var form = new Auth.Login();
            if (form != null)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                form.Show();
            }
            else
            {
                MessageBox.Show("Error Please Try Again!!");
            }
            this.Hide();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            maindataview();
            this.Activated += Management_Activated;
            FormControl();
            CheckUserRole();
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            searchtextbox.TextChanged += SearchTextBox_TextChanged;
        }
        private void Management_Activated(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab != null && tabControl1.SelectedTab.Controls.Count > 0)
            {
                foreach (Control ctrl in tabControl1.SelectedTab.Controls)
                {
                    ctrl.Refresh();
                    ctrl.Visible = false;
                    ctrl.Visible = true;
                }
            }
        }
        private void FormControl()
        {
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Text = "Seoul Stay - Management";

        }
        private string UserRole()
        {
            int userTypeId = Properties.Settings.Default.UserTypeID;

            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                string query = "SELECT Name FROM UserTypes WHERE ID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userTypeId);
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        return result.ToString().ToLower();
                }
            }

            return string.Empty;

        }
        private void CheckUserRole()
        {
            string role = UserRole();

            tabControl1.Selecting += (s, e) =>
            {
                if (e.TabPage == tabPage2 && role != "employee")
                {
                    e.Cancel = true;
                    MessageBox.Show("You do not have permission to access this tab.", "Access Denied");
                }
            };
            /*
            if (role != "employee")
            {
                if (Main.TabPages.Contains(tabPageManager))
                {
                    Main.TabPages.Remove(tabPageManager);
                }
            }
            else
            {
                if (!Main.TabPages.Contains(tabPageManager))
                {
                    Main.TabPages.Add(tabPageManager);
                }
            }*/
        }


        private void Main_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage1)
            {

            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                LoadTab(new Manager.Manager(), tabPage2);
            }
        }
        private void maindataview()
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                string query = @"
                SELECT items.Title, items.Capacity,
                    areas.Name AS Area,
                    itemtypes.Name AS Type
                    FROM items
                    JOIN areas ON items.AreaID = areas.ID
                    JOIN itemtypes ON items.itemTypeID = itemtypes.ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;

                // Show row count
                int rowCount = dataGridView1.Rows.Count;
                if (dataGridView1.AllowUserToAddRows)
                    rowCount -= 1;
                label1.Text = $"{rowCount} items found.";
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                string query = @"
                SELECT items.Title, items.Capacity,
                    areas.Name AS Area,
                    itemtypes.Name AS Type
                    FROM items
                    JOIN areas ON items.AreaID = areas.ID
                    JOIN itemtypes ON items.itemTypeID = itemtypes.ID
                    WHERE items.Title LIKE @searchText";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@searchText", "%" + searchtextbox.Text + "%");
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;

                int rowCount = dataGridView1.Rows.Count;
                if (dataGridView1.AllowUserToAddRows)
                    rowCount -= 1;
                label1.Text = $"{rowCount} items found.";
            }
        }
        private void LoadTab(Form form, TabPage tabPage)
        {
            tabPage.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            tabPage.Controls.Add(form);
            form.Show();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabPage2)
            {
                LoadTab(new Manager.Manager(), tabPage2);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
