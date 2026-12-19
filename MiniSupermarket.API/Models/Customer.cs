using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thành viên trong siêu thị mini
    [Table("Customers")]
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        [Column(TypeName = "varchar(15)")]
        [RegularExpression(@"^0\d{9}$")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        public int RewardPoints { get; set; } = 0;

        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";

        [JsonIgnore]
        public virtual ICollection<Order>? Orders { get; set; }
    }
}