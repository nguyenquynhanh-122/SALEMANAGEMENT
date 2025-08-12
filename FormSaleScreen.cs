using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASMPART1DTB
{
    public partial class FormSaleScreen : Form
    {
        private readonly string connectionString = "Data Source=LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        private DataTable shoppingCart = new DataTable();


        public FormSaleScreen()
        {
            InitializeComponent();
        }
        private void FormSaleScreen_Load(object sender, EventArgs e)
        {
            // Tải dữ liệu cần thiết khi form mở
            LoadCustomers();
            LoadProducts();

            // Thiết lập cấu trúc cho giỏ hàng
            SetupShoppingCart();
            dgvProduct.CellDoubleClick += dgvProductList_CellDoubleClick;

        }


        private void LoadCustomers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT CustomerID, CustomerName FROM Customers";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Giả sử ComboBox khách hàng tên là cmbCustomer
                    cmbCustomer.DataSource = dt;
                    cmbCustomer.DisplayMember = "CustomerName"; // Hiển thị tên
                    cmbCustomer.ValueMember = "CustomerID"; // Lưu trữ ID
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer list: " + ex.Message);
            }
        }


        private void LoadProducts(string keyword = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT ProductID, ProductName, SellingPrice, QuantityInStock FROM Products WHERE QuantityInStock > 0";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProduct.DataSource = dt; // sửa đúng tên
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Product loading error: " + ex.Message);
            }
        }

        private void SetupShoppingCart()
        {
            shoppingCart.Columns.Add("ProductID", typeof(int));
            shoppingCart.Columns.Add("ProductName", typeof(string));
            shoppingCart.Columns.Add("Quantity", typeof(int));
            shoppingCart.Columns.Add("Price", typeof(decimal));
            shoppingCart.Columns.Add("SubTotal", typeof(decimal), "Quantity * Price");

            dgvCart.DataSource = shoppingCart;
        }

        private void dgvProductList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProduct.Rows[e.RowIndex];

            int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
            string productName = row.Cells["ProductName"].Value.ToString();
            decimal price = Convert.ToDecimal(row.Cells["SellingPrice"].Value);

            DataRow existingItem = shoppingCart.Select($"ProductID = {productId}").FirstOrDefault();

            if (existingItem != null)
            {
                existingItem["Quantity"] = Convert.ToInt32(existingItem["Quantity"]) + 1;
            }
            else
            {
                shoppingCart.Rows.Add(productId, productName, 1, price);
            }

            CalculateTotalAmount();
        }

        private void CalculateTotalAmount()
        {
            decimal total = 0;
            if (shoppingCart.Rows.Count > 0)
            {
                total = Convert.ToDecimal(shoppingCart.Compute("SUM(SubTotal)", string.Empty));
            }

            lblTotalAmount.Text = "Total amount: " + total.ToString("N0") + " Đ";
        }

        
        // Nút xóa sản phẩm khỏi giỏ hàng
        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            // Xóa dữ liệu trong giỏ hàng
            shoppingCart.Rows.Clear();

            // Cập nhật lại DataGridView
            dgvCart.DataSource = null;
            dgvCart.DataSource = shoppingCart;

            // Tính lại tổng tiền
            CalculateTotalAmount();

            // Reset chọn khách hàng
            cmbCustomer.SelectedIndex = -1;
        }
        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null)
            {
                if (dgvCart.DataSource == null)
                {
                    dgvCart.Rows.Remove(dgvCart.CurrentRow);
                }
                else
                {
                    DataTable dt = dgvCart.DataSource as DataTable;
                    if (dt != null)
                    {
                        dt.Rows.RemoveAt(dgvCart.CurrentRow.Index);
                    }
                }

                CalculateTotalAmount();
            }
            else
            {
                MessageBox.Show("Please select an item in your cart to delete.", "Notification");
            }
        }
        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text);
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            FormStatistics statisticsForm = new FormStatistics();
            statisticsForm.Show();
        }
    }
}
