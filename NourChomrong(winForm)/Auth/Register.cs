using Microsoft.Data.SqlClient;
using NourChomrong_winForm_.DbConnection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NourChomrong_winForm_.Auth
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

            for (int i = 1; i <= 100; i++)
            {
                FamilyMember.Items.Add(i.ToString());
            }

            if (FamilyMember.Items.Count > 0)
            {
                FamilyMember.SelectedIndex = 0;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Register_Load(object sender, EventArgs e)
        {
            FormControl();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void FormControl()
        {
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Text = "Seoul Stay - Create Account";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new Login();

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
        public void TermChecker()
        {
            if (TermsCheckbox.Checked)
            {
                MessageBox.Show("You have accepted the terms and conditions.");
            }
            else
            {
                MessageBox.Show("You must accept the terms and conditions to proceed.");
            }
        }


        private void TermsCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            linkLabel1_LinkClicked(sender, null);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            //(Application.StartupPath).Parent.Parent.Parent → net9.0 → Debug → bin → Project
            //filePath = "C:\Project\Asset\Terms.txt";
            string projectPath = Directory.GetParent(Application.StartupPath).Parent.Parent.Parent.FullName;
            string filePath = Path.Combine(projectPath, "Asset", "Terms.txt");
            if (File.Exists(filePath))
            {
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                };
                Process.Start(startInfo);
            }
            else
            {
                MessageBox.Show("File not found. Please check the file path.");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private bool? GetSelectedGender()
        {
            if (Male.Checked)
                return true;
            else if (Female.Checked)
                return false;
            else
                return null;
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {

            // default user for testing 1= employee, 2= user
            int usertypeid = 2; 
            //------------------------------------------------


            string username = UsernameTextBox.Text;
            string password = PasswordTextBox.Text;
            string retypePassword = RetypeTextBox.Text;
            string birthdate = DOB.Value.ToString("yyyy-MM-dd");
            string fullname = FullnameTextBox.Text;
            bool? gender = GetSelectedGender();
            int familyCount = Convert.ToInt32(FamilyCount.Value);
            Guid guid = Guid.NewGuid();

            UsernameError.Text = "";
            PasswordError.Text = "";
            RetypeError.Text = "";
            FullnameError.Text = "";
            GenderError.Text = "";
            FamilyError.Text = "";


            bool hasError = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                UsernameError.ForeColor = Color.Red;
                UsernameError.Text = "Username is required.";
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                PasswordError.ForeColor = Color.Red;
                PasswordError.Text = "Password is required.";
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(retypePassword))
            {
                RetypeError.ForeColor = Color.Red;
                RetypeError.Text = "Please retype password.";
                hasError = true;
            }
            else if (password != retypePassword)
            {
                RetypeError.ForeColor = Color.Red;
                RetypeError.Text = "Passwords do not match."; 
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(fullname))
            {
                FullnameError.ForeColor = Color.Red;
                FullnameError.Text = "Full name is required.";
                hasError = true;
            }

            if (gender == null)
            {
                GenderError.ForeColor = Color.Red;
                GenderError.Text = "Please select a gender.";
                hasError = true;
            }
            if(familyCount == 0)
            {
                FamilyError.ForeColor = Color.Red;
                FamilyError.Text = "Please select a family member count.";
                hasError = true;
            }

            if (hasError)
            {
                return;
            }



            if (password.Length < 5)
            {
                MessageBox.Show("Password must be at least 5 characters long.");
                return;
            }

            if (!TermsCheckbox.Checked)
            {
                MessageBox.Show("You must accept the terms and conditions to proceed.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                try
                {
                    conn.Open();

                    // Check username 
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        int userCount = (int)checkCmd.ExecuteScalar();

                        if (userCount > 0)
                        {
                            MessageBox.Show("Username already exists. Please choose a different one.");
                            return;
                        }
                    }

                    // Insert user
                    string query = "INSERT INTO Users (GUID, UserTypeID, Username, Password, FullName, Gender, BirthDate, FamilyCount) " +
                                   "VALUES (@Guid, @Usertypeid, @Username, @Password, @Fullname, @Gender, @BirthDate, @FamilyCount)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Guid", guid);
                        cmd.Parameters.AddWithValue("@Usertypeid", usertypeid);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Fullname", fullname);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@BirthDate", birthdate);
                        cmd.Parameters.AddWithValue("@FamilyCount", familyCount);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Registration successful!");
                            ClearInputs();
                        }
                        else
                        {
                            MessageBox.Show("Registration failed. Please try again.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void ClearInputs()
        {
            UsernameTextBox.Clear();
            PasswordTextBox.Clear();
            RetypeTextBox.Clear();
            FullnameTextBox.Clear();
            DOB.Value = DateTime.Now;
            Male.Checked= false;
            Female.Checked = false;
            FamilyCount.Value = 0;
        }   


        private void FamilyMember_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FamilyCount_ValueChanged(object sender, EventArgs e)
        {
        }
    }
}
