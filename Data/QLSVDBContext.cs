using APIQLSinhVien.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace APIQLSinhVien.Data
{
    public class QLSVDBContext : DbContext
    {
        public QLSVDBContext(DbContextOptions<QLSVDBContext> options) : base(options) { }

        public DbSet<PhanQuyen> PhanQuyens { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<Khoa> Khoas { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<GiangVien> GiangViens { get; set; }
        public DbSet<HocPhan> HocPhans { get; set; }
        public DbSet<HocKy> HocKys { get; set; }
        public DbSet<LopHocPhan> LopHocPhans { get; set; }
        public DbSet<KetQuaHocTap> KetQuaHocTap { get; set; }

        public DbSet<TietHoc> TietHocs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LopHocPhan>()
                .HasOne(lhp => lhp.GiangVien)
                .WithMany(gv => gv.LopHocPhans)
                .HasForeignKey(lhp => lhp.TenDangNhapGV)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LopHocPhan>()
                .HasOne(lhp => lhp.HocKy)
                .WithMany(hk => hk.LopHocPhans)
                .HasForeignKey(lhp => lhp.MaHocKy)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LopHocPhan>()
                .HasOne(lhp => lhp.HocPhan)
                .WithMany(hp => hp.LopHocPhans)
                .HasForeignKey(lhp => lhp.MaHP)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LopHocPhan>()
                .HasOne(lhp => lhp.TietHoc)
                .WithMany(th => th.LopHocPhans)
                .HasForeignKey(lhp => lhp.TietHocId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LopHocPhan>()
                .HasKey(lhp => new { lhp.MaLopHocPhan, lhp.MaHocKy });

            modelBuilder.Entity<KetQuaHocTap>()
                .HasKey(k => new { k.TenDangNhapSV, k.MaLopHocPhan, k.MaHocKy });

            modelBuilder.Entity<KetQuaHocTap>()
                .HasOne(k => k.LopHocPhan)
                .WithMany(l => l.KetQuaHocTaps)
                .HasForeignKey(k => new { k.MaLopHocPhan, k.MaHocKy });

            modelBuilder.Entity<PhanQuyen>().HasData(
                new PhanQuyen { Id = 1, TenQuyen = "Admin" },
                new PhanQuyen { Id = 2, TenQuyen = "GiangVien" },
                new PhanQuyen { Id = 3, TenQuyen = "SinhVien" }
            );


            modelBuilder.Entity<Khoa>().HasData(
                new Khoa
                {
                    Makhoa = "CNTT",
                    TenKhoa = "Công nghệ thông tin",
                    NgayThanhLap = new DateTime(1999, 5, 14),
                    NgayKetThuc = null,
                    TrangThai = true
                },
                new Khoa
                {
                    Makhoa = "DT",
                    TenKhoa = "Điện tử",
                    NgayThanhLap = new DateTime(2001, 9, 15),
                    NgayKetThuc = null,
                    TrangThai = true
                }
            );


            modelBuilder.Entity<HocKy>().HasData(
                new HocKy
                {
                    MaHocKy = "HK24-25-1",
                    NamHoc = "2024-2025",
                    HocKySo = 1,
                    NgayBatDauHocKy = new DateTime(2024, 9, 1),
                    NgayKetThucHocKy = new DateTime(2025, 2, 28), 
                    TrangThai = true
                },
                new HocKy
                {
                    MaHocKy = "HK24-25-2",
                    NamHoc = "2024-2025",
                    HocKySo = 2,
                    NgayBatDauHocKy = new DateTime(2025, 3, 1),
                    NgayKetThucHocKy = new DateTime(2025, 7, 31),
                    TrangThai = true
                }
            );

            var days = new Dictionary<string, DayOfWeek>
            {
                ["T2"] = DayOfWeek.Monday,
                ["T3"] = DayOfWeek.Tuesday,
                ["T4"] = DayOfWeek.Wednesday,
                ["T5"] = DayOfWeek.Thursday,
                ["T6"] = DayOfWeek.Friday,
                ["T7"] = DayOfWeek.Saturday,
                ["CN"] = DayOfWeek.Sunday
            };

            var slotConfigs = new[]
            {
                ("12", 1,  2,  new TimeSpan(7,  0,  0),  new TimeSpan(8,  30, 0)),
                ("34", 3,  4,  new TimeSpan(9,  0,  0),  new TimeSpan(10, 30, 0)),
                ("35", 3,  5,  new TimeSpan(9,  0,  0),  new TimeSpan(12, 10, 0)),
                ("67", 6,  7,  new TimeSpan(13, 0,  0),  new TimeSpan(14, 40, 0)),
                ("89", 8,  9,  new TimeSpan(15, 0,  0),  new TimeSpan(16, 40, 0)),
                ("810",8, 10, new TimeSpan(15, 0,  0),  new TimeSpan(18, 20, 0)),
                ("1112",11,12,new TimeSpan(18, 30, 0),  new TimeSpan(20, 20, 0)),
                ("1113",11,13,new TimeSpan(18, 30, 0),  new TimeSpan(21, 10, 0))
            };

            var allTietHoc = days
                .SelectMany(day => slotConfigs
                    .Select(cfg => new TietHoc
                    {
                        Id = $"{day.Key}_{cfg.Item1}",
                        TietDau = cfg.Item2,
                        TietCuoi = cfg.Item3,
                        ThoiGianBatDau = cfg.Item4,
                        ThoiGianKetThuc = cfg.Item5,
                        Thu = day.Value
                    }))
                .ToArray();

            modelBuilder.Entity<TietHoc>().HasData(allTietHoc);

            var ngayTaoMacDinh = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<TaiKhoan>().HasData(
                new TaiKhoan
                {
                    TenDangNhap = "gv01",
                    MatKhau = "$2a$12$IQUJ49UAdzVqpidm5cEEk.Tp64rMn0swkRnYMRqwfIxr.1XjdmZr6",
                    IdPhanQuyen = 2,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "gv02",
                    MatKhau = "$2a$12$x1lWuSd9vEW9sPkMwj9E.ONN8WbV7ZH7a6ZsVV91fZUwqirpa/VEK", 
                    IdPhanQuyen = 2,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = ngayTaoMacDinh.AddYears(2),
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "gv03",
                    MatKhau = "$2a$12$9iiNgmiQrzPhRNiMjfsLbeOsZG9UjtDjgLJ9osWjwybT3v/75aqoC", 
                    IdPhanQuyen = 2,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "gv04",
                    MatKhau = "$2a$12$G3NgUMbjL.9DsuvbtNOzFu7RdkZ8SE1u573aL/QFNGha2pzTDzEjC", 
                    IdPhanQuyen = 2,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = ngayTaoMacDinh.AddMonths(18),
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "gv05",
                    MatKhau = "$2a$12$ErPZck/3Yok9k9KqcgLfcO7gUdgidqeB8J5Fh.7uinZSjLW4lT7qS", 
                    IdPhanQuyen = 2,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv01",
                    MatKhau = "$2a$12$.AbmLDehElecvfkdayTQ4.8k3OsoG7Jm3KVhSgZ7Jp1LrekSEpfI2", 
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv02",
                    MatKhau = "$2a$12$4j8nS8lxoFaB5vSz4FEyD.AF8j34oOMW1v.RYGssGYKhVBSqc20gW", 
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = ngayTaoMacDinh.AddYears(4),
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv03",
                    MatKhau = "$2a$12$v84steTB8wPkZJePRmaWRuNmXR4Gy4arcIvZiCGknaoizI5q6YKji",
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv04",
                    MatKhau = "$2a$12$lV2E60WN5xVzxF6hPR3Or.GoYSbbWLSlc7pT9OsTe8bM8w.usiHjS",
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = ngayTaoMacDinh.AddMonths(54),
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv05",
                    MatKhau = "$2a$12$Gd2IEof0WUiQxXMkWccHMec3SDga0WGBEewr68NGnXERNOtk.DbLO",
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv06",
                    MatKhau = "$2a$12$wTDkqgREhuQ7G/G3ZuTCZ..4CPd66W8Fcxub2F4VJ1EY7s.waPI6S",
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "sv07",
                    MatKhau = "$2a$12$nAnOhN8c1mqVggaZ6s7qIeqOxwN.Yxdz7Y86uGYWoS1Y.4UhB8pg2",
                    IdPhanQuyen = 3,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                },
                new TaiKhoan
                {
                    TenDangNhap = "admin",
                    MatKhau = "$2a$12$mrJMPdp5GNHYt3J9ui1bp.9qglO50goThsUSKAgu2qfMmGl//kXhu",
                    IdPhanQuyen = 1,
                    NgayTao = ngayTaoMacDinh,
                    NgayHetHan = null,
                    TrangThai = true
                }
            );

            modelBuilder.Entity<GiangVien>().HasData(
                new GiangVien
                {
                    TenDangNhap = "gv01",
                    HoTen = "Nguyễn Văn A",
                    Bomon = "Khoa học máy tính",
                    MaKhoa = "CNTT",
                    NgayBatDauGiangDay = ngayTaoMacDinh,
                    NgayKetThucGiangDay = null,
                    TrangThai = true
                },
                new GiangVien
                {
                    TenDangNhap = "gv02",
                    HoTen = "Trần Thị B",
                    Bomon = "Công nghệ phần mềm",
                    MaKhoa = "CNTT",
                    NgayBatDauGiangDay = ngayTaoMacDinh,
                    NgayKetThucGiangDay = ngayTaoMacDinh.AddYears(2),
                    TrangThai = true
                },
                new GiangVien
                {
                    TenDangNhap = "gv03",
                    HoTen = "Phạm Quốc Hùng",
                    Bomon = "Mạng máy tính",
                    MaKhoa = "CNTT",
                    NgayBatDauGiangDay = ngayTaoMacDinh,
                    NgayKetThucGiangDay = null,
                    TrangThai = true
                },
                new GiangVien
                {
                    TenDangNhap = "gv04",
                    HoTen = "Đinh Hoàng Nam",
                    Bomon = "Hệ điều hành",
                    MaKhoa = "CNTT",
                    NgayBatDauGiangDay = ngayTaoMacDinh,
                    NgayKetThucGiangDay = ngayTaoMacDinh.AddMonths(18),
                    TrangThai = true
                },
                new GiangVien
                {
                    TenDangNhap = "gv05",
                    HoTen = "Trần Thị Mỹ",
                    Bomon = "Lập trình web",
                    MaKhoa = "CNTT",
                    NgayBatDauGiangDay = ngayTaoMacDinh,
                    NgayKetThucGiangDay = null,
                    TrangThai = true
                }
            );

            modelBuilder.Entity<SinhVien>().HasData(
                new SinhVien
                {
                    TenDangNhap = "sv01",
                    HoTen = "Nguyễn Văn C",
                    NgaySinh = new DateTime(2002, 5, 10),
                    GioiTinh = true,
                    Lop = "D21CNTT01",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = null,
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv02",
                    HoTen = "Lê Thị D",
                    NgaySinh = new DateTime(2002, 9, 15),
                    GioiTinh = false,
                    Lop = "D21CNTT01",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = ngayTaoMacDinh.AddYears(4),
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv03",
                    HoTen = "Lê Văn K",
                    NgaySinh = new DateTime(2003, 2, 1),
                    GioiTinh = true,
                    Lop = "D21CNTT02",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = null,
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv04",
                    HoTen = "Ngô Thị L",
                    NgaySinh = new DateTime(2002, 12, 11),
                    GioiTinh = false,
                    Lop = "D21CNTT02",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = ngayTaoMacDinh.AddMonths(54),
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv05",
                    HoTen = "Phan Nhật M",
                    NgaySinh = new DateTime(2003, 8, 21),
                    GioiTinh = true,
                    Lop = "D21CNTT03",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = null,
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv06",
                    HoTen = "Đỗ Minh N",
                    NgaySinh = new DateTime(2003, 6, 30),
                    GioiTinh = true,
                    Lop = "D21CNTT03",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = ngayTaoMacDinh.AddYears(5),
                    TrangThai = true
                },
                new SinhVien
                {
                    TenDangNhap = "sv07",
                    HoTen = "Trịnh Lan O",
                    NgaySinh = new DateTime(2004, 1, 5),
                    GioiTinh = false,
                    Lop = "D21CNTT04",
                    MaKhoa = "CNTT",
                    NgayBatDauHoc = ngayTaoMacDinh,
                    NgayKetThucHoc = null,
                    TrangThai = true
                }
            );

            modelBuilder.Entity<HocPhan>().HasData(
                new HocPhan
                {
                    MaHP = "HP001",
                    TenHP = "Nhập môn lập trình",
                    SoTinChi = 3,
                    BatBuoc = true,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2023, 9, 1),
                    NgayKetThucHocPhan = null,
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP002",
                    TenHP = "Cơ sở dữ liệu",
                    SoTinChi = 3,
                    BatBuoc = true,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2023, 9, 1),
                    NgayKetThucHocPhan = null,
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP003",
                    TenHP = "Mạng máy tính",
                    SoTinChi = 2,
                    BatBuoc = false,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2022, 2, 1),
                    NgayKetThucHocPhan = new DateTime(2022, 6, 30),
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP004",
                    TenHP = "Lập trình Web",
                    SoTinChi = 3,
                    BatBuoc = true,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2021, 2, 1),
                    NgayKetThucHocPhan = new DateTime(2021, 12, 31),
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP005",
                    TenHP = "Hệ điều hành",
                    SoTinChi = 3,
                    BatBuoc = false,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2024, 2, 1),
                    NgayKetThucHocPhan = null,
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP006",
                    TenHP = "Trí tuệ nhân tạo",
                    SoTinChi = 3,
                    BatBuoc = false,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2023, 9, 1),
                    NgayKetThucHocPhan = null,
                    TrangThai = true
                },
                new HocPhan
                {
                    MaHP = "HP007",
                    TenHP = "Phân tích thiết kế hệ thống",
                    SoTinChi = 2,
                    BatBuoc = true,
                    MaKhoa = "CNTT",
                    NgayBatDauHocPhan = new DateTime(2024, 2, 1),
                    NgayKetThucHocPhan = null,
                    TrangThai = true
                }
            );


            modelBuilder.Entity<LopHocPhan>().HasData(
                new LopHocPhan
                {
                    MaLopHocPhan = "LHP001",
                    MaHocKy = "HK24-25-1",
                    MaHP = "HP001",
                    TenDangNhapGV = "gv01",
                    NgayBatDauDay = new DateTime(2024, 9, 1),
                    NgayKetThucDay = new DateTime(2025, 2, 28),
                    SiSo = 0,
                    SiSoToiDa = 50,
                    TrangThai = true,
                    TietHocId = "T2_12",
                    Phong = "A101"
                },
                new LopHocPhan
                {
                    MaLopHocPhan = "LHP002",
                    MaHocKy = "HK24-25-1",
                    MaHP = "HP002",
                    TenDangNhapGV = "gv02",
                    NgayBatDauDay = new DateTime(2024, 9, 1),
                    NgayKetThucDay = new DateTime(2025, 2, 28),
                    SiSo = 0,
                    SiSoToiDa = 50,
                    TrangThai = true,
                    TietHocId = "T2_34",
                    Phong = "B203"
                },
                new LopHocPhan
                {
                    MaLopHocPhan = "LHP003",
                    MaHocKy = "HK24-25-2",
                    MaHP = "HP004",
                    TenDangNhapGV = "gv05",
                    NgayBatDauDay = new DateTime(2025, 3, 1),
                    NgayKetThucDay = new DateTime(2025, 7, 31),
                    SiSo = 0,
                    SiSoToiDa = 50,
                    TrangThai = true,
                    TietHocId = "T3_67", 
                    Phong = "C105"
                },
                new LopHocPhan
                {
                    MaLopHocPhan = "LHP004",
                    MaHocKy = "HK24-25-2",
                    MaHP = "HP005",
                    TenDangNhapGV = "gv04",
                    NgayBatDauDay = new DateTime(2025, 3, 1),
                    NgayKetThucDay = new DateTime(2025, 7, 31),
                    SiSo = 0,
                    SiSoToiDa = 50,
                    TrangThai = true,
                    TietHocId = "T4_89",
                    Phong = "D307"
                }
            );


            modelBuilder.Entity<KetQuaHocTap>().HasData(
                new KetQuaHocTap
                {
                    TenDangNhapSV = "sv01",
                    MaLopHocPhan = "LHP001",
                    MaHocKy = "HK24-25-1",
                    DiemQT = 8.5m,
                    DiemThi = 7.0m,
                    DiemTongKet = 7.6m,
                    DiemHe4 = 3.04m,
                    XepLoai = "B",
                    TrangThai = true
                },
                new KetQuaHocTap
                {
                    TenDangNhapSV = "sv02",
                    MaLopHocPhan = "LHP002",
                    MaHocKy = "HK24-25-1",
                    DiemQT = 6.0m,
                    DiemThi = 5.0m,
                    DiemTongKet = 5.4m,
                    DiemHe4 = 2.16m,
                    XepLoai = "C",
                    TrangThai = true
                },
                new KetQuaHocTap
                {
                    TenDangNhapSV = "sv03",
                    MaLopHocPhan = "LHP003",
                    MaHocKy = "HK24-25-2",
                    DiemQT = 9.0m,
                    DiemThi = 9.5m,
                    DiemTongKet = 9.3m,
                    DiemHe4 = 3.72m,
                    XepLoai = "A+",
                    TrangThai = true
                },
                new KetQuaHocTap
                {
                    TenDangNhapSV = "sv04",
                    MaLopHocPhan = "LHP003",
                    MaHocKy = "HK24-25-2",
                    DiemQT = 7.0m,
                    DiemThi = 8.0m,
                    DiemTongKet = 7.6m,
                    DiemHe4 = 3.04m,
                    XepLoai = "B",
                    TrangThai = true
                },
                new KetQuaHocTap
                {
                    TenDangNhapSV = "sv05",
                    MaLopHocPhan = "LHP004",
                    MaHocKy = "HK24-25-2",
                    DiemQT = 5.5m,
                    DiemThi = 4.5m,
                    DiemTongKet = 4.9m,
                    DiemHe4 = 1.96m,
                    XepLoai = "D",
                    TrangThai = true
                }
            );
        }
    }
}
