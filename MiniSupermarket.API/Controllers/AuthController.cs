using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MiniSupermarket.API.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var role = request.Username switch
        {
            "admin" when request.Password == "123456" => "Admin",
            "cashier" when request.Password == "123456" => "Cashier",
            _ => null
        };

        if (role is null)
        {
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng." });
        }

        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Cấu hình Jwt:Issuer chưa được thiết lập.");
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Cấu hình Jwt:Key chưa được thiết lập.");
        var expiresAt = DateTime.UtcNow.AddHours(2);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, role)
        };
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: issuer,
            claims: claims,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        return Ok(new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(token),
            tokenType = "Bearer",
            expiresAt
        });
    }

    public sealed class LoginRequest
    {
        [Required]
        public string Username { get; init; } = string.Empty;

        [Required]
        public string Password { get; init; } = string.Empty;
    }
}
