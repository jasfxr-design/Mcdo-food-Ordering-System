using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

namespace Mcdo_food_Ordering_System
{
    public partial class menuForm : UserControl
    {
        string connection = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\jasfer\OneDrive\Documents\Foodorderingsystem.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False";

        private decimal grandTotal = 0m;

        public menuForm()
        {
            InitializeComponent();

            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.FlowDirection =
                FlowDirection.LeftToRight;

            SetupOrderGrid();

        
            LoadMenuItems();

            
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            btnClear.Click += btnClear_Click;
            btnRemove.Click += btnRemove_Click;

            
            cmbPayment.Items.Clear();

            cmbPayment.Items.Add("Cash");
            cmbPayment.Items.Add("GCash");
            cmbPayment.Items.Add("Card");

            cmbPayment.SelectedIndex = 0;


        }



        private void SetupOrderGrid()
        {
            dgvOrder.Columns.Clear();

            dgvOrder.Columns.Add("Product", "Product");
            dgvOrder.Columns.Add("Qty", "Qty");
            dgvOrder.Columns.Add("Price", "Price");
            dgvOrder.Columns.Add("Total", "Total");

            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.ReadOnly = true;

            dgvOrder.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrder.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrder.MultiSelect = false;
        }

       

        private void LoadMenuItems()
        {
            flowLayoutPanel1.Controls.Clear();

            AddMenuItem(
                "1pc. Chicken McDo with Rice",
                99.00m, 99, "chicken.jpg");

            AddMenuItem(
                "Burger McDo",
                49.00m, 99, "burger.jpg");

            AddMenuItem(
                "Dark Chocolate Cake",
                120.00m, 99, "Dark Chocolate Cake.jpg");

            AddMenuItem(
                "Fries",
                45.00m, 99, "fries.jpg");

            AddMenuItem(
                "Sausage Platter with Rice",
                89.00m, 99, "Sausage Platter with Rice.jpg");

            AddMenuItem(
                "McSpaghetti",
                79.00m, 99, "McSpaghetti.jpg");

            AddMenuItem(
                "Coke",
                79.00m, 99, "coke.jpg");

            AddMenuItem(
                "Happy Meal",
                79.00m, 99, "happy meal.jpg");

            AddMenuItem(
                "McCafé Americano",
                79.00m, 99, "McCafé Americano.jpg");

            AddMenuItem(
                "McCafé Iced Mocha",
                79.00m, 99, "McCafé Iced Mocha.jpg");
        }

        

        private void AddMenuItem(
            string name,
            decimal price,
            int stock,
            string imageFile)
        {
            Panel item = new Panel();

            item.Size = new Size(210, 215);
            item.BackColor = Color.Red;
            item.BorderStyle = BorderStyle.FixedSingle;
            item.Margin = new Padding(5);

            // Food Picture
            PictureBox pic = new PictureBox();

            pic.Dock = DockStyle.Top;
            pic.Height = 100;
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.White;

            string imagePath = Path.Combine(
                Application.StartupPath,
                "FoodImages",
                imageFile);

            if (File.Exists(imagePath))
            {
                using (Image originalImage =
                    Image.FromFile(imagePath))
                {
                    pic.Image = new Bitmap(originalImage);
                }
            }

           
            Label lblName = new Label();

            lblName.Text = name;
            lblName.Location = new Point(5, 103);
            lblName.Size = new Size(195, 30);
            lblName.ForeColor = Color.White;
            lblName.Font = new Font(
                "Arial", 9, FontStyle.Bold);

          
            Label lblPrice = new Label();

            lblPrice.Text = "₱" + price.ToString("0.00");
            lblPrice.Location = new Point(5, 133);
            lblPrice.Size = new Size(100, 20);
            lblPrice.ForeColor = Color.White;

           
            Label lblStock = new Label();

            lblStock.Text = "Stock: " + stock;
            lblStock.Location = new Point(5, 153);
            lblStock.Size = new Size(100, 20);
            lblStock.ForeColor = Color.White;

          
            NumericUpDown numQty = new NumericUpDown();

            numQty.Location = new Point(5, 177);
            numQty.Size = new Size(60, 25);
            numQty.Minimum = 1;
            numQty.Maximum = stock > 0 ? stock : 1;
            numQty.Enabled = stock > 0;

           
            Button btnAdd = new Button();

            btnAdd.Text = "ADD";
            btnAdd.Location = new Point(120, 175);
            btnAdd.Size = new Size(75, 27);
            btnAdd.BackColor = Color.Yellow;
            btnAdd.FlatStyle = FlatStyle.Flat;

            btnAdd.Click += (sender, e) =>
            {
                if (stock <= 0)
                {
                    MessageBox.Show(
                        "This product is out of stock.");
                    return;
                }

                int quantity = (int)numQty.Value;

                AddToOrder(name, price, quantity);

                MessageBox.Show(
                    name + " successfully added!",
                    "Order Added");
            };

          
            item.Controls.Add(pic);
            item.Controls.Add(lblName);
            item.Controls.Add(lblPrice);
            item.Controls.Add(lblStock);
            item.Controls.Add(numQty);
            item.Controls.Add(btnAdd);

            flowLayoutPanel1.Controls.Add(item);
        }

        

        private void AddToOrder(
            string name,
            decimal price,
            int quantity)
        {
            bool found = false;

            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["Product"].Value != null &&
                    row.Cells["Product"].Value.ToString() == name)
                {
                    int oldQuantity =
                        Convert.ToInt32(row.Cells["Qty"].Value);

                    int newQuantity = oldQuantity + quantity;

                    decimal total = price * newQuantity;

                    row.Cells["Qty"].Value = newQuantity;

                    row.Cells["Total"].Value =
                        total.ToString("₱0.00");

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                decimal total = price * quantity;

                dgvOrder.Rows.Add(
                    name,
                    quantity,
                    price.ToString("₱0.00"),
                    total.ToString("₱0.00")
                );
            }

            UpdateGrandTotal();
        }

       

        private void UpdateGrandTotal()
        {
            grandTotal = 0m;

            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    string value =
                        row.Cells["Total"].Value.ToString();

                    value = value.Replace("₱", "");

                    grandTotal +=
                        Convert.ToDecimal(value);
                }
            }

            lblTotal.Text =
                "Total (₱): " + grandTotal.ToString("0.00");
        }

        private void flowLayoutPanel1_Paint(
    object sender, PaintEventArgs e)
        {

        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please add products first!",
                    "Empty Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

           
            string paymentMethod =
                cmbPayment.SelectedItem.ToString();

            DialogResult result = MessageBox.Show(
                "Confirm your order?\n\n" +
                "Total Amount: ₱" +
                grandTotal.ToString("0.00") +
                "\nPayment Method: " +
                paymentMethod,

                "Place Order",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "ORDER SUCCESSFUL!\n\n" +
                    "Total Amount: ₱" +
                    grandTotal.ToString("0.00") +
                    "\nPayment Method: " +
                    paymentMethod,

                    "Order Confirmation",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("No orders to clear!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear all orders?",
                "Clear Orders",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                dgvOrder.Rows.Clear();

                grandTotal = 0m;

                UpdateGrandTotal();

                MessageBox.Show(
                    "All orders have been cleared!",
                    "Clear Successful"
                );
            }

        }

            

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to remove!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this product?",
                "Remove Order",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DataGridViewRow selectedRow =
                    dgvOrder.SelectedRows[0];

                dgvOrder.Rows.Remove(selectedRow);

                UpdateGrandTotal();
            }
        }
    }
}
