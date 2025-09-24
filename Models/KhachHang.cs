using System.ComponentModel.DataAnnotations;

namespace LinQinShop.Models
{
    public class KhachHang
    {
        [Key]
        public int MaKH { get; set; }

        [Required]
        public string TenKH { get; set; } = string.Empty;

        public string? SDT { get; set; }

        public string? Email { get; set; }

        public string? DiaChi { get; set; }

        public ICollection<HoaDon>? HoaDons { get; set; }
    }
}
