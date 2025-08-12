using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASMPART1DTB
{
    public partial class FormLogin : Form
    {
        public static string LoggedInRole = ""; // Lưu role toàn cục
        private readonly string connectionString;
        SqlConnection conn;
        private bool loginSuccess;

        public FormLogin()
        {
            InitializeComponent();
            conn = new SqlConnection("Data Source = LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True");
        }

        // Đây là hàm xử lý sự kiện click của nút Login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connectionString = "Data Source=LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";

            try
            {
                // Dùng 'using' để đảm bảo kết nối luôn được tạo và đóng đúng cách
                // LỖI CỦA BẠN ĐƯỢC SỬA TẠI DÒNG NÀY:
                // Chúng ta truyền connectionString vào ngay khi tạo đối tượng SqlConnection
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM UserAccounts WHERE Username = @username AND Password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // Đăng nhập thành công
                            MessageBox.Show("Login successful!" , "Thông báo");
                            this.Hide();
                            ProductManagement1 productForm = new ProductManagement1();
                            productForm.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            // Đăng nhập thất bại
                            MessageBox.Show("Incorrect username or password.");
                            txtPassword.Clear();
                            txtUsername.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Khối catch sẽ bắt lỗi và hiển thị thông báo thân thiện, giúp chương trình không bị sập
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
    }
}

    

