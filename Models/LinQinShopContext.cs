using Microsoft.EntityFrameworkCore;

namespace LinQinShop.Models
{
    public class LinQinShopContext : DbContext
    {
        public LinQinShopContext(DbContextOptions<LinQinShopContext> options)
            : base(options)
        {
        }

        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHD> ChiTietHDs { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
            modelBuilder.Entity<KhachHang>().ToTable("KhachHang");
            modelBuilder.Entity<DanhMuc>().ToTable("DanhMuc");
            modelBuilder.Entity<SanPham>().ToTable("SanPham");
            modelBuilder.Entity<HoaDon>().ToTable("HoaDon");
            modelBuilder.Entity<ChiTietHD>().ToTable("ChiTietHD");
            modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan");

            // Khóa chính tổng hợp cho ChiTietHD
            modelBuilder.Entity<ChiTietHD>()
                .HasKey(c => new { c.MaHD, c.MaSP });
        }
    }
}
