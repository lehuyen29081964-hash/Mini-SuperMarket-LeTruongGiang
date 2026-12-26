using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormOrderManagement : Form
    {
        private readonly DataGridView dgvOrders = new();
        private readonly DataGridView dgvOrderDetails = new();
        private readonly Button btnLoad = new();

        public FormOrderManagement()
        {
            InitializeLayout();
            dgvOrders.CellClick += dgvOrders_CellClick;
            btnLoad.Click += btnLoad_Click;
            Load += FormOrderManagement_Load;
        }

        private void InitializeLayout()
        {
            Text = "Hóa đơn và chi tiết hóa đơn";
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(16);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            btnLoad.Text = "Tải lại danh sách hóa đơn";
            btnLoad.AutoSize = true;
            btnLoad.Height = 34;
            btnLoad.Anchor = AnchorStyles.Left;
            layout.Controls.Add(btnLoad, 0, 0);

            ConfigureGrid(dgvOrders);
            layout.Controls.Add(dgvOrders, 0, 1);
            layout.Controls.Add(new Label
            {
                Text = "Chi tiết hóa đơn đã chọn",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            }, 0, 2);
            ConfigureGrid(dgvOrderDetails);
            layout.Controls.Add(dgvOrderDetails, 0, 3);
            Controls.Add(layout);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var orders = await client.GetFromJsonAsync<List<OrderDto>>("orders") ?? [];
                dgvOrders.DataSource = orders;
                SetOrderHeaders();

                if (orders.Count > 0)
                    await LoadOrderDetailsAsync(orders[0].OrderId);
                else
                    dgvOrderDetails.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetOrderHeaders()
        {
            SetHeader(dgvOrders, nameof(OrderDto.OrderId), "Mã");
            SetHeader(dgvOrders, nameof(OrderDto.OrderCode), "Mã hóa đơn");
            SetHeader(dgvOrders, nameof(OrderDto.OrderDate), "Ngày lập", "g");
            SetHeader(dgvOrders, nameof(OrderDto.CashierName), "Thu ngân");
            SetHeader(dgvOrders, nameof(OrderDto.CustomerName), "Khách hàng");
            SetHeader(dgvOrders, nameof(OrderDto.TotalAmount), "Tổng tiền", "N0");
            SetHeader(dgvOrders, nameof(OrderDto.PaymentMethod), "Thanh toán");
            SetHeader(dgvOrders, nameof(OrderDto.Status), "Trạng thái");
        }

        private async void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvOrders.Rows[e.RowIndex].Cells[nameof(OrderDto.OrderId)].Value is not int orderId)
                return;

            await LoadOrderDetailsAsync(orderId);
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var details = await client.GetFromJsonAsync<List<OrderDetailDto>>($"orders/{orderId}/details") ?? [];
                dgvOrderDetails.DataSource = details;
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.OrderDetailId), "Mã CT");
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.OrderId), "Mã hóa đơn");
                if (dgvOrderDetails.Columns[nameof(OrderDetailDto.OrderId)] is not null)
                    dgvOrderDetails.Columns[nameof(OrderDetailDto.OrderId)].Visible = false;
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.ProductId), "Mã SP");
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.ProductName), "Tên sản phẩm");
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.Quantity), "SL");
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.UnitPrice), "Đơn giá", "N0");
                SetHeader(dgvOrderDetails, nameof(OrderDetailDto.SubTotal), "Thành tiền", "N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SetHeader(DataGridView grid, string columnName, string header, string? format = null)
        {
            if (grid.Columns[columnName] is null)
                return;

            grid.Columns[columnName].HeaderText = header;
            if (format is not null)
                grid.Columns[columnName].DefaultCellStyle.Format = format;
        }
    }
}
