using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ASMPART1DTB
{
    public partial class FormStatistics : Form
    {
        private readonly string connectionString = "Data Source=LAPTOP-HG0LPH4J\\SQLEXPRESS;Initial Catalog=StoreX_SalesManagement;Integrated Security=True";

        //public string query { get; private set; }
        //public SqlConnection conn { get; private set; }

        public FormStatistics()
        {
            InitializeComponent();
        }

        // Sự kiện này chạy một lần khi form được mở lên
        private void FormStatistics_Load(object sender, EventArgs e)
        {
            // Đặt ngày mặc định: từ đầu tháng đến ngày hiện tại
            dtpStart.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpEnd.Value = DateTime.Now;

            // Tải dữ liệu lần đầu tiên khi form mở
            LoadDashboardData();
        }

        // Sự kiện xảy ra khi người dùng click nút "View report"
        private void btnViewReport_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            // 1. Lấy ngày bắt đầu và kết thúc từ DateTimePicker
            var fromDate = dtpStart.Value.Date;
            // Lấy đến cuối ngày của toDate (23:59:59) để bao gồm tất cả bản ghi trong ngày đó
            var toDate = dtpEnd.Value.Date.AddDays(1).AddTicks(-1);

            try
            {
                // 2. Gọi các hàm con để tải từng phần của dashboard
                LoadSummaryData(fromDate, toDate);
                LoadDailyRevenueChart(fromDate, toDate);
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Error connecting or querying the database: " + sqlEx.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unknown error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm tải các chỉ số tổng quan (Doanh thu, Sản phẩm, Đơn hàng)
        private void LoadSummaryData(DateTime fromDate, DateTime toDate)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Đây là câu lệnh đúng, có đủ dấu phẩy
                string query = @"
            SELECT 
                ISNULL(SUM(ph.Quantity * p.SellingPrice), 0) AS TotalRevenue,
                ISNULL(SUM(ph.Quantity), 0) AS ProductsSold,
                COUNT(DISTINCT ph.CustomerID) AS OrderCount 
            FROM 
                PurchaseHistories AS ph
            JOIN 
                Products AS p ON ph.ProductID = p.ProductID
            WHERE 
                ph.PurchaseDate BETWEEN @fromDate AND @toDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = fromDate;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = toDate;

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            decimal totalRevenue = (decimal)reader["TotalRevenue"];
                            int productsSold = Convert.ToInt32(reader["ProductsSold"]);
                            int orderCount = (int)reader["OrderCount"];

                            // Cập nhật các Label (Đảm bảo tên Label là đúng)
                            lblTotal.Text = totalRevenue.ToString("N0", new CultureInfo("vi-VN"));
                            lblProducts.Text = productsSold.ToString();
                            lblHisto.Text = orderCount.ToString();
                        }
                    }
                }
            }
        }

        //private void LoadSummaryData(DateTime fromDate, DateTime toDate)
        //{
        //    using (var connection = new SqlConnection(connectionString))
        //    {
        //        connection.Open();
        //        using (var command = new SqlCommand())
        //        {
        //            command.Connection = connection;
        //            command.CommandText = @"
        //                SELECT 
        //                    ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue,
        //                    ISNULL(SUM(od.Quantity), 0) AS ProductsSold,
        //                    COUNT(DISTINCT o.OrderID) AS OrderCount
        //                FROM Orders o
        //                LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
        //                WHERE o.OrderDate BETWEEN @fromDate AND @toDate";

        //            command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = fromDate;
        //            command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = toDate;

        //            using (var reader = command.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    decimal totalRevenue = (decimal)reader["TotalRevenue"];
        //                    int productsSold = Convert.ToInt32(reader["ProductsSold"]);
        //                    int orderCount = (int)reader["OrderCount"];

        //                    // Định dạng và hiển thị
        //                    lblTotal.Text = string.Format(new CultureInfo("vi-VN"), "{0:C0}", totalRevenue);
        //                    lblProducts.Text = productsSold.ToString();
        //                    lblOrd.Text = orderCount.ToString();
        //                }
        //            }
        //        }
        //    }
        //}

        private void LoadDailyRevenueChart(DateTime fromDate, DateTime toDate)
        {
            RevenueChart.Series.Clear();
            RevenueChart.Titles.Clear();
            RevenueChart.Titles.Add("Daily Revenue");
            Series series = new Series("Revenue")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };
            series.LabelFormat = "N0";

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
            SELECT 
                CAST(ph.PurchaseDate AS DATE) AS SaleDate,
                SUM(ph.Quantity * p.SellingPrice) AS DailyRevenue
            FROM 
                PurchaseHistories AS ph
            JOIN 
                Products AS p ON ph.ProductID = p.ProductID
            WHERE 
                ph.PurchaseDate BETWEEN @fromDate AND @toDate
            GROUP BY 
                CAST(ph.PurchaseDate AS DATE)
            ORDER BY 
                SaleDate";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = fromDate;
                    command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = toDate;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime saleDate = (DateTime)reader["SaleDate"];
                            decimal dailyRevenue = (decimal)reader["DailyRevenue"];
                            series.Points.AddXY(saleDate.ToString("dd/MM"), dailyRevenue);
                        }
                    }
                }
                RevenueChart.Series.Add(series);
                RevenueChart.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            }
        }
    }

        //private void LoadTopSellingProducts(DateTime fromDate, DateTime toDate)
        //{
        //    DataTable topProducts = new DataTable();
        //    using (var connection = new SqlConnection(connectionString))
        //    {
        //        using (var command = new SqlCommand())
        //        {
        //            command.Connection = connection;
        //            command.CommandText = @"
        //                SELECT TOP 5
        //                    p.ProductName,
        //                    SUM(od.Quantity) AS TotalQuantity
        //                FROM OrderDetails od
        //                JOIN Products p ON od.ProductID = p.ProductID
        //                JOIN Orders o ON od.OrderID = o.OrderID
        //                WHERE o.OrderDate BETWEEN @fromDate AND @toDate
        //                GROUP BY p.ProductName
        //                ORDER BY TotalQuantity DESC";

        //            command.Parameters.Add("@fromDate", SqlDbType.DateTime).Value = fromDate;
        //            command.Parameters.Add("@toDate", SqlDbType.DateTime).Value = toDate;

        //            SqlDataAdapter adapter = new SqlDataAdapter(command);
        //            adapter.Fill(topProducts);
        //        }
        //    }

        //    // Hiển thị lên DataGridView
        //    dgvTopProducts.DataSource = topProducts;

        //    // Cấu hình cho DataGridView
        //    if (dgvTopProducts.Columns.Count > 1)
        //    {
        //        dgvTopProducts.Columns[0].HeaderText = "Tên sản phẩm";
        //        dgvTopProducts.Columns[1].HeaderText = "Số lượng bán";
        //        dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //    }
        //}






        // === CÁC PHƯƠNG THỨC LẤY DỮ LIỆU TỪ CSDL VÀ CẬP NHẬT GIAO DIỆN ===

        // Phương thức 1: Tải các chỉ số chính (KPI)
        //private void LoadKpiData(DateTime startDate, DateTime endDate)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            conn.Open();
        //            string query = @"
        //    SELECT 
        //        ISNULL(SUM(sd.Quantity * sd.Price), 0) AS TotalRevenue,
        //        ISNULL(SUM(sd.Quantity), 0) AS ProductsSold,
        //        COUNT(DISTINCT s.SaleID) AS TotalOrders
        //    FROM Sales s
        //    JOIN SaleDetails sd ON s.SaleID = sd.SaleID
        //    WHERE s.SaleDate BETWEEN @StartDate AND @EndDate";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@StartDate", startDate);
        //                cmd.Parameters.AddWithValue("@EndDate", endDate);

        //                using (SqlDataReader reader = cmd.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        lblTotal.Text = Convert.ToDecimal(reader["TotalRevenue"])
        //                            .ToString("N0", new CultureInfo("vi-VN")) + " VNĐ";
        //                        lblProducts.Text = reader["ProductsSold"].ToString();
        //                        lblOrd.Text = reader["TotalOrders"].ToString();
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error loading KPI data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        // Phương thức 2: Tải dữ liệu và vẽ biểu đồ doanh thu theo ngày
        //private void LoadRevenueChart(DateTime startDate, DateTime endDate)
        //{
        //    RevenueChart.Series.Clear();
        //    RevenueChart.Titles.Clear();
        //    RevenueChart.Legends.Clear();

        //    RevenueChart.Titles.Add("Daily Revenue");

        //    Series series = new Series("Revenue")
        //    {
        //        ChartType = SeriesChartType.Column,
        //        IsValueShownAsLabel = true,
        //        Font = new Font("Arial", 9, FontStyle.Bold),
        //        LabelForeColor = Color.DarkBlue
        //    };
        //    series.LabelFormat = "N0";

        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            conn.Open();
        //            string query = @"
        //        SELECT 
        //            CAST(s.SaleDate AS DATE) AS SaleDay,
        //            SUM(sd.Quantity * sd.Price) AS DailyRevenue
        //        FROM Sales s
        //        JOIN SaleDetails sd ON s.SaleID = sd.SaleID
        //        WHERE s.SaleDate BETWEEN @StartDate AND @EndDate
        //        GROUP BY CAST(s.SaleDate AS DATE)
        //        ORDER BY SaleDay";

        //            using (SqlCommand cmd = new SqlCommand(query, conn))
        //            {
        //                cmd.Parameters.AddWithValue("@StartDate", startDate);
        //                cmd.Parameters.AddWithValue("@EndDate", endDate);

        //                using (SqlDataReader reader = cmd.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        DateTime date = (DateTime)reader["SaleDay"];
        //                        decimal revenue = (decimal)reader["DailyRevenue"];
        //                        series.Points.AddXY(date.ToString("dd/MM"), revenue);
        //                    }
        //                }
        //            }
        //        }

        //        RevenueChart.Series.Add(series);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error loading revenue chart: " + ex.Message);
        //    }
        //}

        // Phương thức 3: Tải dữ liệu cho Top 5 sản phẩm bán chạy
        //private void LoadTopProducts(DateTime startDate, DateTime endDate)
        //{
        //    string query = @"SELECT TOP 5 
        //                 p.ProductName,
        //                 SUM(sd.Quantity) AS TotalSold
        //             FROM SaleDetails sd
        //             JOIN Sales s ON sd.SaleID = s.SaleID
        //             JOIN Products p ON sd.ProductID = p.ProductID
        //             WHERE s.SaleDate BETWEEN @StartDate AND @EndDate
        //             GROUP BY p.ProductName
        //             ORDER BY TotalSold DESC";

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        using (SqlCommand cmd = new SqlCommand(query, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@StartDate", startDate);
        //            cmd.Parameters.AddWithValue("@EndDate", endDate);

        //            conn.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                RevenueChart.Series[0].Points.Clear();
        //                while (reader.Read())
        //                {
        //                    string productName = reader["ProductName"].ToString();
        //                    int totalSold = Convert.ToInt32(reader["TotalSold"]);
        //                    RevenueChart.Series[0].Points.AddXY(productName, totalSold);
        //                }
        //            }
        //        }
        //    }
        }
    //}
//}
