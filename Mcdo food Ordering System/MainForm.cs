using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mcdo_food_Ordering_System
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this app?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Form1 loginForm =new Form1();
                loginForm.Show();

                this.Hide();
            }
        }

        private void menu_btn_Click(object sender, EventArgs e)
        {
            menuForm1.Visible = true;
            inventoryForm1.Visible = false;
            categoriesForm1.Visible = false;
        }

        private void inventory_btn_Click(object sender, EventArgs e)
        {
            menuForm1.Visible = false;
            inventoryForm1.Visible = true;
            categoriesForm1.Visible = false;
        }


        private void categories_btn_Click(object sender, EventArgs e)
        {
            menuForm1.Visible = false;
            inventoryForm1.Visible = false;
            categoriesForm1.Visible = true;
           
        }
    }
}
