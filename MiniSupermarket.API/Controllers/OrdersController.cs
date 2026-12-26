using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController(SupermarketDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.Customer)
            .OrderByDescending(order => order.OrderDate)
            .Select(order => new
            {
                order.OrderId,
                order.OrderCode,
                order.OrderDate,
                CashierName = order.User != null ? order.User.FullName : string.Empty,
                CustomerName = order.Customer != null ? order.Customer.CustomerName : "Khách vãng lai",
                order.TotalAmount,
                order.PaymentMethod,
                order.Status
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("details")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> GetAllOrderDetails([FromQuery] string? keyword)
    {
        var query = dbContext.OrderDetails
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var trimmedKeyword = keyword.Trim();
            query = query.Where(detail =>
                (detail.Order != null && detail.Order.OrderCode.Contains(trimmedKeyword)) ||
                (detail.Product != null && detail.Product.ProductName.Contains(trimmedKeyword)));
        }

        var details = await query
            .OrderByDescending(detail => detail.OrderDetailId)
            .Select(detail => new
            {
                detail.OrderDetailId,
                detail.OrderId,
                OrderCode = detail.Order != null ? detail.Order.OrderCode : string.Empty,
                OrderDate = detail.Order != null ? (DateTime?)detail.Order.OrderDate : null,
                detail.ProductId,
                ProductName = detail.Product != null ? detail.Product.ProductName : string.Empty,
                detail.Quantity,
                detail.UnitPrice,
                detail.SubTotal
            })
            .ToListAsync();

        return Ok(details);
    }

    [HttpGet("{orderId:int}/details")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        var details = await dbContext.OrderDetails
            .AsNoTracking()
            .Include(detail => detail.Product)
            .Where(detail => detail.OrderId == orderId)
            .Select(detail => new
            {
                detail.OrderDetailId,
                detail.OrderId,
                detail.ProductId,
                ProductName = detail.Product != null ? detail.Product.ProductName : string.Empty,
                detail.Quantity,
                detail.UnitPrice,
                detail.SubTotal
            })
            .ToListAsync();

        return Ok(details);
    }

    [HttpPost("checkout")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        if (request.Items.Count == 0)
            return BadRequest(new { message = "Giỏ hàng đang trống!" });

        if (request.Items.Any(item => item.Quantity <= 0))
            return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0." });

        var currentUsername = User.Identity?.Name;
        var user = await dbContext.Users.FirstOrDefaultAsync(candidate => candidate.Username == currentUsername && candidate.IsActive);
        if (user is null)
            return Unauthorized(new { message = "Không xác định được nhân viên đăng nhập hoặc tài khoản đã bị khóa." });

        Customer? customer = null;
        if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            var phone = request.CustomerPhone.Trim();
            customer = await dbContext.Customers.FirstOrDefaultAsync(candidate => candidate.PhoneNumber == phone);
            if (customer is null)
                return BadRequest(new { message = "Không tìm thấy khách hàng theo số điện thoại này." });
        }

        var groupedItems = request.Items
            .GroupBy(item => item.ProductId)
            .Select(group => new { ProductId = group.Key, Quantity = group.Sum(item => item.Quantity) })
            .ToList();

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        var details = new List<OrderDetail>();
        decimal totalAmount = 0m;

        foreach (var item in groupedItems)
        {
            var product = await dbContext.Products.FindAsync(item.ProductId);
            if (product is null)
                return BadRequest(new { message = $"Sản phẩm ID = {item.ProductId} không tồn tại." });

            if (product.StockQuantity < item.Quantity)
                return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho." });

            product.StockQuantity -= item.Quantity;
            var subTotal = product.Price * item.Quantity;
            totalAmount += subTotal;

            details.Add(new OrderDetail
            {
                ProductId = product.ProductId,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                SubTotal = subTotal
            });
        }

        var orderCode = await CreateOrderCodeAsync();
        var order = new Order
        {
            OrderCode = orderCode,
            OrderDate = DateTime.Now,
            UserId = user.UserId,
            CustomerId = customer?.CustomerId,
            TotalAmount = totalAmount,
            PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod.Trim(),
            Status = "Hoàn thành",
            OrderDetails = details
        };

        if (customer is not null)
            customer.RewardPoints += (int)(totalAmount / 10000m);

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(new
        {
            order.OrderId,
            order.OrderCode,
            order.TotalAmount,
            order.OrderDate,
            CustomerName = customer?.CustomerName ?? "Khách vãng lai"
        });
    }

    [HttpGet("quick-report")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
    {
        var targetDate = (date ?? DateTime.Today).Date;
        var nextDate = targetDate.AddDays(1);
        var ordersQuery = dbContext.Orders
            .AsNoTracking()
            .Where(order => order.OrderDate >= targetDate && order.OrderDate < nextDate);

        var totalOrders = await ordersQuery.CountAsync();
        var totalRevenue = totalOrders == 0 ? 0m : await ordersQuery.SumAsync(order => order.TotalAmount);
        var bestSeller = await dbContext.OrderDetails
            .AsNoTracking()
            .Where(detail => detail.Order!.OrderDate >= targetDate && detail.Order.OrderDate < nextDate)
            .GroupBy(detail => new { detail.ProductId, detail.Product!.ProductName })
            .Select(group => new { group.Key.ProductName, TotalQty = group.Sum(detail => detail.Quantity) })
            .OrderByDescending(item => item.TotalQty)
            .FirstOrDefaultAsync();

        return Ok(new
        {
            ReportDate = targetDate.ToString("yyyy-MM-dd"),
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            BestSeller = bestSeller is null ? "Chưa có dữ liệu" : $"{bestSeller.ProductName} ({bestSeller.TotalQty} SP)"
        });
    }

    private async Task<string> CreateOrderCodeAsync()
    {
        string orderCode;
        do
        {
            orderCode = $"HD{DateTime.Now:yyyyMMddHHmmssfff}{Random.Shared.Next(1000, 10000)}";
        }
        while (await dbContext.Orders.AnyAsync(order => order.OrderCode == orderCode));

        return orderCode;
    }

    public sealed class CheckoutRequest
    {
        public string? CustomerPhone { get; init; }
        public string? PaymentMethod { get; init; }

        [Required]
        public List<CheckoutItem> Items { get; init; } = [];
    }

    public sealed class CheckoutItem
    {
        public int ProductId { get; init; }
        public int Quantity { get; init; }
    }
}
