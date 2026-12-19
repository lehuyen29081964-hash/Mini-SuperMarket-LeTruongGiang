using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController(SupermarketDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await dbContext.Customers.AsNoTracking().ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await dbContext.Customers.FindAsync(id);
            return customer is null
                ? NotFound(new { message = "Không tìm thấy khách hàng!" })
                : Ok(customer);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại!" });
            }

            var customers = await dbContext.Customers
                .AsNoTracking()
                .Where(customer => customer.CustomerName.Contains(keyword) || customer.PhoneNumber.Contains(keyword))
                .ToListAsync();
            return Ok(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            if (await dbContext.Customers.AnyAsync(customer => customer.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã được đăng ký!" });
            }

            dbContext.Customers.Add(newCustomer);
            await dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await dbContext.Customers.FindAsync(id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            updateCustomer.PhoneNumber = updateCustomer.PhoneNumber.Trim();
            if (await dbContext.Customers.AnyAsync(existingCustomer =>
                    existingCustomer.PhoneNumber == updateCustomer.PhoneNumber && existingCustomer.CustomerId != id))
            {
                return Conflict(new { message = "Số điện thoại đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await dbContext.Customers.FindAsync(id);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            dbContext.Customers.Remove(customer);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
