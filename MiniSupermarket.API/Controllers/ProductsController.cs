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
    public class ProductsController(SupermarketDbContext dbContext) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await dbContext.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .ToListAsync();
            return Ok(products);
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var trimmed = barcode.Trim();
            var product = await dbContext.Products
                .AsNoTracking()
                .Include(item => item.Category)
                .FirstOrDefaultAsync(item => item.Barcode == trimmed);

            return product is null
                ? NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" })
                : Ok(product);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await dbContext.Products
                .AsNoTracking()
                .Include(item => item.Category)
                .FirstOrDefaultAsync(item => item.ProductId == id);

            return product is null
                ? NotFound(new { message = "Không tìm thấy sản phẩm!" })
                : Ok(product);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            var products = await dbContext.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.ProductName.Contains(keyword) || product.Barcode.Contains(keyword))
                .ToListAsync();
            return Ok(products);
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var products = await dbContext.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.CategoryId == categoryId)
                .ToListAsync();
            return Ok(products);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct)
        {
            if (!await dbContext.Categories.AnyAsync(category => category.CategoryId == newProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            newProduct.Category = null;
            dbContext.Products.Add(newProduct);
            await dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, newProduct);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProduct)
        {
            var product = await dbContext.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            if (!await dbContext.Categories.AnyAsync(category => category.CategoryId == updateProduct.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            product.Barcode = updateProduct.Barcode;
            product.ProductName = updateProduct.ProductName;
            product.Price = updateProduct.Price;
            product.StockQuantity = updateProduct.StockQuantity;
            product.CategoryId = updateProduct.CategoryId;
            await dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await dbContext.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
