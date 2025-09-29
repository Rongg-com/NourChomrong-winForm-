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

namespace NourChomrong_winForm_.Auth
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))

            this.Load += async (s, e) =>
            {
                if (Properties.Settings.Default.Isloggedin)
                {
                    using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
                    {
                        try
                        {
                            await conn.OpenAsync(); 
                        }
                        catch
                        {
                            await Task.Delay(700);
                            MessageBox.Show("Database connection failed. Please Try again or Restart The Program.");
                            return; 
                        }
                    }

                    await Task.Delay(700);
                    Mainformload();
                    this.Hide();
                }
            };
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string username = UserTextBox.Text;
            string password = PasswordTextBox.Text;

            UserError.Text = "";
            PasswordError.Text = "";
            bool hasError = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                UserError.ForeColor = Color.Red;
                UserError.Text = "Username is required.";
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                PasswordError.ForeColor = Color.Red;
                PasswordError.Text = "Password is required.";
                hasError = true;
            }

            if (hasError)
            {
                return;
            }

            using (SqlConnection conn = new SqlConnection(DBconnection.Connection))
            {
                try
                {
                    string query = "SELECT ID, UserTypeID FROM Users WHERE Username = @Username AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            int userId = Convert.ToInt32(reader["ID"]);
                            int userTypeId = Convert.ToInt32(reader["UserTypeID"]);

                            Properties.Settings.Default.ID = userId;
                            Properties.Settings.Default.UserTypeID = userTypeId;

                            Properties.Settings.Default.Username = username;
                            Properties.Settings.Default.Isloggedin = checkKeepMe.Checked;
                            Properties.Settings.Default.Save();

                            Mainformload();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var form = new Register();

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

        private void checkShowwPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkShowwPassword.Checked)
            {
                PasswordTextBox.UseSystemPasswordChar = false;
            }
            else
            {
                PasswordTextBox.UseSystemPasswordChar = true;
            }
        }

        private void PasswordTextBox_TextChanged(object sender, EventArgs e)
        {
            checkShowwPassword_CheckedChanged(sender, e);
        }
        private void Mainformload()
        {
            var form = new Main.Main();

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

        private void checkKeepMe_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            FormControl();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Show();

        }
        private void FormControl()
        {
            this.ControlBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Text = "Seoul Stay - Welcome";
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
