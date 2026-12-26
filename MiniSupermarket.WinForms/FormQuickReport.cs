using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new() { Format = DateTimePickerFormat.Short };
        private readonly Label lblTotalOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblBestSeller = new();

        public FormQuickReport()
        {
            InitializeLayout();
            Load += FormQuickReport_Load;
        }

        private void InitializeLayout()
        {
            Text = "Báo cáo doanh thu";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 247, 250);
            Padding = new Padding(24);
            var root = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = 1, RowCount = 2 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 6, 0, 0) };
            filter.Controls.Add(new Label { Text = "Ngày báo cáo:", AutoSize = true, Padding = new Padding(0, 8, 8, 0) });
            dtpReportDate.Width = 150;
            filter.Controls.Add(dtpReportDate);
            var btnRunReport = new Button { Text = "Xem báo cáo", AutoSize = true, Height = 34 };
            btnRunReport.Click += btnRunReport_Click;
            filter.Controls.Add(btnRunReport);
            root.Controls.Add(filter, 0, 0);

            var kpis = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (var index = 0; index < 3; index++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            AddKpiCard(kpis, 0, "Số hóa đơn", lblTotalOrders, Color.FromArgb(37, 99, 235));
            AddKpiCard(kpis, 1, "Tổng doanh thu", lblTotalRevenue, Color.FromArgb(22, 163, 74));
            AddKpiCard(kpis, 2, "Sản phẩm bán chạy", lblBestSeller, Color.FromArgb(124, 58, 237));
            root.Controls.Add(kpis, 0, 1);
            Controls.Add(root);
        }

        private static void AddKpiCard(TableLayoutPanel layout, int column, string title, Label value, Color color)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = new Padding(8), Padding = new Padding(16) };
            card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 36, ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold) });
            value.Text = "—";
            value.Dock = DockStyle.Fill;
            value.ForeColor = Color.White;
            value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            value.TextAlign = ContentAlignment.MiddleLeft;
            card.Controls.Add(value);
            layout.Controls.Add(card, column, 0);
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            dtpReportDate.Value = DateTime.Today;
            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e) => await LoadReportAsync();

        private async Task LoadReportAsync()
        {
            if (!SessionManager.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var report = await client.GetFromJsonAsync<QuickReportDto>($"orders/quick-report?date={date}");
                if (report is null) throw new InvalidOperationException("Phản hồi báo cáo không hợp lệ.");
                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = report.BestSeller;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
