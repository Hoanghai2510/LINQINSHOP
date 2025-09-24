using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace LinQinShop.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new LinQinShopContext(
                serviceProvider.GetRequiredService<Microsoft.EntityFrameworkCore.DbContextOptions<LinQinShopContext>>());

            if (context.SanPhams.Any()) return; // đã seed

            // Thêm các danh mục mẫu
            var dm1 = new DanhMuc { TenDM = "Áo" };
            var dm2 = new DanhMuc { TenDM = "Quần" };
            var dm3 = new DanhMuc { TenDM = "Áo khoác" };
            var dm4 = new DanhMuc { TenDM = "Đầm" };
            context.DanhMucs.AddRange(dm1, dm2, dm3, dm4);
            context.SaveChanges();

            // Tạo 40 sản phẩm mẫu
            for (int i = 1; i <= 40; i++)
            {
                var dm = (i % 4) + 1 == 1 ? dm1 : (i % 4) + 1 == 2 ? dm2 : (i % 4) + 1 == 3 ? dm3 : dm4;
                var sp = new SanPham
                {
                    TenSP = $"Sản phẩm {i} - {(dm == dm1 ? "Áo" : dm == dm2 ? "Quần" : dm == dm3 ? "Áo khoác" : "Đầm")}",
                    TonKho = 10 + (i % 7),
                    KichThuoc = (i % 3 == 0) ? "S" : (i % 3 == 1) ? "M" : "L",
                    MauSac = i % 2 == 0 ? "Đen" : "Trắng",
                    Gia = 150000 + (i * 2500),
                    MoTa = $"Mô tả sản phẩm {i}: Chất liệu thoáng mát, form chuẩn, phù hợp nhiều độ tuổi.",
                    HinhAnh = $"/images/product{i % 12 + 1}.jpg",
                    MaDM = dm.MaDM
                };
                context.SanPhams.Add(sp);
            }

            // Thêm tài khoản admin - SỬA LỖI Ở ĐÂY
            context.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = "admin",
                MatKhau = "admin123",
                VaiTro = "Admin"  // Sửa từ Quyen thành VaiTro
            });

            context.SaveChanges();
        }
    }
}