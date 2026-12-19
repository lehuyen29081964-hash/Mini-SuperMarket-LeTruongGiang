using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            txtPass.UseSystemPasswordChar = true;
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
                using var client = new HttpClient { BaseAddress = new Uri(SessionManager.ApiBaseUrl) };
                var response = await client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(responseBody, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var document = JsonDocument.Parse(responseBody);
                var result = document.RootElement;
                if (!result.GetProperty("success").GetBoolean())
                {
                    MessageBox.Show("Đăng nhập thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SessionManager.JwtToken = result.GetProperty("token").GetString()
                    ?? throw new InvalidOperationException("Phản hồi đăng nhập không chứa token.");
                SessionManager.CurrentUsername = result.TryGetProperty("username", out var usernameElement)
                    ? usernameElement.GetString() ?? username
                    : username;
                SessionManager.CurrentRole = result.GetProperty("role").GetString()
                    ?? throw new InvalidOperationException("Phản hồi đăng nhập không chứa role.");

                MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var mainForm = new FormMainShell();
                Hide();
                mainForm.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}