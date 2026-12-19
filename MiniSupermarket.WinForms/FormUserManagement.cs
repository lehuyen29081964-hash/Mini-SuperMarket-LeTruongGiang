using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new();
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtPassword = new();
        private readonly ComboBox cboRole = new();
        private int? _selectedUserId;

        public FormUserManagement()
        {
            InitializeLayout();
            Load += async (_, _) => await LoadUsersAsync();
            dgvUsers.CellClick += dgvUsers_CellClick;
        }

        private void InitializeLayout()
        {
            Text = "Quản trị tài khoản";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            Padding = new Padding(18);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            layout.Controls.Add(dgvUsers, 0, 0);

            var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, Padding = new Padding(0, 10, 0, 0) };
            for (var i = 0; i < 4; i++) editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            for (var i = 0; i < 2; i++) editor.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            txtUsername.PlaceholderText = "Tên đăng nhập";
            txtFullName.PlaceholderText = "Họ và tên";
            txtPassword.PlaceholderText = "Mật khẩu (tối thiểu 6 ký tự)";
            txtPassword.UseSystemPasswordChar = true;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(["Admin", "Cashier", "Warehouse"]);
            cboRole.SelectedItem = "Cashier";
            editor.Controls.Add(txtUsername, 0, 0);
            editor.Controls.Add(txtFullName, 1, 0);
            editor.Controls.Add(txtPassword, 2, 0);
            editor.Controls.Add(cboRole, 3, 0);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnAddUser = new Button { Text = "Thêm tài khoản", AutoSize = true, Height = 38 };
            var btnResetPassword = new Button { Text = "Đặt lại mật khẩu", AutoSize = true, Height = 38 };
            var btnToggleLock = new Button { Text = "Khóa / Mở khóa", AutoSize = true, Height = 38 };
            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;
            buttons.Controls.AddRange([btnAddUser, btnResetPassword, btnToggleLock]);
            editor.Controls.Add(buttons, 0, 1);
            editor.SetColumnSpan(buttons, 4);
            layout.Controls.Add(editor, 0, 1);
            Controls.Add(layout);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                dgvUsers.DataSource = await client.GetFromJsonAsync<List<UserDto>>("users") ?? [];
                SetHeader("UserId", "Mã TK");
                SetHeader("Username", "Tên đăng nhập");
                SetHeader("FullName", "Họ tên");
                SetHeader("Role", "Vai trò");
                SetHeader("IsActive", "Đang hoạt động");
                SetHeader("CreatedAt", "Ngày tạo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetHeader(string column, string title)
        {
            if (dgvUsers.Columns[column] is not null) dgvUsers.Columns[column].HeaderText = title;
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells[nameof(UserDto.UserId)].Value);
            txtUsername.Text = row.Cells[nameof(UserDto.Username)].Value?.ToString() ?? string.Empty;
            txtFullName.Text = row.Cells[nameof(UserDto.FullName)].Value?.ToString() ?? string.Empty;
            cboRole.SelectedItem = row.Cells[nameof(UserDto.Role)].Value?.ToString() ?? "Cashier";
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtFullName.Text) || txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Nhập tên đăng nhập, họ tên và mật khẩu tối thiểu 6 ký tự.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var request = new { Username = txtUsername.Text.Trim(), Password = txtPassword.Text, FullName = txtFullName.Text.Trim(), Role = cboRole.SelectedItem?.ToString() ?? "Cashier" };
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.PostAsJsonAsync("users", request);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể tạo tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await LoadUsersAsync();
                txtUsername.Clear();
                txtFullName.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId is null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var newPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text;
            if (newPassword.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới cần tối thiểu 6 ký tự.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.PutAsJsonAsync($"users/{_selectedUserId}/reset-password", new { NewPassword = newPassword });
                if (!response.IsSuccessStatusCode)
                    MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                {
                    txtPassword.Clear();
                    MessageBox.Show("Đặt lại mật khẩu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đặt lại mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId is null)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.PatchAsync($"users/{_selectedUserId}/toggle-active", null);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể thay đổi trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
