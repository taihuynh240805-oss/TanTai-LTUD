using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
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

            // Đặt mặc định vào ngày có dữ liệu hóa đơn mẫu (01/10/2026) nếu hôm nay chưa bán đơn mới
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
}
