using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormOrderDetailManagement : Form
    {
        private readonly TextBox txtKeyword = new();
        private readonly Button btnSearch = new();
        private readonly Button btnLoad = new();
        private readonly DataGridView dgvOrderDetails = new();

        public FormOrderDetailManagement()
        {
            InitializeLayout();
            Load += FormOrderDetailManagement_Load;
            btnLoad.Click += btnLoad_Click;
            btnSearch.Click += btnSearch_Click;
        }

        private void InitializeLayout()
        {
            Text = "Chi tiết hóa đơn";
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(16);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var searchPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight };
            txtKeyword.Width = 360;
            txtKeyword.PlaceholderText = "Mã hóa đơn hoặc tên sản phẩm";
            btnSearch.Text = "Tìm kiếm";
            btnSearch.AutoSize = true;
            btnSearch.Height = 34;
            btnLoad.Text = "Tải lại";
            btnLoad.AutoSize = true;
            btnLoad.Height = 34;
            searchPanel.Controls.AddRange([txtKeyword, btnSearch, btnLoad]);
            layout.Controls.Add(searchPanel, 0, 0);

            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AllowUserToDeleteRows = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.RowHeadersVisible = false;
            layout.Controls.Add(dgvOrderDetails, 0, 1);
            Controls.Add(layout);
        }

        private async void FormOrderDetailManagement_Load(object? sender, EventArgs e)
        {
            await LoadDetailsAsync();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadDetailsAsync();
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadDetailsAsync(txtKeyword.Text.Trim());
        }

        private async Task LoadDetailsAsync(string? keyword = null)
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var url = string.IsNullOrWhiteSpace(keyword)
                    ? "orders/details"
                    : $"orders/details?keyword={Uri.EscapeDataString(keyword)}";
                var details = await client.GetFromJsonAsync<List<OrderDetailDto>>(url) ?? [];
                dgvOrderDetails.DataSource = details;

                SetHeader(nameof(OrderDetailDto.OrderDetailId), "Mã CT");
                SetHeader(nameof(OrderDetailDto.OrderId), "Mã hóa đơn");
                if (dgvOrderDetails.Columns[nameof(OrderDetailDto.OrderId)] is not null)
                    dgvOrderDetails.Columns[nameof(OrderDetailDto.OrderId)].Visible = false;
                SetHeader(nameof(OrderDetailDto.OrderCode), "Mã hóa đơn");
                SetHeader(nameof(OrderDetailDto.OrderDate), "Ngày lập", "dd/MM/yyyy HH:mm");
                SetHeader(nameof(OrderDetailDto.ProductId), "Mã SP");
                SetHeader(nameof(OrderDetailDto.ProductName), "Tên sản phẩm");
                SetHeader(nameof(OrderDetailDto.Quantity), "SL");
                SetHeader(nameof(OrderDetailDto.UnitPrice), "Đơn giá", "N0");
                SetHeader(nameof(OrderDetailDto.SubTotal), "Thành tiền", "N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetHeader(string columnName, string header, string? format = null)
        {
            if (dgvOrderDetails.Columns[columnName] is null)
                return;

            dgvOrderDetails.Columns[columnName].HeaderText = header;
            if (format is not null)
                dgvOrderDetails.Columns[columnName].DefaultCellStyle.Format = format;
        }
    }
}
