using System.ComponentModel.DataAnnotations;

namespace LinQinShop.Models
{
    public class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        [Required]
        public string TenNV { get; set; } = string.Empty;

        public string? SDT { get; set; }

        public decimal Luong { get; set; }

        public ICollection<HoaDon>? HoaDons { get; set; }
    }
}
