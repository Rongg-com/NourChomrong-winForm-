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
    public partial class Add_Edit_Manager : Form
    {
        private bool isEditMode = false;

        public Add_Edit_Manager()
        {
            InitializeComponent();
            isEditMode = false;
        }

        public Add_Edit_Manager(int itemID)
        {
            InitializeComponent();
            isEditMode = true;

          
        }

        private void Add_Edit_Manager_Load(object sender, EventArgs e)
        {
            FormControl();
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
    }
}
