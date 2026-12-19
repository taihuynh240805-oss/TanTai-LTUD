using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private bool _isFilterReady = false;

        public FormProductManagement()
        {
            InitializeComponent();
        }

        private async void FormProductManagement_Load(object sender, EventArgs e)
        {
            // Phân quyền giao diện: Admin toàn quyền; Thủ kho không được Xóa SP; Thu ngân chỉ được Xem & Tra cứu tồn kho
            if (SessionManager.CurrentRole == "Cashier")
            {
                btnAdd.Enabled = false;
                btnAdd.BackColor = Color.FromArgb(158, 158, 158);
                btnUpdate.Enabled = false;
                btnUpdate.BackColor = Color.FromArgb(158, 158, 158);
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(158, 158, 158);

                txtBarcode.ReadOnly = true;
                txtProductName.ReadOnly = true;
                nudPrice.Enabled = false;
                nudStock.Enabled = false;
                cboCategory.Enabled = false;
            }
            else if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(158, 158, 158);
            }

            await LoadCategoriesToComboAsync();
            _isFilterReady = true;
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

                // ComboBox nhập liệu chi tiết bên phải
                cboCategory.DataSource = categories.ToList();
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                // ComboBox lọc danh mục trên thanh tìm kiếm
                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);

                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                int filterCatId = 0;
                if (cboFilterCategory.SelectedValue is int selectedCat)
                {
                    filterCatId = selectedCat;
                }

                string keyword = txtSearchBarcode.Text.Trim();
                string url = $"products?categoryId={filterCatId}&keyword={Uri.EscapeDataString(keyword)}";

                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(url);
                dgvProducts.DataSource = products;
                FormatProductGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatProductGrid()
        {
            if (dgvProducts.Columns["ProductId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = "Mã SP";
                colId.FillWeight = 9;
            }
            if (dgvProducts.Columns["Barcode"] is DataGridViewColumn colCode)
            {
                colCode.HeaderText = "Mã vạch";
                colCode.FillWeight = 16;
            }
            if (dgvProducts.Columns["ProductName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = "Tên sản phẩm";
                colName.FillWeight = 30;
            }
            if (dgvProducts.Columns["Price"] is DataGridViewColumn colPrice)
            {
                colPrice.HeaderText = "Đơn giá (đ)";
                colPrice.FillWeight = 14;
                colPrice.DefaultCellStyle.Format = "N0";
            }
            if (dgvProducts.Columns["StockQuantity"] is DataGridViewColumn colStock)
            {
                colStock.HeaderText = "Tồn kho";
                colStock.FillWeight = 10;
            }
            if (dgvProducts.Columns["CategoryName"] is DataGridViewColumn colCatName)
            {
                colCatName.HeaderText = "Nhóm hàng";
                colCatName.FillWeight = 21;
            }
            if (dgvProducts.Columns["CategoryId"] is DataGridViewColumn colCatId)
            {
                colCatId.Visible = false;
            }
            if (dgvProducts.Columns["IsLowStock"] is DataGridViewColumn colLow)
            {
                colLow.HeaderText = "Sắp hết (<=20)";
                colLow.FillWeight = 11;
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProducts.Rows[e.RowIndex];
                txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;

                decimal price = Convert.ToDecimal(row.Cells["Price"].Value ?? 0);
                nudPrice.Value = Math.Clamp(price, nudPrice.Minimum, nudPrice.Maximum);

                int stock = Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0);
                nudStock.Value = Math.Clamp(stock, (int)nudStock.Minimum, (int)nudStock.Maximum);

                if (row.Cells["CategoryId"].Value != null)
                {
                    cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
                }
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async void cboFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isFilterReady)
            {
                await LoadProductsAsync();
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0)
            {
                cboFilterCategory.SelectedIndex = 0;
            }
            await LoadProductsAsync();
            ClearInputs();
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newProd = new
                {
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = (int)cboCategory.SelectedValue
                };

                var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới sản phẩm vào kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Thêm sản phẩm thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật trên bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategory.SelectedValue == null) return;

            try
            {
                int id = int.Parse(txtId.Text);
                var updateProd = new
                {
                    ProductId = id,
                    Barcode = txtBarcode.Text.Trim(),
                    ProductName = txtProductName.Text.Trim(),
                    Price = nudPrice.Value,
                    StockQuantity = (int)nudStock.Value,
                    CategoryId = (int)cboCategory.SelectedValue
                };

                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thông tin sản phẩm & tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Cập nhật thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id} khỏi kho?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Xóa sản phẩm thất bại!");
                    MessageBox.Show(err, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }
    }
}
