using System.ComponentModel.DataAnnotations.Schema;

namespace LinQinShop.Models
{
    public class ChiTietHD
    {
        public int MaHD { get; set; }
        public HoaDon? HoaDon { get; set; }

        public int MaSP { get; set; }
        public SanPham? SanPham { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuong { get; set; }
    }
}
