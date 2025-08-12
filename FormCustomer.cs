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
    public partial class FormCustomer2 : Form
    {
        // Chuỗi kết nối đến cơ sở dữ liệu của bạn
        private string connectionString = @"Data Source=LAPTOP-HG0LPH4J\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";
        // Biến để lưu vai trò của người dùng đã đăng nhập
        public string _userRole;

        public FormCustomer2()
        {
            InitializeComponent();
            // Gán một quyền mặc định để có thể test giao diện mà không cần đăng nhập
            this._userRole = "admin";
        }


        public FormCustomer2(string userRole)
        {
            InitializeComponent();
            // Lưu lại vai trò đã được truyền vào
            this._userRole = userRole;
        }

        private void FormCustomer2_Load(object sender, EventArgs e)
        {
            
                // Gọi các hàm cần thiết
                LoadCustomerData();
                ApplyPermissions();

                // Cập nhật tiêu đề form
                this.Text = $"Customer Manager (Role: {CurrentUser.Role})";
        }

        // HÀM PHÂN QUYỀN: Bật/tắt các nút dựa trên vai trò

        public void ApplyPermissions()
        {

            string role = Global.CurrentUserRole;

            if (role == "admin")
            {
                btnAdd.Enabled = true;
                btnUpDate.Enabled = true;
                btnDelete.Enabled = true;
            }
            else if (role == "sales1")
            {
                btnAdd.Enabled = false;
                btnUpDate.Enabled = true;
                btnDelete.Enabled = false;
            }
            else if (role == "warehouse")
            {
                btnAdd.Enabled = true;
                btnUpDate.Enabled = true;
                btnDelete.Enabled = false;
            }
        }


        //public void ApplyPermissions()
        //{
        //    // --- BƯỚC 1: KIỂM TRA GIÁ TRỊ ROLE ---
        //    // Hiển thị chính xác giá trị Role mà FormCustomer2 đang thấy.
        //    MessageBox.Show("Bắt đầu ApplyPermissions trong FormCustomer2.\n" +
        //                    "Vai trò từ CurrentUser.Role là: '" + CurrentUser.Role + "'");

        //    // Chuẩn hóa role
        //    string normalizedRole = (CurrentUser.Role ?? "").Trim().ToLower();

        //    // --- BƯỚC 2: KIỂM TRA LOGIC SO SÁNH ---
        //    // Kiểm tra xem các điều kiện logic trả về kết quả gì.
        //    bool canManageCustomers = (normalizedRole == "admin" || normalizedRole == "sales staff");
        //    bool canAccessEmployeeForm = (normalizedRole == "admin");

        //    MessageBox.Show("Kết quả kiểm tra quyền trong FormCustomer2:\n" +
        //                    "- Được quản lý khách hàng (canManageCustomers)? " + canManageCustomers + "\n" +
        //                    "- Được truy cập form nhân viên (canAccessEmployeeForm)? " + canAccessEmployeeForm);

        //    // --- BƯỚC 3: ÁP DỤNG QUYỀN VÀ BÁO CÁO ---
        //    // Gán quyền cho các nút
        //    try
        //    {
        //        // Phân quyền cho các nút trên form này
        //        btnAdd.Enabled = canManageCustomers;
        //        btnUpDate.Enabled = canManageCustomers;
        //        btnDelete.Enabled = canManageCustomers;

        //        // Phân quyền cho nút "Next Employee"
        //        btnNextEmplyee1.Visible = canAccessEmployeeForm;

        //        MessageBox.Show("Đã áp dụng quyền thành công cho các nút trên FormCustomer2.");
        //    }
        //    catch (Exception ex)
        //    {
        //        // Nếu có lỗi ở đây, NGUYÊN NHÂN LÀ SAI TÊN CONTROL
        //        MessageBox.Show("LỖI!\nKhông thể áp dụng quyền trong FormCustomer2. Có thể bạn đã đặt sai tên một control (ví dụ: btnNextEmployee).\n\nChi tiết lỗi: " + ex.Message);
        //    }
        //}

        private void LoadCustomerData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomer.DataSource = dt; // Giả sử DataGridView tên là dgvCustomers
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message);
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["CustomerID"].Value?.ToString() ?? "";
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter customer name.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Customers (CustomerName, PhoneNumber, Address) VALUES (@name, @phone, @address)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Add customer successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadCustomerData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer:" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer from the list to update.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Customers SET CustomerName = @name, PhoneNumber = @phone, Address = @address WHERE CustomerID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtCustomerID.Text));
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer information updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadCustomerData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer from the list to delete.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirmResult = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Customers WHERE CustomerID = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtCustomerID.Text));
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Customer deleted successfully!", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    LoadCustomerData();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while deleting customer: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadCustomerData();
            txtSearch.Clear(); // Giả sử ô tìm kiếm tên là txtSearch
        }

        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim(); // Giả sử ô tìm kiếm tên là txtSearch
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Customers WHERE CustomerName LIKE @keyword OR PhoneNumber LIKE @keyword OR Address LIKE @keyword";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCustomer.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while searching: " + ex.Message);
            }
        }

      

        private void btnNextEmplyee1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Tạo một đối tượng mới của form Employee_Management
                //    Không cần truyền tham số vì Employee_Management sẽ tự lấy quyền từ CurrentUser.Role
                Employee_Management formEmployee = new Employee_Management();

                // 2. Đăng ký một sự kiện: Khi formEmployee bị đóng, nó sẽ đóng luôn formCustomer hiện tại
                //    Điều này đảm bảo ứng dụng không chạy ngầm sau khi đóng form nhân viên.
                formEmployee.FormClosed += (s, args) => this.Close();

                // 3. Hiển thị form nhân viên lên
                formEmployee.Show();

                // 4. Ẩn form khách hàng (form hiện tại) đi
                this.Hide();
            }
            catch (Exception ex)
            {
                // Bắt lỗi nếu có bất kỳ sự cố nào trong quá trình tạo hoặc hiển thị form mới
                MessageBox.Show("Unable to open employee management screen. Error: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
    
}




