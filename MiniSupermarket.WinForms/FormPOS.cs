using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private int _selectedCustomerId = 15; // Mặc định khách vãng lai (CustomerId = 15 theo chuẩn Buổi 5 - Tiết 5)

        public FormPOS()
        {
            InitializeComponent();
            KeyPreview = true;
            SetupCartGrid();
        }

        private void FormPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.SuppressKeyPress = true;
                btnCheckout.PerformClick();
            }
        }

        private void SetupCartGrid()
        {
            dgvCart.ReadOnly = false;
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 75, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã vạch", Width = 125, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "SL (Sửa được)",
                Width = 95,
                ReadOnly = false,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(254, 249, 195) }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalPrice",
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 125,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        }

        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _cart.Count && dgvCart.Columns[e.ColumnIndex].Name == "Quantity")
            {
                var cellVal = dgvCart.Rows[e.RowIndex].Cells["Quantity"].Value?.ToString();
                if (int.TryParse(cellVal, out int newQty) && newQty > 0)
                {
                    _cart[e.RowIndex].Quantity = newQty;
                }
                BeginInvoke(new Action(UpdateCartDisplay));
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter) -> Gọi API ADO.NET SqlDataReader siêu tốc (Tiết 2 - Buổi 5)
        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnAddBarcode_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                // Kết nối trực tiếp vào AdoProductController (GET /api/ado-products/barcode/{barcode}) dùng SqlDataReader
                var response = await ApiClientService.Client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch '{barcode}'!\n(Gợi ý mã mẫu: 893456789001 -> 893456789020)",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        Barcode = product.Barcode,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }

                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFindCustomer_Click(object sender, EventArgs e)
        {
            await LookupCustomerByPhoneAsync();
        }

        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerByPhoneAsync();
            }
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                _selectedCustomerId = 15;
                lblCustomerName.Text = "Khách vãng lai (CustomerId = 15)";
                lblCustomerName.ForeColor = Color.FromArgb(71, 85, 105);
                return;
            }

            try
            {
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var matched = customers?.FirstOrDefault(c => c.PhoneNumber == phone) ?? customers?.FirstOrDefault();

                if (matched != null)
                {
                    _selectedCustomerId = matched.CustomerId;
                    txtCustomerPhone.Text = matched.PhoneNumber;
                    lblCustomerName.Text = $"#{matched.CustomerId} - {matched.CustomerName} | {matched.MembershipRank} ({matched.RewardPoints} đ)";
                    lblCustomerName.ForeColor = Color.FromArgb(21, 128, 61);
                }
                else
                {
                    _selectedCustomerId = 15;
                    lblCustomerName.Text = "Chưa có thẻ TV (Tính Khách vãng lai #15)";
                    lblCustomerName.ForeColor = Color.FromArgb(180, 83, 9);
                }
            }
            catch
            {
                _selectedCustomerId = 15;
                lblCustomerName.Text = "Không tra cứu được khách hàng";
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            decimal total = _cart.Sum(x => x.TotalPrice);
            int totalQty = _cart.Sum(x => x.Quantity);
            lblTotalAmount.Text = $"{total:N0} đ";
            lblItemCount.Text = $"Tổng số món: {totalQty} sản phẩm";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            string rawCash = txtCashReceived.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(rawCash, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.FromArgb(21, 128, 61) : Color.FromArgb(198, 40, 40);
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.FromArgb(30, 41, 59);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận hủy giỏ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cart.Clear();
                UpdateCartDisplay();
                txtCashReceived.Clear();
                txtBarcode.Focus();
            }
        }

        // Gọi POST /api/checkout (CheckoutController - SqlTransaction chuẩn ACID của Buổi 5 Tiết 5)
        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var checkoutPayload = new
                {
                    CashierUsername = string.IsNullOrWhiteSpace(SessionManager.CurrentUsername) ? "cashier01" : SessionManager.CurrentUsername,
                    CustomerId = _selectedCustomerId,
                    Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("checkout", checkoutPayload);
                if (response.IsSuccessStatusCode)
                {
                    string orderInfo = "Thanh toán hóa đơn POS thành công (SqlTransaction Commit)!";
                    try
                    {
                        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                        string code = doc.RootElement.TryGetProperty("orderCode", out var cProp) ? cProp.GetString() ?? "" : "";
                        int id = doc.RootElement.TryGetProperty("orderId", out var idProp) ? idProp.GetInt32() : 0;
                        int pts = doc.RootElement.TryGetProperty("rewardPointsAdded", out var pProp) ? pProp.GetInt32() : 0;
                        orderInfo = $"Thanh toán POS thành công (ACID Commit)!\n" +
                                    $"- Mã hóa đơn: #{id} ({code})\n" +
                                    $"- Tổng tiền: {_cart.Sum(x => x.TotalPrice):N0} đ\n" +
                                    $"- Điểm thưởng cộng khách: +{pts} điểm";
                    }
                    catch { }

                    MessageBox.Show(orderInfo, "Thanh toán POS Hồng Phát", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    _selectedCustomerId = 15;
                    lblCustomerName.Text = "Khách vãng lai (CustomerId = 15)";
                    lblCustomerName.ForeColor = Color.FromArgb(71, 85, 105);
                    txtBarcode.Focus();
                }
                else
                {
                    // Hiển thị trực tiếp thông báo Rollback an toàn từ SqlTransaction khi vượt quá tồn kho
                    string err = await ApiClientService.ReadApiErrorMessageAsync(response, "Thanh toán thất bại và đã Rollback!");
                    MessageBox.Show(err, "SqlTransaction Rollback (ACID)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
