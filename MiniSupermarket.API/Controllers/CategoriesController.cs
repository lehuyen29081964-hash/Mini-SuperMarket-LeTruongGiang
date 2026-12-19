using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController(SupermarketDbContext dbContext) : ControllerBase
    {
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Truy cập thành công trang Quản trị (Admin Dashboard)."
            });
        }

        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Truy cập thành công khu vực bán hàng (Staff POS)."
            });
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await dbContext.Categories.AsNoTracking().ToListAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await dbContext.Categories.FindAsync(id);
            return category is null
                ? NotFound(new { message = "Không tìm thấy nhóm hàng!" })
                : Ok(category);
        }

        [HttpGet("search")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            var categories = await dbContext.Categories
                .AsNoTracking()
                .Where(category => category.CategoryName.Contains(keyword))
                .ToListAsync();
            return Ok(categories);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Category newCategory)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (string.IsNullOrWhiteSpace(newCategory.CategoryName))
            {
                return BadRequest(new { message = "Tên không được trống!" });
            }

            dbContext.Categories.Add(newCategory);
            await dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCategory)
        {
            var category = await dbContext.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            category.CategoryName = updateCategory.CategoryName;
            category.Description = updateCategory.Description;
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await dbContext.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            dbContext.Categories.Remove(category);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
