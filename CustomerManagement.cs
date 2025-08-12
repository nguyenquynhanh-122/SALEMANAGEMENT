using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;

//namespace ASMPART1DTB
//{
//    public partial class Form4 : Form
//    {
//        private readonly string connectionString  = "Data Source=LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";


//        public Form4()
//        {
//            InitializeComponent();
//        }

//        private void Form4_Load(object sender, EventArgs e)
//        {
//            LoadCustomerData();
//            SetInitialButtonStates();
//        }

//        private void SetInitialButtonStates()
//        {
//            btnAdd.Enabled = true;
//            btnRefresh.Enabled = true;
//            btnUpdate.Enabled = false;
//            btnDelete.Enabled = false;
//        }

//        private void ClearForm()
//        {
//            txtCustomerID.Clear();
//            txtCustomerName.Clear();
//            txtPhoneNumber.Clear();
//            txtAddress.Clear();
//            txtSearch.Clear();
//            txtCustomerName.Focus();
//            SetInitialButtonStates();
//        }

//        // Phương thức chính để tải dữ liệu khách hàng lên DataGridView
//        private void LoadCustomerData(string keyword = null)
//        //{
//        //    try
//        //    {
//        //        using (SqlConnection conn = new SqlConnection(connectionString))
//        //        {
//        //            string query;
//        //            if (string.IsNullOrEmpty(keyword))
//        //            {
//        //                query = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers ORDER BY CustomerName";
//        //            }
//        //            else
//        //            {
//        //                query = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers WHERE CustomerName LIKE N'%' + @Keyword + '%' OR PhoneNumber LIKE '%' + @Keyword + '%' ORDER BY CustomerName";
//        //            }
//        //            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
//        //            {
//        //                if (!string.IsNullOrEmpty(keyword))
//        //                {
//        //                    adapter.SelectCommand.Parameters.AddWithValue("@Keyword", keyword);
//        //                }

//        //                DataTable dt = new DataTable();
//        //                adapter.Fill(dt);
//        //                dgvCustomer.DataSource = dt;

//        //                // Tùy chỉnh tiêu đề cho các cột
//        //                dgvCustomer.Columns["CustomerID"].HeaderText = "Mã KH";
//        //                dgvCustomer.Columns["CustomerName"].HeaderText = "Tên khách hàng";
//        //                dgvCustomer.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
//        //                dgvCustomer.Columns["Address"].HeaderText = "Địa chỉ";
//        //            }

//        //        }
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        MessageBox.Show("Không thể tải dữ liệu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//        //    }

//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();

//                    string query;
//                    SqlCommand cmd = new SqlCommand();
//                    cmd.Connection = conn;

//                    if (string.IsNullOrWhiteSpace(keyword))
//                    {
//                        // Nếu không tìm kiếm, lấy tất cả sản phẩm
//                        //query = "SELECT ProductID, ProductName, SellingPrice, QuantityInStock FROM Products";
//                        query = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers ORDER BY CustomerName";

//                    }
//                    else
//                    {
//                        // Nếu có tìm kiếm, lọc theo tên hoặc mã
//                        //query = "SELECT ProductID, ProductName, SellingPrice, QuantityInStock FROM Products WHERE ProductName LIKE @SearchTerm OR CAST(ProductID AS VARCHAR) LIKE @SearchTerm";
//                        query = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers WHERE CustomerName LIKE N'%' + @Keyword + '%' OR PhoneNumber LIKE '%' + @Keyword + '%' ORDER BY CustomerName";
//                        cmd.Parameters.AddWithValue("@SearchTerm", "%" + keyword + "%");
//                    }

//                    cmd.CommandText = query;

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
//                    {
//                        DataTable dt = new DataTable();
//                        adapter.Fill(dt);
//                        dgvCustomer.DataSource = dt;

//                        // Đặt lại tiêu đề cột (an toàn hơn khi kiểm tra null)
//                        if (dgvCustomer.Columns.Contains("ProductID"))
//                        {
//                            dgvCustomer.Columns["ProductID"].HeaderText = "Mã sản phẩm";
//                            dgvCustomer.Columns["ProductName"].HeaderText = "Tên sản phẩm";
//                            dgvCustomer.Columns["SellingPrice"].HeaderText = "Đơn giá";
//                            dgvCustomer.Columns["QuantityInStock"].HeaderText = "Số lượng tồn";
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Không thể tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        // Sự kiện khi người dùng click vào một ô trong lưới
//        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0)
//            {
//                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];
//                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
//                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
//                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
//                txtAddress.Text = row.Cells["Address"].Value.ToString();

//                // Kích hoạt nút Cập nhật và Xóa vì đã có khách hàng được chọn
//                btnUpdate.Enabled = true;
//                btnDelete.Enabled = true;
//            }
//        }

//        private void btnSearch_Click(object sender, EventArgs e)
//        {
//            LoadCustomerData(txtSearch.Text.Trim());
//        }

//        private void btnRefresh_Click(object sender, EventArgs e)
//        {
//            ClearForm();
//            LoadCustomerData(); // Tải lại toàn bộ danh sách
//        }

//        private void btnUpdate_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtCustomerID.Text)) return;
//            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
//            {
//                MessageBox.Show("Tên khách hàng không được để trống.", "Cảnh báo");
//                return;
//            }
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = "UPDATE Customers SET CustomerName = @Name, PhoneNumber = @Phone, Address = @Addr WHERE CustomerID = @ID";
//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text.Trim());
//                        cmd.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text.Trim());
//                        cmd.Parameters.AddWithValue("@Addr", txtAddress.Text.Trim());
//                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtCustomerID.Text));

//                        if (cmd.ExecuteNonQuery() > 0)
//                        {
//                            MessageBox.Show("Cập nhật thành công!", "Thành công");
//                            LoadCustomerData();
//                            ClearForm();
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Lỗi khi cập nhật khách hàng: " + ex.Message);
//            }
//        }

//        private void btnAdd_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
//            {
//                MessageBox.Show("Tên khách hàng không được để trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    string query = "INSERT INTO Customers (CustomerName, PhoneNumber, Address) VALUES (@Name, @Phone, @Addr)";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@Name", txtCustomerName.Text.Trim());
//                        cmd.Parameters.AddWithValue("@Phone", txtPhoneNumber.Text.Trim());
//                        cmd.Parameters.AddWithValue("@Addr", txtAddress.Text.Trim());

//                        if (cmd.ExecuteNonQuery() > 0)
//                        {
//                            MessageBox.Show("Thêm khách hàng thành công!", "Thành công");
//                            LoadCustomerData();
//                            ClearForm();
//                        }
//                    }
//                }
//            } 
//            catch (Exception ex)
//            {
//                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message);
//            }
//        }

//        private void btnDelete_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtCustomerID.Text)) return;

//            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng '" + txtCustomerName.Text + "' không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
//            {
//                try
//                {
//                    using (SqlConnection conn = new SqlConnection(connectionString))
//                    {
//                        conn.Open();
//                        string query = "DELETE FROM Customers WHERE CustomerID = @ID";
//                        using (SqlCommand cmd = new SqlCommand(query, conn))
//                        {
//                            cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtCustomerID.Text));
//                            if (cmd.ExecuteNonQuery() > 0)
//                            {
//                                MessageBox.Show("Xóa khách hàng thành công!", "Thành công");
//                                LoadCustomerData();
//                                ClearForm();
//                            }
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message);
//                }
                
//            }
//        }

       
//    }
//}
