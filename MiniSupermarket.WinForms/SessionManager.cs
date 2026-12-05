using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (JWT Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Xóa dữ liệu phiên khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        public static string LastErrorMessage { get; private set; } = string.Empty;

        private static HttpClient CreateClient()
        {
            return new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            })
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };
        }

        // Hàm gọi API đăng nhập lấy Token và Role
        public static async Task<bool> LoginAsync(string username, string password)
        {
            LastErrorMessage = string.Empty;
            using var client = CreateClient();
            var loginObj = new { Username = username, Password = password };
            var response = await client.PostAsJsonAsync("auth/login", loginObj);
            var jsonString = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                return true;
            }

            try
            {
                using var errDoc = JsonDocument.Parse(jsonString);
                if (errDoc.RootElement.TryGetProperty("message", out var msg))
                {
                    LastErrorMessage = msg.GetString() ?? string.Empty;
                }
            }
            catch
            {
                // Bỏ qua nếu response không phải JSON
            }

            if (string.IsNullOrWhiteSpace(LastErrorMessage))
            {
                LastErrorMessage = "Sai tài khoản hoặc mật khẩu!";
            }

            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateClient();
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            var response = await client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                throw new Exception("Bạn không có quyền thực hiện thao tác này!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
