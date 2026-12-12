using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM (In-Memory)
        private static readonly List<Customer> _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901234567", Address = "Quận 1, TP.HCM", RewardPoints = 1200, MembershipRank = "Kim cương" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0912345678", Address = "Quận 3, TP.HCM", RewardPoints = 650, MembershipRank = "Vàng" },
            new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Nam", PhoneNumber = "0987654321", Address = "Quận Bình Thạnh, TP.HCM", RewardPoints = 220, MembershipRank = "Bạc" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Minh Thư", PhoneNumber = "0933445566", Address = "TP. Thủ Đức", RewardPoints = 50, MembershipRank = "Thành viên" }
        };

        // Hàm nghiệp vụ nội bộ: Tự động tính hạng thẻ dựa trên điểm tích lũy
        private string CalculateRank(int points)
        {
            if (points >= 1000) return "Kim cương";
            if (points >= 500) return "Vàng";
            if (points >= 100) return "Bạc";
            return "Thành viên";
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng (GET /api/customers)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. READ: Lấy chi tiết khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại!" });
            }

            var result = _customers
                .Where(c => c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || c.PhoneNumber.Contains(keyword))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và Số điện thoại không được để trống!" });
            }

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c => c.PhoneNumber == newCustomer.PhoneNumber.Trim()))
            {
                return BadRequest(new { message = "Số điện thoại này đã được đăng ký!" });
            }

            newCustomer.CustomerId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            newCustomer.MembershipRank = CalculateRank(newCustomer.RewardPoints);

            _customers.Add(newCustomer);

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin & điểm tích lũy khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            // Kiểm tra trùng SĐT với khách hàng khác
            if (_customers.Any(c => c.PhoneNumber == updateCustomer.PhoneNumber.Trim() && c.CustomerId != id))
            {
                return BadRequest(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber.Trim();
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = CalculateRank(updateCustomer.RewardPoints); // Tự động cập nhật lại hạng

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }
    }
}