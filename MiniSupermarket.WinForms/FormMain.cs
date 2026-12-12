using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public bool IsLoggedOut { get; private set; }

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            string roleDisplay = string.IsNullOrWhiteSpace(SessionManager.CurrentRole) ? "Chưa xác định" : SessionManager.CurrentRole;
            string nameDisplay = !string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                ? SessionManager.CurrentFullName
                : (string.IsNullOrWhiteSpace(SessionManager.CurrentUsername) ? "N/A" : SessionManager.CurrentUsername);

            lblSessionInfo.Text = $"Nhân viên: {nameDisplay}   |   Vai trò: {roleDisplay}";
            this.Text = $"Bách hóa Mini Hồng Phát - Bảng điều khiển ({roleDisplay})";
        }

        private void btnOpenCategory_Click(object sender, EventArgs e)
        {
            using var frm = new FormCategoryManagement();
            frm.ShowDialog(this);
        }

        private void btnOpenCustomer_Click(object sender, EventArgs e)
        {
            using var frm = new FormCustomerManagement();
            frm.ShowDialog(this);
        }

        private async void btnTestStaffPos_Click(object sender, EventArgs e)
        {
            await CallProtectedEndpointAsync("categories/staff-pos");
        }

        private async void btnTestAdminDashboard_Click(object sender, EventArgs e)
        {
            await CallProtectedEndpointAsync("categories/admin-dashboard");
        }

        private static async Task CallProtectedEndpointAsync(string endpoint)
        {
            try
            {
                string json = await ApiClientService.GetDataWithTokenAsync(endpoint);
                using var doc = JsonDocument.Parse(json);
                string message = doc.RootElement.TryGetProperty("message", out var prop)
                    ? prop.GetString() ?? json
                    : json;

                MessageBox.Show(message, "200 OK - Truy cập hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Truy cập bị từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có muốn đăng xuất để chuyển đổi tài khoản khác không?",
                "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.ClearSession();
                IsLoggedOut = true;
                this.Close();
            }
        }
    }
}
