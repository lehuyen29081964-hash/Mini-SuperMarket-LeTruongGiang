using System.Drawing;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormProductManagement : Form
    {
        private readonly TextBox txtSearchBarcode = new();
        private readonly ComboBox cboFilterCategory = new();
        private readonly DataGridView dgvProducts = new();
        private readonly TextBox txtId = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductName = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly NumericUpDown nudStock = new();
        private readonly ComboBox cboCategory = new();
        private List<CategoryDto> _categories = [];

        public FormProductManagement()
        {
            InitializeLayout();
            Load += FormProductManagement_Load;
            dgvProducts.CellClick += dgvProducts_CellClick;
        }

        private void InitializeLayout()
        {
            Text = "Quản lý sản phẩm và kho";
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(245, 247, 250);
            Padding = new Padding(16);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 172));
            var search = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            txtSearchBarcode.Width = 300;
            txtSearchBarcode.PlaceholderText = "Tên sản phẩm hoặc mã vạch";
            cboFilterCategory.Width = 220;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            var btnSearch = CreateButton("Tìm kiếm");
            var btnLoad = CreateButton("Tải lại");
            btnSearch.Click += btnSearch_Click;
            btnLoad.Click += async (_, _) => await LoadProductsAsync();
            search.Controls.AddRange([txtSearchBarcode, cboFilterCategory, btnSearch, btnLoad]);
            root.Controls.Add(search, 0, 0);

            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            root.Controls.Add(dgvProducts, 0, 1);

            var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3, Padding = new Padding(0, 10, 0, 0) };
            for (var index = 0; index < 4; index++) editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            for (var index = 0; index < 3; index++) editor.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            txtId.ReadOnly = true;
            txtId.PlaceholderText = "Mã SP";
            txtBarcode.PlaceholderText = "Mã vạch";
            txtProductName.PlaceholderText = "Tên sản phẩm";
            nudPrice.Maximum = 100000000;
            nudPrice.ThousandsSeparator = true;
            nudPrice.DecimalPlaces = 0;
            nudStock.Maximum = 1000000;
            nudStock.ThousandsSeparator = true;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            editor.Controls.Add(txtId, 0, 0);
            editor.Controls.Add(txtBarcode, 1, 0);
            editor.Controls.Add(txtProductName, 2, 0);
            editor.Controls.Add(nudPrice, 3, 0);
            editor.Controls.Add(nudStock, 0, 1);
            editor.Controls.Add(cboCategory, 1, 1);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            var btnAdd = CreateButton("Thêm");
            var btnUpdate = CreateButton("Cập nhật");
            var btnDelete = CreateButton("Xóa");
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            if (!SessionManager.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }
            buttons.Controls.AddRange([btnAdd, btnUpdate, btnDelete]);
            editor.Controls.Add(buttons, 2, 1);
            editor.SetColumnSpan(buttons, 2);
            root.Controls.Add(editor, 0, 2);
            Controls.Add(root);
        }

        private static Button CreateButton(string text) => new() { Text = text, AutoSize = true, Height = 34, Margin = new Padding(6, 3, 6, 3), Cursor = Cursors.Hand };

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                _categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];
                cboCategory.DataSource = _categories.ToList();
                cboCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboCategory.ValueMember = nameof(CategoryDto.CategoryId);
                var filters = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filters.AddRange(_categories);
                cboFilterCategory.DataSource = filters;
                cboFilterCategory.DisplayMember = nameof(CategoryDto.CategoryName);
                cboFilterCategory.ValueMember = nameof(CategoryDto.CategoryId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync(string endpoint = "products")
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                var products = await client.GetFromJsonAsync<List<ProductDto>>(endpoint) ?? [];
                BindProducts(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindProducts(List<ProductDto> products)
        {
            dgvProducts.DataSource = products;
            SetColumn("ProductId", "Mã SP");
            SetColumn("Barcode", "Mã vạch");
            SetColumn("ProductName", "Tên sản phẩm");
            SetColumn("Price", "Đơn giá", "N0");
            SetColumn("StockQuantity", "Tồn kho");
            SetColumn("CategoryName", "Nhóm hàng");
            if (dgvProducts.Columns["Category"] is not null) dgvProducts.Columns["Category"].Visible = false;
            if (dgvProducts.Columns["CategoryId"] is not null) dgvProducts.Columns["CategoryId"].Visible = false;
        }

        private void SetColumn(string name, string header, string? format = null)
        {
            if (dgvProducts.Columns[name] is null) return;
            dgvProducts.Columns[name].HeaderText = header;
            if (format is not null) dgvProducts.Columns[name].DefaultCellStyle.Format = format;
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            var keyword = txtSearchBarcode.Text.Trim();
            if (!string.IsNullOrEmpty(keyword))
            {
                await LoadProductsAsync($"products/search?keyword={Uri.EscapeDataString(keyword)}");
                return;
            }

            if (cboFilterCategory.SelectedValue is int categoryId && categoryId > 0)
            {
                await LoadProductsAsync($"products/by-category/{categoryId}");
                return;
            }
            await LoadProductsAsync();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells[nameof(ProductDto.ProductId)].Value?.ToString() ?? string.Empty;
            txtBarcode.Text = row.Cells[nameof(ProductDto.Barcode)].Value?.ToString() ?? string.Empty;
            txtProductName.Text = row.Cells[nameof(ProductDto.ProductName)].Value?.ToString() ?? string.Empty;
            nudPrice.Value = Math.Min(nudPrice.Maximum, Convert.ToDecimal(row.Cells[nameof(ProductDto.Price)].Value ?? 0));
            nudStock.Value = Math.Min(nudStock.Maximum, Convert.ToDecimal(row.Cells[nameof(ProductDto.StockQuantity)].Value ?? 0));
            if (row.Cells[nameof(ProductDto.CategoryId)].Value is int categoryId) cboCategory.SelectedValue = categoryId;
        }

        private object CreateProductRequest(int? id = null) => new
        {
            ProductId = id ?? 0,
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = cboCategory.SelectedValue is int categoryId ? categoryId : 0
        };

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cboCategory.SelectedValue is not int categoryId || categoryId <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await SendProductRequestAsync("POST", "products", CreateProductRequest());
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await SendProductRequestAsync("PUT", $"products/{id}", CreateProductRequest(id));
        }

        private async Task SendProductRequestAsync(string method, string endpoint, object payload)
        {
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = method == "POST"
                    ? await client.PostAsJsonAsync(endpoint, payload)
                    : await client.PutAsJsonAsync(endpoint, payload);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể lưu sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await LoadProductsAsync();
                MessageBox.Show(method == "POST" ? "Thêm sản phẩm thành công." : "Cập nhật sản phẩm thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var id)) return;
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using var client = SessionManager.CreateAuthenticatedClient();
                using var response = await client.DeleteAsync($"products/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể xóa sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await LoadProductsAsync();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }
    }
}
