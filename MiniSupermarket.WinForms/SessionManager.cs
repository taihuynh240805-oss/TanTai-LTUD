using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        private static string _jwtToken = string.Empty;

        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công (tự động đồng bộ vào ApiClientService.Client)
        public static string JwtToken
        {
            get => _jwtToken;
            set
            {
                _jwtToken = value ?? string.Empty;
                ApiClientService.RefreshBearerToken(_jwtToken);
            }
        }

        // Lưu trữ vai trò người dùng (Admin / Cashier / Warehouse) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Lưu tên đăng nhập và họ tên nhân viên từ bảng dbo.Users (SQL Server)
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;

        // Xóa sạch phiên làm việc khi đăng xuất
        public static void ClearSession()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        public const string BaseApiUrl = "https://localhost:7123/api/";

        private static readonly HttpClient _sharedClient = CreateRawClient();

        // HttpClient dùng chung đã tự động gắn Bearer Token (phục vụ các Form con của Buổi 4)
        public static HttpClient Client
        {
            get
            {
                RefreshBearerToken(SessionManager.JwtToken);
                return _sharedClient;
            }
        }

        public static void RefreshBearerToken(string token)
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                _sharedClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _sharedClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        public static HttpClient CreateRawClient()
        {
            return new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            })
            {
                BaseAddress = new Uri(BaseApiUrl)
            };
        }

        public static HttpClient CreateAuthenticatedClient()
        {
            var client = CreateRawClient();
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _sharedClient.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = doc.RootElement.TryGetProperty("username", out var uProp)
                    ? uProp.GetString() ?? username
                    : username;
                SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fnProp)
                    ? fnProp.GetString() ?? username
                    : username;
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateAuthenticatedClient();
            var response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập (401 Unauthorized)!");
            }
            else if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception("Tài khoản hiện tại không đủ quyền truy cập chức năng này (403 Forbidden)!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }

        // Hàm phụ trợ: Đọc thông báo lỗi chi tiết từ Web API (400, 401, 403, 404, 409)
        public static async Task<string> ReadApiErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Phiên làm việc hết hạn hoặc chưa đăng nhập (401 Unauthorized)!";
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return "Bạn không có quyền thực hiện thao tác này (403 Forbidden)!";
            }

            try
            {
                var raw = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var doc = JsonDocument.Parse(raw);

                    if (doc.RootElement.TryGetProperty("errors", out var errorsElement) && errorsElement.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();
                        foreach (var prop in errorsElement.EnumerateObject())
                        {
                            if (prop.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var item in prop.Value.EnumerateArray())
                                {
                                    var errText = item.GetString();
                                    if (!string.IsNullOrWhiteSpace(errText))
                                    {
                                        messages.Add(errText);
                                    }
                                }
                            }
                        }

                        if (messages.Count > 0)
                        {
                            return "Dữ liệu không hợp lệ:\n- " + string.Join("\n- ", messages);
                        }
                    }

                    if (doc.RootElement.TryGetProperty("message", out var msgProp) && !string.IsNullOrWhiteSpace(msgProp.GetString()))
                    {
                        string mainMsg = msgProp.GetString()!;
                        if (doc.RootElement.TryGetProperty("errorDetail", out var detailProp) && !string.IsNullOrWhiteSpace(detailProp.GetString()))
                        {
                            return $"{mainMsg}\n\nChi tiết: {detailProp.GetString()}";
                        }
                        return mainMsg;
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu phản hồi không phải JSON
            }

            return fallback;
        }
    }
}
