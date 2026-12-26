using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UsersController(SupermarketDbContext dbContext) : ControllerBase
{
    private static readonly string[] ValidRoles = ["Admin", "Cashier", "Warehouse"];

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .OrderBy(user => user.UserId)
            .Select(user => new
            {
                user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive,
                user.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        var username = request.Username.Trim();
        if (!ValidRoles.Contains(request.Role))
            return BadRequest(new { message = "Vai trò chỉ được là Admin, Cashier hoặc Warehouse." });

        if (await dbContext.Users.AnyAsync(user => user.Username == username))
            return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });

        var user = new User
        {
            Username = username,
            PasswordHash = AuthController.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Role = request.Role,
            IsActive = true,
            CreatedAt = DateTime.Now
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new
        {
            user.UserId,
            user.Username,
            user.FullName,
            user.Role,
            user.IsActive,
            user.CreatedAt
        });
    }

    [HttpPut("{id}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request)
    {
        var user = await dbContext.Users.FindAsync(id);
        if (user is null)
            return NotFound(new { message = "Không tìm thấy tài khoản!" });

        user.PasswordHash = AuthController.HashPassword(request.NewPassword);
        await dbContext.SaveChangesAsync();
        return Ok(new { message = "Đặt lại mật khẩu thành công." });
    }

    [HttpPatch("{id}/toggle-active")]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var user = await dbContext.Users.FindAsync(id);
        if (user is null)
            return NotFound(new { message = "Không tìm thấy tài khoản!" });

        if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Không thể tự khóa chính tài khoản đang đăng nhập!" });

        user.IsActive = !user.IsActive;
        await dbContext.SaveChangesAsync();
        return Ok(new { user.UserId, user.IsActive });
    }

    public sealed class CreateUserRequest
    {
        [Required, StringLength(50)]
        public string Username { get; init; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; init; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; init; } = string.Empty;

        [Required]
        public string Role { get; init; } = "Cashier";
    }

    public sealed class ResetPasswordRequest
    {
        [Required, MinLength(6)]
        public string NewPassword { get; init; } = string.Empty;
    }
}
