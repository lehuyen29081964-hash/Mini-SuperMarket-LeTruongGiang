using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5091/api/")
        };

        public FormLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            txtPass.UseSystemPasswordChar = true;
        }

        private static string ExtractRoleFromJwt(string jwt)
        {
            try
            {
                var parts = jwt.Split('.');
                if (parts.Length < 2) return string.Empty;

                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }

                var bytes = Convert.FromBase64String(payload);
                using var doc = JsonDocument.Parse(bytes);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Name.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                        prop.Name.EndsWith("/role", StringComparison.OrdinalIgnoreCase))
                    {
                        return prop.Value.ToString();
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    JsonElement target = doc.RootElement;
                    if (target.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in target.EnumerateObject())
                        {
                            if (prop.Name.Equals("data", StringComparison.OrdinalIgnoreCase) && prop.Value.ValueKind == JsonValueKind.Object)
                            {
                                target = prop.Value;
                                break;
                            }
                        }

                        string token = string.Empty;
                        string role = string.Empty;

                        foreach (var prop in target.EnumerateObject())
                        {
                            if (prop.Name.Equals("token", StringComparison.OrdinalIgnoreCase) ||
                                prop.Name.Equals("accessToken", StringComparison.OrdinalIgnoreCase) ||
                                prop.Name.Equals("jwtToken", StringComparison.OrdinalIgnoreCase))
                            {
                                token = prop.Value.GetString() ?? string.Empty;
                            }
                            else if (prop.Name.Equals("role", StringComparison.OrdinalIgnoreCase) ||
                                     prop.Name.Equals("userRole", StringComparison.OrdinalIgnoreCase))
                            {
                                role = prop.Value.GetString() ?? string.Empty;
                            }
                        }

                        if (string.IsNullOrEmpty(role) && !string.IsNullOrEmpty(token))
                        {
                            role = ExtractRoleFromJwt(token);
                        }

                        if (string.IsNullOrEmpty(token))
                        {
                            MessageBox.Show("Phản hồi từ server chưa chứa token:\n" + jsonString, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        SessionManager.JwtToken = token;
                        SessionManager.CurrentRole = string.IsNullOrEmpty(role) ? "Admin" : role;
                    }

                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FormCategoryManagement mainForm = new FormCategoryManagement();
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}