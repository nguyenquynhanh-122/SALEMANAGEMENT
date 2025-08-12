using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASMPART1DTB
{
    public partial class Form5 : Form
    {
        List<Product> productList = new List<Product>();
        public Form5()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Tạo danh sách sản phẩm
            productList.Add(new Product { Name = "Laptop Dell", Price = 15000 });
            productList.Add(new Product { Name = "iPhone 14", Price = 140000 });
            productList.Add(new Product { Name = "Sony Headphones", Price = 40000 });

            // Thiết lập cột cho DataGridView giỏ hàng
            SetupCartGrid();
            dataGridView2.DataSource = productList;
        }

        private void SetupCartGrid()
        {
            dataGridView2.Columns.Add("ProductName", "Product Name");
            dataGridView2.Columns.Add("Price", "Unit Price");
            dataGridView2.Columns.Add("Quantity", "Quantity");
            dataGridView2.Columns.Add("Total", "Total");

            dataGridView2.Columns["Price"].DefaultCellStyle.Format = "c0";
            dataGridView2.Columns["Total"].DefaultCellStyle.Format = "c0";
            dataGridView2.AllowUserToAddRows = false;
        }

        private void AddToCart(Product product)
        {
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["ProductName"].Value.ToString() == product.Name)
                {
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value) + 1;
                    row.Cells["Quantity"].Value = quantity;
                    row.Cells["Total"].Value = quantity * product.Price;
                    UpdateTotal();
                    return;
                }
            }
            dataGridView2.Rows.Add(product.Name, product.Price, 1, product.Price);
            UpdateTotal();
        }
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["Total"].Value != null)
                    total += Convert.ToDecimal(row.Cells["Total"].Value);
            }
            lblTotalAmount.Text = $"Total amount: {total:C0}";
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                dataGridView2.Rows.RemoveAt(dataGridView2.SelectedRows[0].Index);
                UpdateTotal();
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            dataGridView2.Rows.Clear();
            UpdateTotal();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dataGridView2.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }
            MessageBox.Show("Payment successful!");
            dataGridView2.Rows.Clear();
            UpdateTotal();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();
            var filtered = productList.FindAll(p => p.Name.ToLower().Contains(keyword));
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = filtered;
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string productName = dataGridView2.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                Product selected = productList.Find(p => p.Name == productName);
                if (selected != null)
                {
                    AddToCart(selected);
                }
            }
        }

       
    }
}
