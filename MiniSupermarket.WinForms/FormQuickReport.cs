using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        private bool _isShowingDailyOrders = true;

        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object sender, EventArgs e)
        {
            // Bảo vệ phân quyền lớp thứ 2 ngay khi khởi tạo Form Báo cáo
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            await RunReportForDateAsync(dtpReportDate.Value);
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            await RunReportForDateAsync(dtpReportDate.Value);
        }

        private async void btnSampleDate_Click(object sender, EventArgs e)
        {
            dtpReportDate.Value = new DateTime(2026, 10, 1);
            await RunReportForDateAsync(dtpReportDate.Value);
        }

        // Gọi Stored Procedure sp_GetRevenueByCashier qua GET /api/reports/revenue-by-cashier (Buổi 5 - Tiết 3)
        private async void btnCashierSp_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync("reports/revenue-by-cashier");
                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Không thể chạy Stored Procedure sp_GetRevenueByCashier!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                decimal grandTotal = doc.RootElement.TryGetProperty("grandTotalRevenue", out var gtProp) ? gtProp.GetDecimal() : 0m;
                int totalCashiers = doc.RootElement.TryGetProperty("totalCashiers", out var tcProp) ? tcProp.GetInt32() : 0;

                var list = new List<CashierSpRowDto>();
                if (doc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in dataArr.EnumerateArray())
                    {
                        list.Add(new CashierSpRowDto
                        {
                            CashierUsername = item.GetProperty("cashierUsername").GetString() ?? string.Empty,
                            TotalOrders = item.GetProperty("totalOrders").GetInt32(),
                            TotalRevenue = item.GetProperty("totalRevenue").GetDecimal(),
                            TotalPointsAwarded = item.GetProperty("totalPointsAwarded").GetInt32()
                        });
                    }
                }

                _isShowingDailyOrders = false;
                lblGridHeader.Text = "THỐNG KÊ DOANH THU THEO THU NGÂN (STORED PROCEDURE: sp_GetRevenueByCashier)";
                lblTotalOrders.Text = $"{list.Sum(x => x.TotalOrders)} đơn";
                lblTotalRevenue.Text = $"{grandTotal:N0} đ";
                lblBestSeller.Text = list.Count > 0 ? $"Top TN: {list[0].CashierUsername} ({totalCashiers} ca)" : "Chưa có dữ liệu";

                dgvOrders.DataSource = list;
                if (dgvOrders.Columns["CashierUsername"] is DataGridViewColumn c1) c1.HeaderText = "Tài khoản Thu ngân";
                if (dgvOrders.Columns["TotalOrders"] is DataGridViewColumn c2) c2.HeaderText = "Tổng số hóa đơn";
                if (dgvOrders.Columns["TotalRevenue"] is DataGridViewColumn c3) { c3.HeaderText = "Tổng doanh thu (VNĐ)"; c3.DefaultCellStyle.Format = "N0"; }
                if (dgvOrders.Columns["TotalPointsAwarded"] is DataGridViewColumn c4) c4.HeaderText = "Tổng điểm thưởng đã cấp";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gọi Stored Procedure sp_GetTop5SellingProducts qua GET /api/reports/top5-selling-products (Bài mở rộng 3.2)
        private async void btnTop5Sp_Click(object sender, EventArgs e)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync("reports/top5-selling-products");
                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Không thể chạy sp_GetTop5SellingProducts!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var list = new List<TopProductSpRowDto>();
                if (doc.RootElement.TryGetProperty("data", out var dataArr) && dataArr.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in dataArr.EnumerateArray())
                    {
                        list.Add(new TopProductSpRowDto
                        {
                            ProductId = item.GetProperty("productId").GetInt32(),
                            Barcode = item.GetProperty("barcode").GetString() ?? string.Empty,
                            ProductName = item.GetProperty("productName").GetString() ?? string.Empty,
                            TotalQuantitySold = item.GetProperty("totalQuantitySold").GetInt32(),
                            TotalRevenue = item.GetProperty("totalRevenue").GetDecimal()
                        });
                    }
                }

                _isShowingDailyOrders = false;
                lblGridHeader.Text = "TOP 5 SẢN PHẨM BÁN CHẠY NHẤT (STORED PROCEDURE: sp_GetTop5SellingProducts)";
                if (list.Count > 0)
                {
                    lblBestSeller.Text = $"{list[0].ProductName} ({list[0].TotalQuantitySold} SP)";
                }

                dgvOrders.DataSource = list;
                if (dgvOrders.Columns["ProductId"] is DataGridViewColumn c1) { c1.HeaderText = "Mã SP"; c1.FillWeight = 10; }
                if (dgvOrders.Columns["Barcode"] is DataGridViewColumn c2) { c2.HeaderText = "Mã vạch"; c2.FillWeight = 18; }
                if (dgvOrders.Columns["ProductName"] is DataGridViewColumn c3) { c3.HeaderText = "Tên sản phẩm"; c3.FillWeight = 38; }
                if (dgvOrders.Columns["TotalQuantitySold"] is DataGridViewColumn c4) { c4.HeaderText = "Tổng SL đã bán"; c4.FillWeight = 16; }
                if (dgvOrders.Columns["TotalRevenue"] is DataGridViewColumn c5) { c5.HeaderText = "Doanh thu (VNĐ)"; c5.FillWeight = 18; c5.DefaultCellStyle.Format = "N0"; }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gọi DELETE /api/checkout/cancel/{orderId} hủy đơn & hoàn trả tồn kho bằng SqlTransaction (Bài mở rộng Tiết 5)
        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (!_isShowingDailyOrders || dgvOrders.CurrentRow == null || dgvOrders.Columns["OrderId"] == null)
            {
                MessageBox.Show("Vui lòng bấm 'Theo ngày' (hoặc 'Ngày mẫu 01/10') và chọn 1 dòng hóa đơn cần hủy!",
                    "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value ?? 0);
            string orderCode = dgvOrders.CurrentRow.Cells["OrderCode"]?.Value?.ToString() ?? ("#" + orderId);
            if (orderId <= 0) return;

            var confirm = MessageBox.Show(
                $"Xác nhận hủy hóa đơn {orderCode} (ID = {orderId})?\nHệ thống sẽ dùng SqlTransaction cộng hoàn trả lại toàn bộ tồn kho và trừ lại điểm thưởng!",
                "Xác nhận Hủy đơn & Hoàn kho (ACID)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var response = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{orderId}");
                    if (response.IsSuccessStatusCode)
                    {
                        string msg = await ApiClientService.ReadApiErrorMessageAsync(response, $"Đã hủy hóa đơn #{orderId} và hoàn kho thành công!");
                        MessageBox.Show(msg, "Hoàn tất SqlTransaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await RunReportForDateAsync(dtpReportDate.Value);
                    }
                    else
                    {
                        string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Hủy hóa đơn thất bại!");
                        MessageBox.Show(err, "Rollback an toàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task RunReportForDateAsync(DateTime selectedDate)
        {
            try
            {
                string dateParam = selectedDate.ToString("yyyy-MM-dd");
                var response = await ApiClientService.Client.GetAsync($"orders/quick-report?date={dateParam}");

                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Không thể tải báo cáo doanh thu!");
                    MessageBox.Show(err, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var report = await response.Content.ReadFromJsonAsync<QuickReportResponseDto>();
                if (report != null)
                {
                    _isShowingDailyOrders = true;
                    lblGridHeader.Text = $"DANH SÁCH HÓA ĐƠN PHÁT SINH NGÀY {selectedDate:dd/MM/yyyy} (Chọn dòng để Hủy đơn & Hoàn kho)";
                    lblTotalOrders.Text = $"{report.TotalOrders} đơn";
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvOrders.DataSource = report.Orders;
                    FormatOrdersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns["OrderId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = "ID";
                colId.FillWeight = 8;
            }
            if (dgvOrders.Columns["OrderCode"] is DataGridViewColumn colCode)
            {
                colCode.HeaderText = "Mã hóa đơn";
                colCode.FillWeight = 22;
            }
            if (dgvOrders.Columns["CreatedDate"] is DataGridViewColumn colDate)
            {
                colDate.HeaderText = "Thời gian lập";
                colDate.FillWeight = 20;
                colDate.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvOrders.Columns["CashierUsername"] is DataGridViewColumn colCashier)
            {
                colCashier.HeaderText = "Thu ngân";
                colCashier.FillWeight = 14;
            }
            if (dgvOrders.Columns["CustomerName"] is DataGridViewColumn colCust)
            {
                colCust.HeaderText = "Khách hàng";
                colCust.FillWeight = 20;
            }
            if (dgvOrders.Columns["TotalItems"] is DataGridViewColumn colItems)
            {
                colItems.HeaderText = "Số món";
                colItems.FillWeight = 10;
            }
            if (dgvOrders.Columns["FinalAmount"] is DataGridViewColumn colAmount)
            {
                colAmount.HeaderText = "Tổng tiền (đ)";
                colAmount.FillWeight = 16;
                colAmount.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["RewardPoints"] is DataGridViewColumn colPts)
            {
                colPts.HeaderText = "Điểm +";
                colPts.FillWeight = 10;
            }
        }
    }

    public class QuickReportResponseDto
    {
        public string ReportDate { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<OrderSummaryItemDto> Orders { get; set; } = new();
    }

    public class OrderSummaryItemDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class CashierSpRowDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class TopProductSpRowDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
