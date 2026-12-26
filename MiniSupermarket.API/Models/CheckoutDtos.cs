using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class CartItemCheckoutDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 1000000)]
    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
}

public class CheckoutRequestDto
{
    [Required]
    [StringLength(50)]
    public string CashierUsername { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    [StringLength(30)]
    public string? PaymentMethod { get; set; } = "Tiền mặt";

    [Required]
    [MinLength(1)]
    public List<CartItemCheckoutDto> Items { get; set; } = [];
}
