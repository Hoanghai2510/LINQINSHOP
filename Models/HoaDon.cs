using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LinQinShop.Models
{
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        public DateTime NgayLap { get; set; } = DateTime.Now;

        public decimal TongTien { get; set; }

        [ForeignKey("NhanVien")]
        public int? MaNV { get; set; }
        public NhanVien? NhanVien { get; set; }

        [ForeignKey("KhachHang")]
        public int? MaKH { get; set; }
        public KhachHang? KhachHang { get; set; }

        public ICollection<ChiTietHD>? ChiTietHDs { get; set; }
    }
}
