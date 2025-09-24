using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinQinShop.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required]
        public string TenSP { get; set; } = string.Empty;

        public int TonKho { get; set; }

        public string? KichThuoc { get; set; }

        public string? MauSac { get; set; }

        public decimal Gia { get; set; }

        public string? MoTa { get; set; }

        public string? HinhAnh { get; set; }

        [ForeignKey("DanhMuc")]
        public int MaDM { get; set; }
        public DanhMuc? DanhMuc { get; set; }

        public ICollection<ChiTietHD>? ChiTietHDs { get; set; }
    }
}
