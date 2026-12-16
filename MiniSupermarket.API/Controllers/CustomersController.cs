using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM (In-Memory)
        private static readonly List<Customer> _customers = new()
        {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901234567", Address = "Quận 1, TP.HCM", RewardPoints = 1200, MembershipRank = "Bạch Kim" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0912345678", Address = "Quận 3, TP.HCM", RewardPoints = 650, MembershipRank = "Vàng" },
            new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Nam", PhoneNumber = "0987654321", Address = "Quận Bình Thạnh, TP.HCM", RewardPoints = 220, MembershipRank = "Bạc" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Minh Thư", PhoneNumber = "0933445566", Address = "TP. Thủ Đức", RewardPoints = 50, MembershipRank = "Chuẩn" }
        };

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

            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            if (_customers.Any(c => c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã được đăng ký!" });
            }

            newCustomer.CustomerId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;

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

            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();
            if (_customers.Any(c => c.PhoneNumber == updateCustomer.PhoneNumber && c.CustomerId != id))
            {
                return Conflict(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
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