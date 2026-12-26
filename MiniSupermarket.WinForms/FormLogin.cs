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

        // Sự kiện khi người dùng bấm nút Đăng nhập (xác thực trực tiếp từ bảng dbo.Users trên SQL Server)
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Đang xác thực SQL...";

            try
            {
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = username;
                    SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fnProp)
                        ? fnProp.GetString() ?? username
                        : username;

                    MessageBox.Show(
                        $"Xin chào: {SessionManager.CurrentFullName}\nĐăng nhập thành công với quyền: {SessionManager.CurrentRole}",
                        "Bách hóa Mini Hồng Phát", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở khung điều khiển trung tâm FormMainShell (Single-Form Shell Architecture - Buổi 4)
                    using var mainShell = new FormMainShell();
                    this.Hide();
                    mainShell.ShowDialog();

                    if (mainShell.IsLoggedOut)
                    {
                        txtPass.Text = string.Empty;
                        this.Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    MessageBox.Show(
                        "Không tìm thấy API đăng nhập (/api/auth/login - 404 Not Found)!\n" +
                        "Hãy kiểm tra lại phiên bản MiniSupermarket.API đang chạy trên cổng 7123.",
                        "Sai phiên bản Backend", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    string errMsg = "Sai tài khoản hoặc mật khẩu!";
                    try
                    {
                        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                        if (doc.RootElement.TryGetProperty("message", out var m) && !string.IsNullOrWhiteSpace(m.GetString()))
                        {
                            errMsg = m.GetString()!;
                        }
                    }
                    catch { }

                    MessageBox.Show(errMsg, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string rawErr = await response.Content.ReadAsStringAsync();
                    string firstLine = string.IsNullOrWhiteSpace(rawErr)
                        ? "Hãy kiểm tra kết nối SQL Server trong appsettings.json hoặc cửa sổ Console của API."
                        : rawErr.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    MessageBox.Show($"Đăng nhập thất bại (Mã phản hồi HTTP {(int)response.StatusCode})!\nChi tiết: {firstLine}",
                        "Lỗi máy chủ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
