using Microsoft.Data.SqlClient;
using NourChomrong_winForm_.Auth;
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
    public partial class Management : Form
    {
        private int childFormNumber = 0;

        public Management()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }



        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void Management_Load(object sender, EventArgs e)
        {
            this.Activated += Management_Activated;
            FormControl();   
            CheckUserRole();
            LoadTab(new MyTraveler(), tabMyTraveler);

        }
        private void Management_Activated(object sender, EventArgs e)
        {
            if (Main.SelectedTab != null && Main.SelectedTab.Controls.Count > 0)
            {
                foreach (Control ctrl in Main.SelectedTab.Controls)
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

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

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

            Main.Selecting += (s, e) =>
            {
                if (e.TabPage == tabPageManager && role != "employee")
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
            if (Main.SelectedTab == tabMyTraveler)
            {
                LoadTab(new MyTraveler(), tabMyTraveler);
            }
            else if (Main.SelectedTab == tabPageManager)
            {
                LoadTab(new Manager.Manager(), tabPageManager);
            }
        }
        private void LoadTab(Form form, TabPage tabPage)
        {
            tabPage.Controls.Clear();                  // Remove 
            form.TopLevel = false;                     // Make it a child control
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;                // Fill the tab
            tabPage.Controls.Add(form);                // Add to tab
            form.Show();                               // Show 
        }

    }
}
