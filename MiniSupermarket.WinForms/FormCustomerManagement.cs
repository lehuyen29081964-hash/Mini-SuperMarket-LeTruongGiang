using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7243/api/")
        };

        public FormCustomerManagement()
        {
            InitializeComponent();
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers ?? new List<CustomerDto>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                MessageBox.Show($"Không thể tải khách hàng từ API: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells[nameof(CustomerDto.CustomerId)].Value?.ToString() ?? string.Empty;
            txtCustomerName.Text = row.Cells[nameof(CustomerDto.CustomerName)].Value?.ToString() ?? string.Empty;
            txtPhoneNumber.Text = row.Cells[nameof(CustomerDto.PhoneNumber)].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells[nameof(CustomerDto.Address)].Value?.ToString() ?? string.Empty;
            txtRewardPoints.Text = row.Cells[nameof(CustomerDto.RewardPoints)].Value?.ToString() ?? "0";
            cboMembershipRank.Text = row.Cells[nameof(CustomerDto.MembershipRank)].Value?.ToString() ?? "Chuẩn";
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryBuildCustomer(out var customer))
            {
                return;
            }

            try
            {
                using var response = await _client.PostAsJsonAsync("customers", customer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    await ShowRequestErrorAsync("Thêm khách hàng thất bại", response);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryBuildCustomer(out var customer))
            {
                return;
            }

            customer.CustomerId = id;
            try
            {
                using var response = await _client.PutAsJsonAsync($"customers/{id}", customer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    await ShowRequestErrorAsync("Cập nhật khách hàng thất bại", response);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using var response = await _client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    await ShowRequestErrorAsync("Xóa khách hàng thất bại", response);
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                ShowConnectionError(ex);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                var result = await _client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result ?? new List<CustomerDto>();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                MessageBox.Show($"Không thể tìm khách hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryBuildCustomer(out CustomerDto customer)
        {
            customer = new CustomerDto();
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            {
                MessageBox.Show("Tên khách hàng và số điện thoại không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtRewardPoints.Text, out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            customer = new CustomerDto
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
            };
            return true;
        }

        private static async Task ShowRequestErrorAsync(string message, HttpResponseMessage response)
        {
            string details = await response.Content.ReadAsStringAsync();
            MessageBox.Show($"{message}. Mã trạng thái: {(int)response.StatusCode} ({response.StatusCode}).\n{details}", "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowConnectionError(Exception ex)
        {
            MessageBox.Show($"Không thể kết nối đến API: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
