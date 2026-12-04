namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        private static readonly HttpClient _healthClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        })
        {
            BaseAddress = new Uri("https://localhost:7123/api/"),
            Timeout = TimeSpan.FromSeconds(3)
        };

        public FormMain()
        {
            InitializeComponent();
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            await CheckApiStatusAsync();
        }

        private async Task CheckApiStatusAsync()
        {
            lblApiStatus.Text = "Trạng thái Backend API: Đang kiểm tra kết nối tới https://localhost:7123/api/ ...";
            lblApiStatus.ForeColor = Color.FromArgb(100, 116, 139);

            try
            {
                var response = await _healthClient.GetAsync("categories");
                if (response.IsSuccessStatusCode)
                {
                    lblApiStatus.Text = "Trạng thái Backend API: Đã kết nối thành công (https://localhost:7123/api/)";
                    lblApiStatus.ForeColor = Color.FromArgb(46, 125, 50);
                }
                else
                {
                    lblApiStatus.Text = $"Trạng thái Backend API: Phản hồi mã {(int)response.StatusCode}";
                    lblApiStatus.ForeColor = Color.FromArgb(245, 124, 0);
                }
            }
            catch
            {
                lblApiStatus.Text = "Trạng thái Backend API: Chưa kết nối (Hãy chạy MiniSupermarket.API trước khi thao tác)";
                lblApiStatus.ForeColor = Color.FromArgb(198, 40, 40);
            }
        }

        private async void btnCheckApi_Click(object sender, EventArgs e)
        {
            await CheckApiStatusAsync();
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
    }
}
