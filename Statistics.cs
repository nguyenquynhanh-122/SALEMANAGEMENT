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
using System.Windows.Forms.DataVisualization.Charting;


namespace ASMPART1DTB
{
    public partial class Form6 : Form
    {
        private readonly string connectionString;
        public Form6(string connString)
        {
            InitializeComponent();
            this.connectionString = connString;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Thiết lập khoảng thời gian mặc định là từ đầu tháng đến ngày hiện tại
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEnDate.Value = DateTime.Now;

            // Tự động tải báo cáo lần đầu tiên khi form được mở
            btnLoadReport_Click(sender, e);
        }

        // Sự kiện Click cho nút "Xem báo cáo"
        private void btnLoadReport_Click(object sender, EventArgs e)
        {
            // Lấy ngày bắt đầu và ngày kết thúc từ các control DateTimePicker
            DateTime startDate = dtpStartDate.Value.Date;
            // Lấy đến cuối ngày kết thúc (23:59:59) để bao gồm tất cả giao dịch trong ngày đó
            DateTime endDate = dtpEnDate.Value.Date.AddDays(1).AddTicks(-1);

            // Gọi các phương thức con để tải từng phần của dashboard
            LoadKpiData(startDate, endDate);
            LoadRevenueChart(startDate, endDate);
            LoadTopProducts(startDate, endDate);
        }

        private void LoadKpiData(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                          ISNULL(SUM(ph.Quantity * p.SellingPrice), 0) AS TotalRevenue,
                          ISNULL(SUM(ph.Quantity), 0) AS TotalProductsSold,
                          COUNT(DISTINCT ph.HistoryID) AS TotalOrders
                        FROM PurchaseHistories ph
                        JOIN Products p ON ph.ProductID = p.ProductID
                        WHERE ph.PurchaseDate BETWEEN @StartDate AND @EndDate";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) ;
                            {
                                lblTotalRevenue.Text = Convert.ToDecimal(reader["TotalRevenue"]).ToString("N0") + " VNĐ";
                                lblTotalProductsSold.Text = reader["TotalProductsSold"].ToString();
                                lblTotalOrders.Text = reader["TotalOrders"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("error loading KPI indicators: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadRevenueChart(DateTime startDate, DateTime endDate)
        {
            // Bước 1: Dọn dẹp biểu đồ cũ
            chartRevenue.Series.Clear();
            chartRevenue.Titles.Clear();
            chartRevenue.Titles.Add("Daily Revenue");

            // Bước 2: Tạo một chuỗi dữ liệu (Series) mới
            Series series = new Series("Revenue")
            {
                ChartType = SeriesChartType.Column, // Vẽ biểu đồ dạng cột
                IsValueShownAsLabel = true // Hiển thị giá trị trên đỉnh mỗi cột cho dễ nhìn
            };
            series.LabelFormat = "N0"; // Định dạng số hiển thị trên cột

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Câu lệnh này nhóm các giao dịch theo từng ngày và tính tổng doanh thu của ngày 

                    string query = @"
                        SELECT 
                            CAST(ph.PurchaseDate AS DATE) AS SaleDate,
                            SUM(ph.Quantity * p.SellingPrice) AS DailyRevenue
                        FROM PurchaseHistories ph
                        JOIN Products p ON ph.ProductID = p.ProductID
                        WHERE ph.PurchaseDate BETWEEN @StartDate AND @EndDate
                        GROUP BY CAST(ph.PurchaseDate AS DATE)
                        ORDER BY SaleDate";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@EndDate", endDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Bước 3: "Bơm" dữ liệu vào Series
                            while (reader.Read())
                            {
                                DateTime date = (DateTime)reader["SaleDate"];
                                decimal revenue = (decimal)reader["DailyRevenue"];
                                // Thêm một điểm dữ liệu vào biểu đồ: Trục X là ngày, Trục Y là doanh thu

                                series.Points.AddXY(date.ToString("dd/MM"), revenue);
                            }
                        }
                    }
                }
                // Bước 4: Thêm Series đã có dữ liệu vào biểu đồ để vẽ
                chartRevenue.Series.Add(series);
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error loading revenue chart: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
            
        }

        // Phương thức 3: Tải dữ liệu cho Top 5 sản phẩm bán chạy
        private void LoadTopProducts(DateTime startDate, DateTime endDate)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Câu lệnh này đếm số lượng bán của mỗi sản phẩm, sắp xếp giảm dần và chỉ lấy 5 hàng đầu tiên
                    string query = @"
                        SELECT TOP 5
                            p.ProductName,
                            SUM(ph.Quantity) AS TotalQuantitySold
                        FROM PurchaseHistories ph
                        JOIN Products p ON ph.ProductID = p.ProductID
                        WHERE ph.PurchaseDate BETWEEN @StartDate AND @EndDate
                        GROUP BY p.ProductName
                        ORDER BY TotalQuantitySold DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                        adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);

                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTopProducts.DataSource = dt;

                        // Tùy chỉnh lại tiêu đề cột trên DataGridView cho dễ đọc
                        if (dgvTopProducts.Columns.Count > 0)
                        {
                            dgvTopProducts.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                            dgvTopProducts.Columns["TotalQuantitySold"].HeaderText = "Đã bán";
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading best selling product list: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
