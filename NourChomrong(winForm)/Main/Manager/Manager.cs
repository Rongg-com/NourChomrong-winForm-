using Microsoft.Data.SqlClient;
using NourChomrong_winForm_.Auth;
using NourChomrong_winForm_.DbConnection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NourChomrong_winForm_.Main.Manager
{
    public partial class Manager : Form
    {

        public Manager()
        {
            InitializeComponent();
            Showdata();
            
        }

      

        private void Showdata()
        {
            int userId = Properties.Settings.Default.ID;
            int userTypeId = Properties.Settings.Default.UserTypeID;

            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();

                string query = @"
            SELECT items.ID, items.Title, items.Capacity,
                areas.Name AS Area,
                itemtypes.Name AS Type
                FROM items
                JOIN areas ON items.AreaID = areas.ID
                JOIN itemtypes ON items.itemTypeID = itemtypes.ID";

                if (userTypeId != 1) // 1 = Admin
                {
                    query += " WHERE items.UserID = @UserID";
                }
                

                SqlCommand cmd = new SqlCommand(query, conn);

                if (userTypeId != 1)
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dataGridView1.DataSource = dataTable;
                dataGridView1.ReadOnly = true;

                if (dataGridView1.Columns["ID"] != null)
                {
                    dataGridView1.Columns["ID"].Visible = false;
                }
            }
        }



        private void Manager_Load(object sender, EventArgs e)
        {
            Showdata();

            if (!dataGridView1.Columns.Contains("Edit"))
            {
                DataGridViewLinkColumn editLink = new DataGridViewLinkColumn();
                editLink.Name = "Edit";
                editLink.HeaderText = "";
                editLink.Text = "Edit Details";
                editLink.UseColumnTextForLinkValue = true;
                dataGridView1.Columns.Add(editLink);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Edit" && e.RowIndex >= 0)
            {
                int itemID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);

                Add_Edit_Manager editForm = new Add_Edit_Manager(itemID);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    Showdata();
                }

                // this.Hide();
            }
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            Add_Edit_Manager addForm = new Add_Edit_Manager();
            if (addForm.ShowDialog() == DialogResult.OK)
            {

                Showdata();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
