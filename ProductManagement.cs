using System;
using System.Collections;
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
    public partial class ProductManagement1 : Form
    {
        private const string ConnectionString = "Data Source=LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        public string userRole; // BIẾN MỚI: Dùng để lưu vai trò người dùng

        public ProductManagement1()
        {
            InitializeComponent();
            userRole = "admin"; // Có thể gán quyền mặc định để test giao diện
        }
        public ProductManagement1(string userRole)
        {
            InitializeComponent();
            this.userRole = userRole; // Lưu vai trò được truyền vào biến userRole
        }



        private void ProductManagement_Load(object sender, EventArgs e)
        {
            LoadProductsData(); // Tải dữ liệu ban đầu
            ApplyPermissions(); // Áp dụng quyền hạn
            this.Text = $"Home Screen - Product Management (Roles): {userRole})";
        }

        // HÀM PHÂN QUYỀN: Trái tim của chức năng
        // Trong file ProductManagement1.cs

        //private void ApplyPermissions()
        //{
        //    // LẤY ROLE TỪ CURRENTUSER
        //    string normalizedRole = (CurrentUser.Role ?? "").Trim().ToLower();

        //    // Phân quyền cho nút/menu quản lý khách hàng
        //    bool canAccessCustomers = (normalizedRole == "Admin" || normalizedRole == "sales staff");
        //    // Giả sử bạn có menu item tên là menuManageCustomers
        //    customerManagementToolStripMenuItem.Enabled = canAccessCustomers;

        //    // Phân quyền cho các nút trên form này
        //    bool canManageProducts = (normalizedRole == "Admin" || normalizedRole == "warehouse staff");
        //    btnAdd.Enabled = canManageProducts;
        //    btnUpdate.Enabled = canManageProducts;
        //    btnDelete.Enabled = canManageProducts;
        //}

        private void ApplyPermissions()
        {

            string role = Global.CurrentUserRole;

            if (role == "admin")
            {
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else if (role == "sales1")
            {
                btnAdd.Enabled = false; 
                btnUpdate.Enabled = true; 
                btnDelete.Enabled = false; 
            }
            else if (role == "warehouse")
            {
                btnAdd.Enabled = true; 
                btnUpdate.Enabled = true; 
                btnDelete.Enabled = false; 
            }
        }


        //--- CÁC PHƯƠNG THỨC XỬ LÝ SỰ KIỆN CHO NÚT ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Please fill in all information fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal unitPrice) || !int.TryParse(txtStock.Text, out int quantity))
            {
                MessageBox.Show("Unit price and quantity must be valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 2. Sử dụng khối 'using' để đảm bảo kết nối được đóng tự động
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Products (ProductName, SellingPrice, QuantityInStock) VALUES (@Name, @Price, @Stock)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", unitPrice);
                        cmd.Parameters.AddWithValue("@Stock", quantity);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProductsData(); // Tải lại dữ liệu sau khi thêm
                            btnClear_Click(sender, e); // Xóa các ô nhập liệu
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MessageBox.Show("The Add Product function is called!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text)) return;

            if (MessageBox.Show($"Are you sure you want to delete the product? '{txtProductName.Text}'?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(ConnectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Products WHERE ProductID = @ID";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtProductCode.Text));
                            if (cmd.ExecuteNonQuery() > 0)
                            {
                                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadProductsData(); // Tải lại dữ liệu
                                btnClear_Click(sender, e); // Xóa các ô nhập liệu
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error while deleting product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                MessageBox.Show("The Delete Product function is called!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text)) return;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string query = "UPDATE Products SET ProductName = @Name, SellingPrice = @Price, QuantityInStock = @Stock WHERE ProductID = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@Stock", Convert.ToInt32(txtStock.Text));
                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtProductCode.Text));

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show("Product update successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadProductsData(); // Tải lại dữ liệu
                            btnClear_Click(sender, e); // Xóa các ô nhập liệu
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while updating product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            MessageBox.Show("The Product Update function is called!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSearch.Clear();
            dgvProducts.ClearSelection(); // Bỏ chọn hàng đang chọn
            txtProductName.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProductsData(txtSearch.Text.Trim()); // Gọi hàm tải dữ liệu với từ khóa tìm kiếm
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter keywords to search.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    // Câu lệnh SQL tìm kiếm theo Tên sản phẩm hoặc theo ID
                    // Toán tử LIKE với %keyword% giúp tìm kiếm gần đúng (chứa từ khóa)
                    string query = "SELECT ProductID, ProductName, SellingPrice, QuantityInStock FROM Products WHERE ProductName LIKE @keyword OR ProductID LIKE @keyword";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);

                    // Thêm tham số @keyword. Dấu % ở đầu và cuối để tìm kiếm bất kỳ vị trí nào trong chuỗi.
                    da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Giả sử DataGridView của bạn tên là dgvProducts
                    dgvProducts.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No products were found matching the keyword.", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error while searching: " + ex.Message);
            }
       } 


        //--- SỰ KIỆN CỦA DATAGRIDVIEW ---

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo người dùng click vào một hàng hợp lệ
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                // Hiển thị dữ liệu từ hàng được chọn lên các TextBox
                txtProductCode.Text = row.Cells[0].Value.ToString();
                txtProductName.Text = row.Cells[1].Value.ToString();
                txtPrice.Text = row.Cells[2].Value.ToString();
                txtStock.Text = row.Cells[3].Value.ToString();

                // Cập nhật trạng thái các nút
                btnAdd.Enabled = false;
                btnClear.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }


        // 3. Hàm tải dữ liệu được Overload (nạp chồng)
        private void LoadProductsData(string searchTerm = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    string query = "SELECT ProductID, ProductName, SellingPrice, QuantityInStock FROM Products";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProducts.DataSource = dt; // Giả sử DataGridView tên là dgvProducts
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product data: " + ex.Message);
            }
        }

        private void customerManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Tạo một đối tượng mới của FormCustomer2
                FormCustomer2 formCustomer = new FormCustomer2();

                // Hiển thị form khách hàng như một hộp thoại (dialog)
                // Code sẽ dừng ở đây cho đến khi formCustomer được đóng lại.
                formCustomer.ShowDialog();

                // Sau khi formCustomer đóng, code sẽ tiếp tục chạy từ đây.
                // Form chính tự động được kích hoạt lại, không cần làm gì thêm.
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to open customer management screen. Error: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }

}
