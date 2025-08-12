//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace ASMPART1DTB
//{
//    public partial class Form3 : Form
//    {
//        private readonly string connectionString;

//        public Form3(string connString)
//        {
//            InitializeComponent();
//            this.connectionString = connString;
//        }

//        private void label4_Click(object sender, EventArgs e)
//        {

//        }

//        private void Form3_Load(object sender, EventArgs e)
//        {
//            LoadEmployeeData();
//            SetInitialButtonStates();
//        }

//        private void SetInitialButtonStates()
//        {
//            btnAdd.Enabled = true;
//            btnClear.Enabled = true;
//            btnUpdate.Enabled = false;
//            btnDelete.Enabled = false;
//        }

//        private void ClearForm()
//        {
//            txtEmployeeID.Clear();
//            txtEmployeeName.Clear();
//            txtPosition.Clear();
//            cmbRole.SelectedIndex = -1; // Xóa lựa chọn trong ComboBox
//            txtUsername.Clear();
//            txtPassword.Clear();
//            txtEmployeeName.Focus();
//            SetInitialButtonStates();
//        }
//        //#endregion

//        #region Data Loading and Display (Tải và hiển thị dữ liệu)

//        private void LoadEmployeeData()


//        {
//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    // Sử dụng JOIN để lấy thông tin từ cả 2 bảng Employees và UserAccounts
//                    string query = @"
//                        SELECT 
//                            e.EmployeeID, 
//                            e.EmployeeName, 
//                            e.Position, 
//                            e.Role,
//                            u.Username,
//                            u.Password 
//                        FROM Employees e
//                        LEFT JOIN UserAccounts u ON e.EmployeeID = u.EmployeeID
//                        ORDER BY e.EmployeeID";

//                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
//                    {
//                        DataTable dt = new DataTable();
//                        adapter.Fill(dt);
//                        dgvEmployees.DataSource = dt;

//                        // Tùy chỉnh tiêu đề cột
//                        dgvEmployees.Columns["EmployeeID"].HeaderText = "Mã NV";
//                        dgvEmployees.Columns["EmployeeName"].HeaderText = "Tên nhân viên";
//                        dgvEmployees.Columns["Position"].HeaderText = "Chức vụ";
//                        dgvEmployees.Columns["Role"].HeaderText = "Vai trò";
//                        dgvEmployees.Columns["Username"].HeaderText = "Tên đăng nhập";
//                        dgvEmployees.Columns["Password"].Visible = false; // Ẩn cột mật khẩu cho an toàn
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Không thể tải dữ liệu nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0)
//            {
//                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

//                // Điền dữ liệu vào các control
//                txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
//                txtEmployeeName.Text = row.Cells["EmployeeName"].Value.ToString();
//                txtPosition.Text = row.Cells["Position"].Value.ToString();
//                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
//                txtUsername.Text = row.Cells["Username"].Value.ToString();
//                txtPassword.Text = row.Cells["Password"].Value.ToString();

//                // Kích hoạt các nút
//                btnUpdate.Enabled = true;
//                btnDelete.Enabled = true;
//            }
//        }

//        #endregion

//        #region Button Click Events (Sự kiện nhấn nút)

//        private void btnClear_Click(object sender, EventArgs e)
//        {
//            ClearForm();
//        }

//        private void btnAdd_Click(object sender, EventArgs e)
//        {
//            // Kiểm tra dữ liệu đầu vào
//            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text) ||
//                string.IsNullOrWhiteSpace(txtPosition.Text) ||
//                cmbRole.SelectedItem == null ||
//                string.IsNullOrWhiteSpace(txtUsername.Text) ||
//                string.IsNullOrWhiteSpace(txtPassword.Text))
//            {
//                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
//                return;
//            }

//            // Dùng TRANSACTION để đảm bảo cả 2 lệnh INSERT đều thành công hoặc thất bại cùng lúc
//            using (SqlConnection conn = new SqlConnection(connectionString))
//            {
//                conn.Open();
//                SqlTransaction transaction = conn.BeginTransaction(); // Bắt đầu transaction

//                try
//                {
//                    // 1. INSERT vào bảng Employees
//                    string employeeQuery = "INSERT INTO Employees (EmployeeName, Position, Role) OUTPUT INSERTED.EmployeeID VALUES (@Name, @Pos, @Role)";
//                    int newEmployeeID;
//                    using (SqlCommand cmd = new SqlCommand(employeeQuery, conn, transaction))
//                    {
//                        cmd.Parameters.AddWithValue("@Name", txtEmployeeName.Text);
//                        cmd.Parameters.AddWithValue("@Pos", txtPosition.Text);
//                        cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());

//                        // Lấy ra EmployeeID vừa được tạo
//                        newEmployeeID = (int)cmd.ExecuteScalar();
//                    }

//                    // 2. INSERT vào bảng UserAccounts với EmployeeID vừa nhận được
//                    string userQuery = "INSERT INTO UserAccounts (Username, Password, EmployeeID) VALUES (@User, @Pass, @EmpID)";
//                    using (SqlCommand cmd = new SqlCommand(userQuery, conn, transaction))
//                    {
//                        cmd.Parameters.AddWithValue("@User", txtUsername.Text);
//                        cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);
//                        cmd.Parameters.AddWithValue("@EmpID", newEmployeeID);
//                        cmd.ExecuteNonQuery();
//                    }

//                    transaction.Commit(); // Lưu tất cả các thay đổi nếu không có lỗi
//                    MessageBox.Show("Thêm nhân viên thành công!", "Thành công");
//                }
//                catch (SqlException ex) when (ex.Number == 2627) // Lỗi UNIQUE constraint (tên đăng nhập bị trùng)
//                {
//                    transaction.Rollback(); // Hủy bỏ tất cả thay đổi
//                    MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//                catch (Exception ex)
//                {
//                    transaction.Rollback(); // Hủy bỏ tất cả thay đổi
//                    MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                }
//                finally
//                {
//                    LoadEmployeeData();
//                    ClearForm();
//                }
//            }
//        }

//        private void btnUpdate_Click(object sender, EventArgs e)
//        {
//            // Tương tự btnAdd, nhưng dùng lệnh UPDATE và không cần transaction phức tạp
//            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text)) return;
//            // ... (thêm các bước kiểm tra dữ liệu tương tự như btnAdd) ...

//            try
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    // Cập nhật cả 2 bảng
//                    string query = @"
//                        UPDATE Employees SET EmployeeName = @Name, Position = @Pos, Role = @Role WHERE EmployeeID = @ID;
//                        UPDATE UserAccounts SET Username = @User, Password = @Pass WHERE EmployeeID = @ID;";

//                    using (SqlCommand cmd = new SqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@Name", txtEmployeeName.Text);
//                        cmd.Parameters.AddWithValue("@Pos", txtPosition.Text);
//                        cmd.Parameters.AddWithValue("@Role", cmbRole.SelectedItem.ToString());
//                        cmd.Parameters.AddWithValue("@User", txtUsername.Text);
//                        cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);
//                        cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtEmployeeID.Text));

//                        int rowsAffected = cmd.ExecuteNonQuery();
//                        if (rowsAffected > 0)
//                        {
//                            MessageBox.Show("Cập nhật thành công!", "Thành công");
//                            LoadEmployeeData();
//                            ClearForm();
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void btnDelete_Click(object sender, EventArgs e)
//        {
//            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text)) return;

//            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này? Hành động này sẽ xóa cả tài khoản đăng nhập.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
//            {
//                using (SqlConnection conn = new SqlConnection(connectionString))
//                {
//                    conn.Open();
//                    SqlTransaction transaction = conn.BeginTransaction();
//                    try
//                    {
//                        int employeeId = Convert.ToInt32(txtEmployeeID.Text);
//                        // Phải xóa ở bảng UserAccounts trước vì có khóa ngoại
//                        string userQuery = "DELETE FROM UserAccounts WHERE EmployeeID = @ID";
//                        using (SqlCommand cmd = new SqlCommand(userQuery, conn, transaction))
//                        {
//                            cmd.Parameters.AddWithValue("@ID", employeeId);
//                            cmd.ExecuteNonQuery();
//                        }

//                        string employeeQuery = "DELETE FROM Employees WHERE EmployeeID = @ID";
//                        using (SqlCommand cmd = new SqlCommand(employeeQuery, conn, transaction))
//                        {
//                            cmd.Parameters.AddWithValue("@ID", employeeId);
//                            cmd.ExecuteNonQuery();
//                        }

//                        transaction.Commit();
//                        MessageBox.Show("Xóa nhân viên thành công.", "Thành công");
//                    }
//                    catch (Exception ex)
//                    {
//                        transaction.Rollback();
//                        MessageBox.Show("Lỗi khi xóa nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                    }
//                    finally
//                    {
//                        LoadEmployeeData();
//                        ClearForm();
//                    }
//                }
//            }
//        }
//        #endregion
//    }
//}
