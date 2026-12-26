using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private int _selectedOrderId = 0;
        private string _selectedOrderCode = string.Empty;

        public FormOrderManagement()
        {
            InitializeComponent();
        }

        private async void FormOrderManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền RBAC: Admin toàn quyền (Xem + Hủy hóa đơn hoàn kho), Cashier chỉ được Xem & Tra cứu hóa đơn
            if (SessionManager.CurrentRole != "Admin")
            {
                btnCancelOrder.Enabled = false;
                btnCancelOrder.BackColor = Color.FromArgb(158, 158, 158);
                btnCancelOrder.Text = "Hủy HĐ (Chỉ Admin)";
            }

            dtpFromDate.Value = new DateTime(2026, 10, 1);
            dtpToDate.Value = DateTime.Today > new DateTime(2026, 10, 15) ? DateTime.Today : new DateTime(2026, 10, 15);
            ToggleDatePickers();

            await LoadOrdersAsync();
        }

        private void chkDateFilter_CheckedChanged(object sender, EventArgs e)
        {
            ToggleDatePickers();
        }

        private void ToggleDatePickers()
        {
            dtpFromDate.Enabled = chkDateFilter.Checked;
            dtpToDate.Enabled = chkDateFilter.Checked;
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadOrdersAsync();
            }
        }

        private async void btnReload_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            chkDateFilter.Checked = false;
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                var queryParts = new List<string>();
                string kw = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(kw))
                {
                    queryParts.Add($"keyword={Uri.EscapeDataString(kw)}");
                }

                if (chkDateFilter.Checked)
                {
                    if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
                    {
                        MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    queryParts.Add($"fromDate={dtpFromDate.Value:yyyy-MM-dd}");
                    queryParts.Add($"toDate={dtpToDate.Value:yyyy-MM-dd}");
                }

                string url = queryParts.Count > 0 ? "orders?" + string.Join("&", queryParts) : "orders";
                var response = await ApiClientService.Client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Không thể tải danh sách hóa đơn!");
                    MessageBox.Show(err, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var orders = await response.Content.ReadFromJsonAsync<List<OrderListRowDto>>() ?? new List<OrderListRowDto>();
                dgvOrders.DataSource = orders;
                FormatOrdersGrid();

                decimal sumRevenue = orders.Sum(x => x.FinalAmount);
                lblSummaryStats.Text = $"Tổng cộng: {orders.Count} hóa đơn  |  Tổng giá trị: {sumRevenue:N0} đ";

                if (orders.Count > 0)
                {
                    dgvOrders.ClearSelection();
                    dgvOrders.Rows[0].Selected = true;
                    await LoadOrderDetailsAsync(orders[0].OrderId);
                }
                else
                {
                    _selectedOrderId = 0;
                    _selectedOrderCode = string.Empty;
                    lblSelectedOrderInfo.Text = "Chưa có hóa đơn nào khớp điều kiện lọc.";
                    dgvOrderDetails.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvOrders.Rows[e.RowIndex].DataBoundItem is OrderListRowDto row)
            {
                await LoadOrderDetailsAsync(row.OrderId);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"orders/{orderId}");
                if (!response.IsSuccessStatusCode)
                {
                    return;
                }

                var detailObj = await response.Content.ReadFromJsonAsync<OrderFullDetailDto>();
                if (detailObj == null) return;

                _selectedOrderId = detailObj.OrderId;
                _selectedOrderCode = detailObj.OrderCode;

                string phoneDisplay = string.IsNullOrWhiteSpace(detailObj.CustomerPhone) ? "" : $" ({detailObj.CustomerPhone})";
                lblSelectedOrderInfo.Text =
                    $"CHI TIẾT HÓA ĐƠN: {detailObj.OrderCode} (ID #{detailObj.OrderId})   |   " +
                    $"Ngày lập: {detailObj.CreatedDate:dd/MM/yyyy HH:mm}   |   " +
                    $"Thu ngân: {detailObj.CashierUsername}   |   " +
                    $"Khách: {detailObj.CustomerName}{phoneDisplay}   |   " +
                    $"Tổng tiền: {detailObj.FinalAmount:N0} đ (+{detailObj.RewardPoints} điểm)";

                dgvOrderDetails.DataSource = detailObj.Details;
                FormatOrderDetailsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chi tiết mặt hàng của hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Gọi DELETE /api/checkout/cancel/{orderId} (SqlTransaction ACID: Hoàn trả tồn kho Products + Trừ điểm thưởng Customers + Xóa HĐ)
        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Quản trị viên (Admin) mới được phép hủy hóa đơn đã xuất!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (_selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trên bảng danh sách để hủy!", "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn HỦY HÓA ĐƠN {_selectedOrderCode} (ID = {_selectedOrderId})?\n\n" +
                "Hệ thống sẽ thực thi SqlTransaction (chuẩn ACID):\n" +
                "1. Cộng hoàn trả toàn bộ số lượng sản phẩm về kho (Products).\n" +
                "2. Khấu trừ lại số điểm thưởng đã cộng cho khách hàng (Customers).\n" +
                "3. Xóa chi tiết hóa đơn (OrderDetails) và hóa đơn gốc (Orders).",
                "Xác nhận Hủy hóa đơn & Hoàn kho (ACID)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{_selectedOrderId}");
                if (response.IsSuccessStatusCode)
                {
                    string msg = await ApiClientService.ReadApiErrorMessageAsync(response,
                        $"Đã hủy thành công hóa đơn {_selectedOrderCode} và hoàn trả tồn kho!");
                    MessageBox.Show(msg, "Hoàn tất SqlTransaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Hủy hóa đơn thất bại!");
                    MessageBox.Show(err, "Đã Rollback an toàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatOrdersGrid()
        {
            if (dgvOrders.Columns["CustomerId"] is DataGridViewColumn colCustId) colCustId.Visible = false;

            if (dgvOrders.Columns["OrderId"] is DataGridViewColumn colId) { colId.HeaderText = "ID"; colId.FillWeight = 7; }
            if (dgvOrders.Columns["OrderCode"] is DataGridViewColumn colCode) { colCode.HeaderText = "Mã hóa đơn"; colCode.FillWeight = 20; }
            if (dgvOrders.Columns["CreatedDate"] is DataGridViewColumn colDate)
            {
                colDate.HeaderText = "Ngày giờ lập";
                colDate.FillWeight = 17;
                colDate.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvOrders.Columns["CashierUsername"] is DataGridViewColumn colCashier) { colCashier.HeaderText = "Thu ngân"; colCashier.FillWeight = 12; }
            if (dgvOrders.Columns["CustomerName"] is DataGridViewColumn colCust) { colCust.HeaderText = "Khách hàng"; colCust.FillWeight = 19; }
            if (dgvOrders.Columns["CustomerPhone"] is DataGridViewColumn colPhone) { colPhone.HeaderText = "SĐT Khách"; colPhone.FillWeight = 13; }
            if (dgvOrders.Columns["TotalItems"] is DataGridViewColumn colItems) { colItems.HeaderText = "Số món"; colItems.FillWeight = 8; }
            if (dgvOrders.Columns["FinalAmount"] is DataGridViewColumn colAmt)
            {
                colAmt.HeaderText = "Tổng tiền (đ)";
                colAmt.FillWeight = 15;
                colAmt.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrders.Columns["RewardPoints"] is DataGridViewColumn colPts) { colPts.HeaderText = "Điểm +"; colPts.FillWeight = 8; }
        }

        private void FormatOrderDetailsGrid()
        {
            if (dgvOrderDetails.Columns["OrderDetailId"] is DataGridViewColumn colOdId) colOdId.Visible = false;

            if (dgvOrderDetails.Columns["ProductId"] is DataGridViewColumn c1) { c1.HeaderText = "Mã SP"; c1.FillWeight = 9; }
            if (dgvOrderDetails.Columns["Barcode"] is DataGridViewColumn c2) { c2.HeaderText = "Mã vạch (Barcode)"; c2.FillWeight = 18; }
            if (dgvOrderDetails.Columns["ProductName"] is DataGridViewColumn c3) { c3.HeaderText = "Tên mặt hàng"; c3.FillWeight = 34; }
            if (dgvOrderDetails.Columns["CurrentStock"] is DataGridViewColumn c4) { c4.HeaderText = "Tồn kho hiện tại"; c4.FillWeight = 12; }
            if (dgvOrderDetails.Columns["Quantity"] is DataGridViewColumn c5) { c5.HeaderText = "SL mua"; c5.FillWeight = 10; }
            if (dgvOrderDetails.Columns["UnitPrice"] is DataGridViewColumn c6)
            {
                c6.HeaderText = "Đơn giá (đ)";
                c6.FillWeight = 14;
                c6.DefaultCellStyle.Format = "N0";
            }
            if (dgvOrderDetails.Columns["LineTotal"] is DataGridViewColumn c7)
            {
                c7.HeaderText = "Thành tiền (đ)";
                c7.FillWeight = 16;
                c7.DefaultCellStyle.Format = "N0";
            }
        }
    }

    public class OrderListRowDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class OrderFullDetailDto : OrderListRowDto
    {
        public List<OrderDetailLineDto> Details { get; set; } = new();
    }

    public class OrderDetailLineDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
