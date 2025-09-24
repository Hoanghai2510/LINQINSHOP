using System.ComponentModel.DataAnnotations;

namespace LinQinShop.Models
{
    public class DanhMuc
    {
        [Key]
        public int MaDM { get; set; }

        [Required]
        public string TenDM { get; set; } = string.Empty;

        public ICollection<SanPham>? SanPhams { get; set; }
    }
}
