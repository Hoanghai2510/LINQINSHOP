using System.ComponentModel.DataAnnotations;

namespace LinQinShop.Models
{
    public class TaiKhoan
    {
        [Key]
        public int MaTK { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được bỏ trống")]
        [StringLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được bỏ trống")]
        [StringLength(100)]
        public string MatKhau { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string VaiTro { get; set; } = "User"; // Admin hoặc User
    }
}