using System.Drawing;
using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = [];
        private readonly TextBox txtBarcode = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();

        public FormPOS()
        {
            InitializeLayout();
            Load += (_, _) => txtBarcode.Focus();
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCashReceived.TextChanged += (_, _) => CalculateChange();
        }

        private void InitializeLayout()
        {
            Text = "Quầy bán hàng POS";
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            Padding = new Padding(18);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            txtBarcode.PlaceholderText = "Quét hoặc nhập mã vạch rồi nhấn Enter";
            txtBarcode.Dock = DockStyle.Fill;
            layout.Controls.Add(txtBarcode, 0, 0);
            var barcodeLabel = new Label { Text = "Mã vạch sản phẩm", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(barcodeLabel, 1, 0);

            dgvCart.Dock = DockStyle.Fill;
            dgvCart.ReadOnly = true;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.DataSource = null;
            layout.Controls.Add(dgvCart, 0, 1);

            var summary = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(12), BackColor = Color.White };
            summary.Controls.Add(new Label { Text = "Khách hàng", AutoSize = true, Font = new Font(Font, FontStyle.Bold) });
            txtCustomerPhone.PlaceholderText = "Số điện thoại (không bắt buộc)";
            txtCustomerPhone.Width = 275;
            summary.Controls.Add(txtCustomerPhone);
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.AutoSize = true;
            summary.Controls.Add(lblCustomerName);
            summary.Controls.Add(new Label { Text = "Tổng thanh toán", AutoSize = true, Margin = new Padding(0, 18, 0, 0) });
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(30, 64, 175);
            lblTotalAmount.AutoSize = true;
            summary.Controls.Add(lblTotalAmount);
            summary.Controls.Add(new Label { Text = "Tiền khách đưa", AutoSize = true, Margin = new Padding(0, 14, 0, 0) });
            txtCashReceived.Width = 275;
            summary.Controls.Add(txtCashReceived);
            summary.Controls.Add(new Label { Text = "Tiền thối", AutoSize = true });
            lblChange.Text = "0 đ";
            lblChange.AutoSize = true;
            summary.Controls.Add(lblChange);
            layout.Controls.Add(summary, 1, 1);

            var controls = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            var btnCheckout = new Button { Text = "Thanh toán (F9)", Width = 180, Height = 38, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnClearCart = new Button { Text = "Xóa giỏ hàng", Width = 140, Height = 38 };
            btnCheckout.Click += btnCheckout_Click;
            btnClearCart.Click += (_, _) => ResetCart();
            controls.Controls.AddRange([btnCheckout, btnClearCart]);
            layout.Controls.Add(controls, 0, 2);
            layout.SetColumnSpan(controls, 2);
            Controls.Add(layout);
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.F9) btnCheckout.PerformClick(); };
        }

        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
            e.SuppressKeyPress = true;
            var barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                response.EnsureSuccessStatusCode();
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product is null) throw new InvalidOperationException("Phản hồi sản phẩm không hợp lệ.");
                var existing = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
                if (existing is not null) existing.Quantity++;
                else _cart.Add(new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });
                RefreshCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            var phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var customer = customers?.FirstOrDefault(candidate => candidate.PhoneNumber == phone);
                lblCustomerName.Text = customer is null ? "Không tìm thấy KH" : $"{customer.CustomerName} ({customer.MembershipRank} - {customer.RewardPoints} điểm)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCart()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            if (dgvCart.Columns[nameof(CartItemDto.ProductId)] is not null)
                dgvCart.Columns[nameof(CartItemDto.ProductId)].HeaderText = "Mã SP";
            if (dgvCart.Columns[nameof(CartItemDto.ProductName)] is not null)
                dgvCart.Columns[nameof(CartItemDto.ProductName)].HeaderText = "Tên sản phẩm";
            if (dgvCart.Columns[nameof(CartItemDto.UnitPrice)] is not null)
            {
                dgvCart.Columns[nameof(CartItemDto.UnitPrice)].HeaderText = "Đơn giá";
                dgvCart.Columns[nameof(CartItemDto.UnitPrice)].DefaultCellStyle.Format = "N0";
            }
            if (dgvCart.Columns[nameof(CartItemDto.TotalPrice)] is not null)
            {
                dgvCart.Columns[nameof(CartItemDto.TotalPrice)].HeaderText = "Thành tiền";
                dgvCart.Columns[nameof(CartItemDto.TotalPrice)].DefaultCellStyle.Format = "N0";
            }
            var total = _cart.Sum(item => item.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            var total = _cart.Sum(item => item.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text.Trim(), out var cash))
            {
                var change = cash - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var request = new
            {
                CustomerPhone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ? null : txtCustomerPhone.Text.Trim(),
                PaymentMethod = "Tiền mặt",
                Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
            };

            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.PostAsJsonAsync("orders/checkout", request);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<CheckoutResultDto>();
                    MessageBox.Show(result is null ? "Thanh toán thành công và đã lưu hóa đơn!" : $"Thanh toán thành công! Hóa đơn {result.OrderCode}, tổng {result.TotalAmount:N0} đ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetCart();
                }
                else
                {
                    MessageBox.Show($"Thanh toán thất bại:\n{await response.Content.ReadAsStringAsync()}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetCart()
        {
            _cart.Clear();
            RefreshCart();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
        }

        private sealed class CheckoutResultDto
        {
            public string OrderCode { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
        }
    }
}
