using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        // Khởi tạo HttpClient trỏ đến địa chỉ của Web API Backend (Cổng https://localhost:7123)
        private static readonly HttpClient _client = ApiClientService.CreateRawClient();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Đang xác thực...";

            try
            {
                // Đóng gói dữ liệu gửi lên endpoint POST /api/auth/login
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    // Đọc chuỗi JSON trả về từ Server khi đăng nhập thành công
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    // Trích xuất Token và Role lưu vào lớp tĩnh SessionManager dùng chung toàn ứng dụng
                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = username;

                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở Form điều hướng chính (hỗ trợ cả Quản lý Nhóm hàng, Quản lý Khách hàng & Đăng xuất đổi tài khoản)
                    using var mainForm = new FormMain();
                    this.Hide();
                    mainForm.ShowDialog();

                    if (mainForm.IsLoggedOut)
                    {
                        txtPass.Text = string.Empty;
                        this.Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        this.Close(); // Đóng hẳn ứng dụng khi form chính tắt
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show(
                        "Không tìm thấy API đăng nhập (/api/auth/login - 404 Not Found)!\n\n" +
                        "Nguyên nhân: Cổng 7123 đang chạy bản MiniSupermarket.API cũ của Buổi 1 (nhánh main).\n" +
                        "Cách khắc phục: Hãy bấm Stop tắt hẳn API cũ đang chạy ngầm, chọn Build -> Rebuild Solution trên nhánh 'buoi-2' rồi nhấn F5 chạy lại cả 2 project!",
                        "Sai phiên bản Backend đang chạy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show($"Đăng nhập thất bại (Mã phản hồi HTTP {(int)response.StatusCode})!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server (hãy đảm bảo MiniSupermarket.API đang chạy tại cổng 7123):\n" + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "Đăng nhập hệ thống";
                }
            }
        }
    }
}
