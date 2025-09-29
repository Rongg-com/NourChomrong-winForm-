using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using NourChomrong_winForm_.DbConnection;
using System;
using System.CodeDom;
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
    public partial class Add_Edit_Manager : Form
    {
        private int _editItemId = -1;

        private int? selectedAreaId = null;

        private bool isEditMode = false;



        public Add_Edit_Manager()
        {
            InitializeComponent();
            isEditMode = false;
            tabControl1.Selecting += TabControl1_Selecting;
        }

        public Add_Edit_Manager(int itemID)
        {
            InitializeComponent();
            isEditMode = true;
            _editItemId = itemID;
            tabControl1.Selecting += TabControl1_Selecting;
            LoadSelectedAmenities(itemID);
        }

        // Field to allow programmatic tab change
        private bool allowTabChange = false;

        // Prevent tab header click navigation
        private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!allowTabChange)
            {
                e.Cancel = true;
            }
        }

        private void Add_Edit_Manager_Load(object sender, EventArgs e)
        {
            FormControl();
            ItemType();
            AmenitiesData();
            attractiondataview();
            if (isEditMode && _editItemId > 0)
            {
                LoadItemData(_editItemId);
            }
            AttractionDataView.DataBindingComplete += AttractionDataView_DataBindingComplete;
            AmentiesDataView.DataBindingComplete += AmentiesDataView_DataBindingComplete;
        }
        private void AttractionDataView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (AttractionDataView.Columns["AreaId"] != null)
                AttractionDataView.Columns["AreaId"].Visible = false;

            AttractionDataView.Columns["Attraction"].ReadOnly = true;
            AttractionDataView.Columns["Area"].ReadOnly = true;
            AttractionDataView.Columns["Distance"].ReadOnly = false;
            AttractionDataView.Columns["On Foot (minutes)"].ReadOnly = false;
            AttractionDataView.Columns["By Car (minutes)"].ReadOnly = false;
        }

        private void AmentiesDataView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (AmentiesDataView.Columns["ID"] != null)
                AmentiesDataView.Columns["ID"].Visible = false;

            foreach (DataGridViewColumn col in AmentiesDataView.Columns)
            {
                col.ReadOnly = (col.Name != "Select");
            }
        }

        private void FormControl()
        {
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            if (isEditMode)
            {
                this.Text = "Seoul Stay - Edit Listing";
            }
            else
            {
                this.Text = "Seoul Stay - Add Listing";
            }
        }
        private void tabMyTraveler_Click(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                var result = MessageBox.Show("Are you sure you want to saving changes?", "Confirm Close", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    edit(_editItemId);
                }
                else
                {
                    this.Close();
                }
            }
            else
            {
                if (tabControl1.SelectedIndex < 2)
                {
                    this.Close();
                }
                else 
                { 
                    add();
                }
                    
            }

        }


        //add function -----------------------------------

        private void add()
        {
            Guid guid = Guid.NewGuid();
            int userid = Properties.Settings.Default.ID;
            int itemtypeid = Convert.ToInt32(Type.SelectedValue);
            string title = Title.Text;
            int capacity = Convert.ToInt32(Capacity.Value);
            int numberofbed = Convert.ToInt32(Bed.Value);
            int numberofbedroom = Convert.ToInt32(Bedroom.Value);
            int numberofbathroom = Convert.ToInt32(Bathroom.Value);
            string exactaddress = ExactAddress.Text;
            string approximatelyaddress = ApproximateAddress.Text;
            string description = Description.Text;
            string hostrules = HostRules.Text;
            int mininum = Convert.ToInt32(Mininum.Value);
            int maximum = Convert.ToInt32(Maximun.Value);
            int distanceCount = 0;
            int[] amenities = GetSelectedAmenityIds();


            foreach (DataGridViewRow row in AttractionDataView.Rows)
            {
                if (row.IsNewRow) continue;
                string distanceStr = row.Cells["Distance"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(distanceStr))
                {
                    distanceCount++;
                }
            }
            //if distanceCount < 2, show error message
            if (distanceCount < 2)
            {
                MessageBox.Show("Please enter distance for at least 2 attractions.");
                return;
            }


            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Insert into Items
                    string queryItem = @"
                INSERT INTO Items (
                    GUID, UserID, ItemTypeID, AreaID, Title, Capacity, NumberOfBeds, 
                    NumberOfBedrooms, NumberOfBathrooms, ExactAddress, ApproximateAddress, 
                    Description, HostRules, MinimumNights, MaximumNights
                )
                OUTPUT INSERTED.ID
                VALUES (
                    @GUID, @UserID, @ItemTypeID, @AreaID, @Title, @Capacity, @NumberOfBeds, 
                    @NumberOfBedrooms, @NumberOfBathrooms, @ExactAddress, @ApproximateAddress, 
                    @Description, @HostRules, @MinimumNights, @MaximumNights
                )";

                    int newItemId;
                    using (SqlCommand cmd = new SqlCommand(queryItem, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@GUID", guid);
                        cmd.Parameters.AddWithValue("@UserID", userid);
                        cmd.Parameters.AddWithValue("@ItemTypeID", itemtypeid);
                        cmd.Parameters.AddWithValue("@AreaID", selectedAreaId.HasValue ? (object)selectedAreaId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Title", title);
                        cmd.Parameters.AddWithValue("@Capacity", capacity);
                        cmd.Parameters.AddWithValue("@NumberOfBeds", numberofbed);
                        cmd.Parameters.AddWithValue("@NumberOfBedrooms", numberofbedroom);
                        cmd.Parameters.AddWithValue("@NumberOfBathrooms", numberofbathroom);
                        cmd.Parameters.AddWithValue("@ExactAddress", exactaddress);
                        cmd.Parameters.AddWithValue("ApproximateAddress", approximatelyaddress);
                        cmd.Parameters.AddWithValue("@Description", description);
                        cmd.Parameters.AddWithValue("@HostRules", hostrules);
                        cmd.Parameters.AddWithValue("@MinimumNights", mininum);
                        cmd.Parameters.AddWithValue("@MaximumNights", maximum);

                        object scalarValue = cmd.ExecuteScalar();
                        newItemId = Convert.ToInt32(scalarValue);

                        if (amenities != null && amenities.Length > 0)
                        {
                            foreach (int amenityId in amenities)
                            {
                                string queryAmenity = @"
                                    INSERT INTO ItemAmenities (GUID, ItemId, AmenityId)
                                    VALUES (@GUID, @ItemId, @AmenityId)";
                                using (SqlCommand cmdAmenity = new SqlCommand(queryAmenity, conn, transaction))
                                {
                                    cmdAmenity.Parameters.AddWithValue("@GUID", guid);
                                    cmdAmenity.Parameters.AddWithValue("@ItemId", newItemId);
                                    cmdAmenity.Parameters.AddWithValue("@AmenityId", amenityId);
                                    cmdAmenity.ExecuteNonQuery();
                                }
                            }
                        }

                        // Insert attractions
                        string queryAttraction = @"
                        INSERT INTO ItemAttractions (GUID, ItemId, AttractionId, Distance, DurationOnFoot, DurationByCar)
                        VALUES (@GUID, @ItemId, @AttractionId, @Distance, @DurationOnFoot, @DurationByCar)";

                        foreach (DataGridViewRow row in AttractionDataView.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string distanceStr = row.Cells["Distance"].Value?.ToString();
                            if (string.IsNullOrWhiteSpace(distanceStr))
                            {
                                continue;
                            }

                            int attractionId = Convert.ToInt32(row.Cells["AreaId"].Value);
                            object distance = distanceStr;
                            object onFoot = string.IsNullOrWhiteSpace(row.Cells["On Foot (minutes)"].Value?.ToString()) ? DBNull.Value : (object)row.Cells["On Foot (minutes)"].Value;
                            object byCar = string.IsNullOrWhiteSpace(row.Cells["By Car (minutes)"].Value?.ToString()) ? DBNull.Value : (object)row.Cells["By Car (minutes)"].Value;

                            using (SqlCommand cmdAttraction = new SqlCommand(queryAttraction, conn, transaction))
                            {
                                cmdAttraction.Parameters.AddWithValue("@GUID", guid);
                                cmdAttraction.Parameters.AddWithValue("@ItemId", newItemId);
                                cmdAttraction.Parameters.AddWithValue("@AttractionId", attractionId);
                                cmdAttraction.Parameters.AddWithValue("@Distance", distance);
                                cmdAttraction.Parameters.AddWithValue("@DurationOnFoot", onFoot);
                                cmdAttraction.Parameters.AddWithValue("@DurationByCar", byCar);
                                cmdAttraction.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Item saved successfully!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    showform();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        //edit function ------------------------------------
        private void edit(int itemID)
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Update main item data
                    string queryItem = @"
                UPDATE Items SET
                    ItemTypeID = @ItemTypeID,
                    AreaID = @AreaID,
                    Title = @Title,
                    Capacity = @Capacity,
                    NumberOfBeds = @NumberOfBeds,
                    NumberOfBedrooms = @NumberOfBedrooms,
                    NumberOfBathrooms = @NumberOfBathrooms,
                    ExactAddress = @ExactAddress,
                    ApproximateAddress = @ApproximateAddress,
                    Description = @Description,
                    HostRules = @HostRules,
                    MinimumNights = @MinimumNights,
                    MaximumNights = @MaximumNights
                WHERE ID = @ItemID";

                    using (SqlCommand cmd = new SqlCommand(queryItem, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@ItemTypeID", Convert.ToInt32(Type.SelectedValue));
                        cmd.Parameters.AddWithValue("@AreaID", selectedAreaId.HasValue ? (object)selectedAreaId.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Title", Title.Text);
                        cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(Capacity.Value));
                        cmd.Parameters.AddWithValue("@NumberOfBeds", Convert.ToInt32(Bed.Value));
                        cmd.Parameters.AddWithValue("@NumberOfBedrooms", Convert.ToInt32(Bedroom.Value));
                        cmd.Parameters.AddWithValue("@NumberOfBathrooms", Convert.ToInt32(Bathroom.Value));
                        cmd.Parameters.AddWithValue("@ExactAddress", ExactAddress.Text);
                        cmd.Parameters.AddWithValue("@ApproximateAddress", ApproximateAddress.Text);
                        cmd.Parameters.AddWithValue("@Description", Description.Text);
                        cmd.Parameters.AddWithValue("@HostRules", HostRules.Text);
                        cmd.Parameters.AddWithValue("@MinimumNights", Convert.ToInt32(Mininum.Value));
                        cmd.Parameters.AddWithValue("@MaximumNights", Convert.ToInt32(Maximun.Value));
                        cmd.Parameters.AddWithValue("@ItemID", itemID);

                        cmd.ExecuteNonQuery();
                    }

                    // Update amenities: remove all and re-insert selected
                    string deleteAmenities = "DELETE FROM ItemAmenities WHERE ItemId = @ItemId";
                    using (SqlCommand cmdDel = new SqlCommand(deleteAmenities, conn, transaction))
                    {
                        cmdDel.Parameters.AddWithValue("@ItemId", itemID);
                        cmdDel.ExecuteNonQuery();
                    }

                    int[] amenities = GetSelectedAmenityIds();
                    if (amenities != null && amenities.Length > 0)
                    {
                        foreach (int amenityId in amenities)
                        {
                            string queryAmenity = @"
                        INSERT INTO ItemAmenities (GUID, ItemId, AmenityId)
                        VALUES (@GUID, @ItemId, @AmenityId)";
                            using (SqlCommand cmdAmenity = new SqlCommand(queryAmenity, conn, transaction))
                            {
                                cmdAmenity.Parameters.AddWithValue("@GUID", Guid.NewGuid());
                                cmdAmenity.Parameters.AddWithValue("@ItemId", itemID);
                                cmdAmenity.Parameters.AddWithValue("@AmenityId", amenityId);
                                cmdAmenity.ExecuteNonQuery();
                            }
                        }
                    }

                    // Update attractions: remove all and re-insert from grid
                    string deleteAttractions = "DELETE FROM ItemAttractions WHERE ItemId = @ItemId";
                    using (SqlCommand cmdDel = new SqlCommand(deleteAttractions, conn, transaction))
                    {
                        cmdDel.Parameters.AddWithValue("@ItemId", itemID);
                        cmdDel.ExecuteNonQuery();
                    }

                    string queryAttraction = @"
                INSERT INTO ItemAttractions (GUID, ItemId, AttractionId, Distance, DurationOnFoot, DurationByCar)
                VALUES (@GUID, @ItemId, @AttractionId, @Distance, @DurationOnFoot, @DurationByCar)";

                    foreach (DataGridViewRow row in AttractionDataView.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string distanceStr = row.Cells["Distance"].Value?.ToString();
                        if (string.IsNullOrWhiteSpace(distanceStr))
                        {
                            continue;
                        }

                        int attractionId = Convert.ToInt32(row.Cells["AreaId"].Value);
                        object distance = distanceStr;
                        object onFoot = string.IsNullOrWhiteSpace(row.Cells["On Foot (minutes)"].Value?.ToString()) ? DBNull.Value : (object)row.Cells["On Foot (minutes)"].Value;
                        object byCar = string.IsNullOrWhiteSpace(row.Cells["By Car (minutes)"].Value?.ToString()) ? DBNull.Value : (object)row.Cells["By Car (minutes)"].Value;

                        using (SqlCommand cmdAttraction = new SqlCommand(queryAttraction, conn, transaction))
                        {
                            cmdAttraction.Parameters.AddWithValue("@GUID", Guid.NewGuid());
                            cmdAttraction.Parameters.AddWithValue("@ItemId", itemID);
                            cmdAttraction.Parameters.AddWithValue("@AttractionId", attractionId);
                            cmdAttraction.Parameters.AddWithValue("@Distance", distance);
                            cmdAttraction.Parameters.AddWithValue("@DurationOnFoot", onFoot);
                            cmdAttraction.Parameters.AddWithValue("@DurationByCar", byCar);
                            cmdAttraction.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Item updated successfully!");
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error updating item: " + ex.Message);
                }
            }
        }


        private void showform()
        {
            var form = new Manager();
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

        private void Capacity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Type_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private int[] GetSelectedAmenityIds()
        {
            var selectedIds = new List<int>();
            foreach (DataGridViewRow row in AmentiesDataView.Rows)
            {
                if (Convert.ToBoolean(row.Cells["Select"].Value) == true)
                {
                    if (int.TryParse(row.Cells["ID"].Value?.ToString(), out int id))
                    {
                        selectedIds.Add(id);
                    }
                }
            }
            return selectedIds.ToArray();
        }

        private void ItemType()
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();
                string query = "SELECT ID, Name FROM itemtypes";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                Type.DataSource = dataTable;
                Type.DisplayMember = "Name";
                Type.ValueMember = "ID";
            }
        }

        private void Amenities_Click(object sender, EventArgs e)
        {

        }
        private void AmenitiesData()
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT ID, Name FROM Amenities";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (!dt.Columns.Contains("Select"))
                    {
                        dt.Columns.Add("Select", typeof(bool));
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        row["Select"] = false;
                    }

                    AmentiesDataView.DataSource = dt;

                    foreach (DataGridViewColumn col in AmentiesDataView.Columns)
                    {
                        col.ReadOnly = (col.Name != "Select");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data not loading: " + ex.Message);
                }
            }
        }
        private void LoadSelectedAmenities(int itemID)
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                try
                {
                    conn.Open();

                    // Get selected AmenityIds for this item
                    string amenityQuery = @"SELECT AmenityId FROM ItemAmenities WHERE ItemId = @ItemID";
                    using (SqlCommand cmd = new SqlCommand(amenityQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", itemID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            var amenityIds = new HashSet<int>();
                            while (reader.Read())
                            {
                                amenityIds.Add(Convert.ToInt32(reader["AmenityId"]));
                            }

                            // Now mark checkboxes in DataGridView based on this set
                            foreach (DataGridViewRow row in AmentiesDataView.Rows)
                            {
                                if (row.Cells["ID"].Value != null && row.Cells["Select"] != null)
                                {
                                    if (int.TryParse(row.Cells["ID"].Value.ToString(), out int id))
                                    {
                                        row.Cells["Select"].Value = amenityIds.Contains(id);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to load selected amenities: " + ex.Message);
                }
            }
        }

        private void AttractionDataView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void attractiondataview()
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    a.Areaid AS AreaId,
                    a.Name AS Attraction,
                    ar.Name AS Area,
                    '' AS Distance, 
                    '' AS [On Foot (minutes)],
                    '' AS [By Car (minutes)]
                FROM Attractions a
                JOIN Areas ar ON a.AreaID = ar.ID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    AttractionDataView.DataSource = dt;

                
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Data not loading: " + ex.Message);
                }
            }
        }


        private void AttractionDataView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = AttractionDataView.Rows[e.RowIndex];
                selectedAreaId = Convert.ToInt32(row.Cells["AreaID"].Value);
            }
        }

        private void nextbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Title.Text) || string.IsNullOrWhiteSpace(ExactAddress.Text) || string.IsNullOrWhiteSpace(ApproximateAddress.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (Type.SelectedValue == null || Type.SelectedValue.ToString() == "0")
            {
                MessageBox.Show("Please select a valid item type.");
                return;
            }
            if (Capacity.Value <= 0 || Bed.Value < 0 || Bedroom.Value < 0 || Bathroom.Value < 0)
            {
                MessageBox.Show("Please enter valid values for capacity, number of beds, bedrooms, and bathrooms.");
                return;
            }
            if (Mininum.Value <= 0 || Maximun.Value <= 0 || Mininum.Value > Maximun.Value)
            {
                MessageBox.Show("Please enter valid values for minimum and maximum nights.");
                return;
            }

            if (tabControl1.SelectedIndex < tabControl1.TabCount - 1)
            {
                allowTabChange = true;
                tabControl1.SelectedIndex++;
                allowTabChange = false;

                if (tabControl1.SelectedIndex == 1)
                {
                    button1.Text = "Close";
                }
                else if (tabControl1.SelectedIndex == 2)
                {
                    nextbtn.Visible = false;
                    button1.Text = "Finish";
                }
            }
        }

        // Load existing data for editing
        private void LoadItemData(int itemID)
        {
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                conn.Open();

                // Load main item data
                string query = @"SELECT * FROM Items WHERE ID = @ItemID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Title.Text = reader["Title"].ToString();
                            ExactAddress.Text = reader["ExactAddress"].ToString();
                            ApproximateAddress.Text = reader["ApproximateAddress"].ToString();
                            Description.Text = reader["Description"].ToString();
                            HostRules.Text = reader["HostRules"].ToString();
                            Capacity.Value = Convert.ToInt32(reader["Capacity"]);
                            Bed.Value = Convert.ToInt32(reader["NumberOfBeds"]);
                            Bedroom.Value = Convert.ToInt32(reader["NumberOfBedrooms"]);
                            Bathroom.Value = Convert.ToInt32(reader["NumberOfBathrooms"]);
                            Mininum.Value = Convert.ToInt32(reader["MinimumNights"]);
                            Maximun.Value = Convert.ToInt32(reader["MaximumNights"]);
                            Type.SelectedValue = reader["ItemTypeID"];
                            selectedAreaId = Convert.ToInt32(reader["AreaID"]);
                        }
                    }
                }

                // Load amenities
                string amenityQuery = @"SELECT AmenityId FROM ItemAmenities WHERE ItemId = @ItemID";
                using (SqlCommand cmd = new SqlCommand(amenityQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var amenityIds = new HashSet<int>();
                        while (reader.Read())
                        {
                            amenityIds.Add(Convert.ToInt32(reader["AmenityId"]));
                        }

                        foreach (DataGridViewRow row in AmentiesDataView.Rows)
                        {
                            if (row.Cells["ID"].Value != null && row.Cells["Select"] != null)
                            {
                                if (int.TryParse(row.Cells["ID"].Value.ToString(), out int id))
                                {
                                    
                                    row.Cells["Select"].Value = amenityIds.Contains(id);
                                }
                            }
                        }
                    }
                }
                AmentiesDataView.Refresh();



                // Load attractions
                string attractionQuery = @"SELECT * FROM ItemAttractions WHERE ItemId = @ItemID";
                using (SqlCommand cmd = new SqlCommand(attractionQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ItemID", itemID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {

                            foreach (DataGridViewRow row in AttractionDataView.Rows)
                            {
                                if (row.IsNewRow) continue;
                                int attractionId = Convert.ToInt32(row.Cells["AreaId"].Value);
                                if (attractionId == Convert.ToInt32(reader["AttractionId"]))
                                {
                                    row.Cells["Distance"].Value = reader["Distance"].ToString();
                                    row.Cells["On Foot (minutes)"].Value = reader["DurationOnFoot"].ToString();
                                    row.Cells["By Car (minutes)"].Value = reader["DurationByCar"].ToString();
                                }
                            }
                        }
                    }
                }
            }
        }

        private void AmentiesDataView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}


