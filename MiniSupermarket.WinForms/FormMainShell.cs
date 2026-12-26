using System.Drawing;

namespace MiniSupermarket.WinForms
{
    public sealed class FormMainShell : Form
    {
        private readonly Panel _sidebar = new();
        private readonly Panel _header = new();
        private readonly Panel _mainContent = new();
        private readonly FlowLayoutPanel _navigation = new();
        private readonly Label _title = new();
        private readonly Label _userInfo = new();
        private Form? _activeForm;

        private readonly Button _posButton = CreateNavigationButton("Bán hàng (POS)");
        private readonly Button _categoryButton = CreateNavigationButton("Quản lý Danh mục");
        private readonly Button _productButton = CreateNavigationButton("Quản lý Sản phẩm");
        private readonly Button _customerButton = CreateNavigationButton("Quản lý Khách hàng");
        private readonly Button _ordersButton = CreateNavigationButton("Quản lý Hóa đơn");
        private readonly Button _orderDetailsButton = CreateNavigationButton("Chi tiết hóa đơn");
        private readonly Button _reportsButton = CreateNavigationButton("Báo cáo Doanh thu");
        private readonly Button _userManageButton = CreateNavigationButton("Quản trị Tài khoản");
        private readonly Button _logoutButton = CreateNavigationButton("Đăng xuất");

        public FormMainShell()
        {
            InitializeLayout();
            Load += FormMainShell_Load;
            _posButton.Click += (_, _) => OpenForRole("Admin", "Cashier", new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", _posButton);
            _categoryButton.Click += (_, _) => OpenForRole("Admin", "Warehouse", new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", _categoryButton);
            _productButton.Click += (_, _) => OpenForRole("Admin", "Warehouse", new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & KHO HÀNG", _productButton);
            _customerButton.Click += (_, _) => OpenForRole("Admin", "Cashier", new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", _customerButton);
            _ordersButton.Click += (_, _) => OpenForRole("Admin", "Cashier", new FormOrderManagement(), "QUẢN LÝ HÓA ĐƠN", _ordersButton);
            _orderDetailsButton.Click += (_, _) => OpenForRole("Admin", "Cashier", new FormOrderDetailManagement(), "CHI TIẾT HÓA ĐƠN", _orderDetailsButton);
            _reportsButton.Click += (_, _) => OpenForRole("Admin", new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", _reportsButton);
            _userManageButton.Click += (_, _) => OpenForRole("Admin", new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN", _userManageButton);
            _logoutButton.Click += btnLogout_Click;
        }

        private void InitializeLayout()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1000, 600);
            BackColor = Color.FromArgb(244, 245, 247);

            var logo = new Label
            {
                Dock = DockStyle.Top,
                Height = 60,
                Text = "MiniMart POS",
                ForeColor = Color.White,
                BackColor = Color.FromArgb(24, 30, 48),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 230;
            _sidebar.BackColor = Color.FromArgb(24, 30, 48);

            _navigation.Dock = DockStyle.Fill;
            _navigation.FlowDirection = FlowDirection.TopDown;
            _navigation.WrapContents = false;
            _navigation.AutoScroll = true;
            _navigation.Controls.AddRange([_posButton, _categoryButton, _productButton, _customerButton, _ordersButton, _orderDetailsButton, _reportsButton, _userManageButton]);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.FromArgb(24, 30, 48), Padding = new Padding(12, 8, 12, 8) };
            _logoutButton.Dock = DockStyle.Fill;
            _logoutButton.TextAlign = ContentAlignment.MiddleCenter;
            footer.Controls.Add(_logoutButton);
            _sidebar.Controls.Add(_navigation);
            _sidebar.Controls.Add(footer);
            _sidebar.Controls.Add(logo);

            _header.Dock = DockStyle.Top;
            _header.Height = 60;
            _header.BackColor = Color.White;
            _title.AutoSize = true;
            _title.Location = new Point(24, 16);
            _title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _title.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            _userInfo.AutoSize = true;
            _userInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _userInfo.Font = new Font("Segoe UI", 10F);
            _userInfo.Location = new Point(850, 20);
            _header.Controls.Add(_title);
            _header.Controls.Add(_userInfo);
            _header.Resize += (_, _) => _userInfo.Left = Math.Max(_title.Right + 24, _header.ClientSize.Width - _userInfo.Width - 24);

            _mainContent.Dock = DockStyle.Fill;
            _mainContent.AutoScroll = true;
            _mainContent.BackColor = Color.FromArgb(244, 245, 247);
            Controls.Add(_mainContent);
            Controls.Add(_header);
            Controls.Add(_sidebar);
        }

        private static Button CreateNavigationButton(string text) => new()
        {
            Text = text,
            Height = 45,
            Width = 210,
            Margin = new Padding(10, 2, 10, 2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(24, 30, 48),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0),
            Cursor = Cursors.Hand
        };

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            _userInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
            _userInfo.Left = Math.Max(_title.Right + 24, _header.ClientSize.Width - _userInfo.Width - 24);
            if (!ApplyRolePermissions(SessionManager.CurrentRole))
            {
                MessageBox.Show("Tài khoản chưa được cấp quyền hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            switch (SessionManager.CurrentRole.ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", _categoryButton);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM & KHO HÀNG", _productButton);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", _posButton);
                    break;
            }
        }

        private bool ApplyRolePermissions(string role)
        {
            _posButton.Visible = role.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Equals("Cashier", StringComparison.OrdinalIgnoreCase);
            _categoryButton.Visible = role.Equals("Admin", StringComparison.OrdinalIgnoreCase) || role.Equals("Warehouse", StringComparison.OrdinalIgnoreCase);
            _productButton.Visible = _categoryButton.Visible;
            _customerButton.Visible = _posButton.Visible;
            _ordersButton.Visible = _posButton.Visible;
            _orderDetailsButton.Visible = _posButton.Visible;
            _reportsButton.Visible = role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
            _userManageButton.Visible = _reportsButton.Visible;
            return _posButton.Visible || _categoryButton.Visible;
        }

        private void OpenForRole(string firstAllowed, string secondAllowed, Form form, string title, Button button)
        {
            if (!SessionManager.CurrentRole.Equals(firstAllowed, StringComparison.OrdinalIgnoreCase)
                && !SessionManager.CurrentRole.Equals(secondAllowed, StringComparison.OrdinalIgnoreCase))
            {
                form.Dispose();
                MessageBox.Show("Bạn không có quyền truy cập màn hình này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(form, title, button);
        }

        private void OpenForRole(string requiredRole, Form form, string title, Button button)
        {
            if (!SessionManager.CurrentRole.Equals(requiredRole, StringComparison.OrdinalIgnoreCase))
            {
                form.Dispose();
                MessageBox.Show("Bạn không có quyền truy cập màn hình này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(form, title, button);
        }

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            _activeForm?.Close();
            foreach (Control control in _navigation.Controls)
                if (control is Button button) button.BackColor = Color.FromArgb(24, 30, 48);
            senderButton.BackColor = Color.FromArgb(41, 100, 180);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            _mainContent.Controls.Clear();
            _mainContent.Controls.Add(childForm);
            _mainContent.Tag = childForm;
            _title.Text = screenTitle;
            childForm.Show();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _activeForm?.Close();
            SessionManager.Clear();
            Hide();
            using var loginForm = new FormLogin();
            loginForm.ShowDialog();
            Close();
        }
    }
}
