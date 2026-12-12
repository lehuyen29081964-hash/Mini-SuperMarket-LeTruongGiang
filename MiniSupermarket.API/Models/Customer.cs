namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thành viên trong siêu thị mini
    public class Customer
    {
        // Mã định danh khách hàng (Khóa chính)
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (Bắt buộc)
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ & tích điểm (Bắt buộc)
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (Có thể để trống)
        public string? Address { get; set; }

        // Điểm tích lũy hiện tại (Mặc định 0 điểm)
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (Thành viên, Bạc, Vàng, Kim cương)
        public string MembershipRank { get; set; } = "Thành viên";
    }
}