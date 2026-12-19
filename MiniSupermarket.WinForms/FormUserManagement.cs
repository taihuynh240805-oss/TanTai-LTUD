using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private int _selectedUserId = 0;

        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private async void FormUserManagement_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
                FormatUserGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatUserGrid()
        {
            if (dgvUsers.Columns["Id"] is DataGridViewColumn colId)
            {
                colId.HeaderText = "Mã NV";
                colId.FillWeight = 12;
            }
            if (dgvUsers.Columns["Username"] is DataGridViewColumn colUser)
            {
                colUser.HeaderText = "Tên đăng nhập";
                colUser.FillWeight = 22;
            }
            if (dgvUsers.Columns["FullName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = "Họ và tên nhân viên";
                colName.FillWeight = 34;
            }
            if (dgvUsers.Columns["Role"] is DataGridViewColumn colRole)
            {
                colRole.HeaderText = "Vai trò (Role)";
                colRole.FillWeight = 16;
            }
            if (dgvUsers.Columns["IsActive"] is DataGridViewColumn colActive)
            {
                colActive.HeaderText = "Đang hoạt động";
                colActive.FillWeight = 16;
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
                cboRole.Text = row.Cells["Role"].Value?.ToString() ?? "Cashier";

                bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value ?? true);
                btnToggleLock.Text = isActive ? "🔒 Khóa tài khoản chọn" : "🔓 Mở khóa tài khoản";
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = string.IsNullOrWhiteSpace(txtFullName.Text) ? txtUsername.Text.Trim() : txtFullName.Text.Trim(),
                    Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
                };

                var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản nhân viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Tên đăng nhập đã tồn tại!");
                    MessageBox.Show(err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một nhân viên trên bảng để đặt lại mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPass = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
            var confirm = MessageBox.Show($"Đặt lại mật khẩu của tài khoản '{txtUsername.Text}' thành '{newPass}'?",
                "Xác nhận Reset mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId}/reset-password", new { NewPassword = newPass });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Đã đặt lại mật khẩu thành '{newPass}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                }
                else
                {
                    string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Đặt lại mật khẩu thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private async void btnToggleLock_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản nhân viên trên bảng để Khóa / Mở khóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId}/toggle-lock", new { });
            if (res.IsSuccessStatusCode)
            {
                string msg = await ApiClientService.ReadApiErrorMessageAsync(res, "Đã cập nhật trạng thái tài khoản!");
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                string err = await ApiClientService.ReadApiErrorMessageAsync(res, "Không thể thay đổi trạng thái khóa!");
                MessageBox.Show(err, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInputs()
        {
            _selectedUserId = 0;
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedIndex = 1;
        }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
