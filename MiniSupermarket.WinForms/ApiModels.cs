namespace MiniSupermarket.WinForms
{
    internal sealed class CustomerDto
    {
        public CustomerDto()
        {
        }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = string.Empty;
    }

    internal sealed class CategoryDto
    {
        public CategoryDto()
        {
        }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
