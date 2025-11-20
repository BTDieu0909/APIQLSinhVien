using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace APIQLSinhVien.Migrations
{
    /// <inheritdoc />
    public partial class again : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HocKys",
                columns: table => new
                {
                    MaHocKy = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NamHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HocKySo = table.Column<int>(type: "int", nullable: false),
                    NgayBatDauHocKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThucHocKy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocKys", x => x.MaHocKy);
                });

            migrationBuilder.CreateTable(
                name: "Khoas",
                columns: table => new
                {
                    Makhoa = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenKhoa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mota = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayThanhLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Khoas", x => x.Makhoa);
                });

            migrationBuilder.CreateTable(
                name: "PhanQuyens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenQuyen = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhanQuyens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TietHocs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TietDau = table.Column<int>(type: "int", nullable: false),
                    TietCuoi = table.Column<int>(type: "int", nullable: false),
                    ThoiGianBatDau = table.Column<TimeSpan>(type: "time", nullable: false),
                    ThoiGianKetThuc = table.Column<TimeSpan>(type: "time", nullable: false),
                    Thu = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TietHocs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HocPhans",
                columns: table => new
                {
                    MaHP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenHP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoTinChi = table.Column<int>(type: "int", nullable: false),
                    BatBuoc = table.Column<bool>(type: "bit", nullable: false),
                    MaKhoa = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayBatDauHocPhan = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThucHocPhan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocPhans", x => x.MaHP);
                    table.ForeignKey(
                        name: "FK_HocPhans_Khoas_MaKhoa",
                        column: x => x.MaKhoa,
                        principalTable: "Khoas",
                        principalColumn: "Makhoa",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoans",
                columns: table => new
                {
                    TenDangNhap = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IdPhanQuyen = table.Column<int>(type: "int", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayHetHan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoans", x => x.TenDangNhap);
                    table.ForeignKey(
                        name: "FK_TaiKhoans_PhanQuyens_IdPhanQuyen",
                        column: x => x.IdPhanQuyen,
                        principalTable: "PhanQuyens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiangViens",
                columns: table => new
                {
                    TenDangNhap = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Bomon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaKhoa = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayBatDauGiangDay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThucGiangDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiangViens", x => x.TenDangNhap);
                    table.ForeignKey(
                        name: "FK_GiangViens_Khoas_MaKhoa",
                        column: x => x.MaKhoa,
                        principalTable: "Khoas",
                        principalColumn: "Makhoa",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiangViens_TaiKhoans_TenDangNhap",
                        column: x => x.TenDangNhap,
                        principalTable: "TaiKhoans",
                        principalColumn: "TenDangNhap",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SinhViens",
                columns: table => new
                {
                    TenDangNhap = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<bool>(type: "bit", nullable: false),
                    Lop = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaKhoa = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayBatDauHoc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThucHoc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SinhViens", x => x.TenDangNhap);
                    table.ForeignKey(
                        name: "FK_SinhViens_Khoas_MaKhoa",
                        column: x => x.MaKhoa,
                        principalTable: "Khoas",
                        principalColumn: "Makhoa",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SinhViens_TaiKhoans_TenDangNhap",
                        column: x => x.TenDangNhap,
                        principalTable: "TaiKhoans",
                        principalColumn: "TenDangNhap",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LopHocPhans",
                columns: table => new
                {
                    MaLopHocPhan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHocKy = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHP = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TenDangNhapGV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NgayBatDauDay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThucDay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SiSo = table.Column<int>(type: "int", nullable: false),
                    SiSoToiDa = table.Column<int>(type: "int", nullable: false),
                    TietHocId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Phong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LopHocPhans", x => new { x.MaLopHocPhan, x.MaHocKy });
                    table.ForeignKey(
                        name: "FK_LopHocPhans_GiangViens_TenDangNhapGV",
                        column: x => x.TenDangNhapGV,
                        principalTable: "GiangViens",
                        principalColumn: "TenDangNhap",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHocPhans_HocKys_MaHocKy",
                        column: x => x.MaHocKy,
                        principalTable: "HocKys",
                        principalColumn: "MaHocKy",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHocPhans_HocPhans_MaHP",
                        column: x => x.MaHP,
                        principalTable: "HocPhans",
                        principalColumn: "MaHP",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LopHocPhans_TietHocs_TietHocId",
                        column: x => x.TietHocId,
                        principalTable: "TietHocs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaHocTap",
                columns: table => new
                {
                    TenDangNhapSV = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaLopHocPhan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaHocKy = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DiemQT = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    DiemThi = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    DiemTongKet = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    DiemHe4 = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: false),
                    XepLoai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaHocTap", x => new { x.TenDangNhapSV, x.MaLopHocPhan, x.MaHocKy });
                    table.ForeignKey(
                        name: "FK_KetQuaHocTap_LopHocPhans_MaLopHocPhan_MaHocKy",
                        columns: x => new { x.MaLopHocPhan, x.MaHocKy },
                        principalTable: "LopHocPhans",
                        principalColumns: new[] { "MaLopHocPhan", "MaHocKy" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KetQuaHocTap_SinhViens_TenDangNhapSV",
                        column: x => x.TenDangNhapSV,
                        principalTable: "SinhViens",
                        principalColumn: "TenDangNhap",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HocKys",
                columns: new[] { "MaHocKy", "HocKySo", "NamHoc", "NgayBatDauHocKy", "NgayKetThucHocKy", "TrangThai" },
                values: new object[,]
                {
                    { "HK24-25-1", 1, "2024-2025", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "HK24-25-2", 2, "2024-2025", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true }
                });

            migrationBuilder.InsertData(
                table: "Khoas",
                columns: new[] { "Makhoa", "Mota", "NgayKetThuc", "NgayThanhLap", "TenKhoa", "TrangThai" },
                values: new object[,]
                {
                    { "CNTT", null, null, new DateTime(1999, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Công nghệ thông tin", true },
                    { "DT", null, null, new DateTime(2001, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Điện tử", true }
                });

            migrationBuilder.InsertData(
                table: "PhanQuyens",
                columns: new[] { "Id", "TenQuyen", "TrangThai" },
                values: new object[,]
                {
                    { 1, "Admin", true },
                    { 2, "GiangVien", true },
                    { 3, "SinhVien", true }
                });

            migrationBuilder.InsertData(
                table: "TietHocs",
                columns: new[] { "Id", "ThoiGianBatDau", "ThoiGianKetThuc", "Thu", "TietCuoi", "TietDau" },
                values: new object[,]
                {
                    { "CN_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 0, 12, 11 },
                    { "CN_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 0, 13, 11 },
                    { "CN_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 0, 2, 1 },
                    { "CN_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 0, 4, 3 },
                    { "CN_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 0, 5, 3 },
                    { "CN_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 0, 7, 6 },
                    { "CN_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 0, 10, 8 },
                    { "CN_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 0, 9, 8 },
                    { "T2_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 1, 12, 11 },
                    { "T2_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 1, 13, 11 },
                    { "T2_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 1, 2, 1 },
                    { "T2_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 1, 4, 3 },
                    { "T2_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 1, 5, 3 },
                    { "T2_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 1, 7, 6 },
                    { "T2_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 1, 10, 8 },
                    { "T2_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 1, 9, 8 },
                    { "T3_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 2, 12, 11 },
                    { "T3_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 2, 13, 11 },
                    { "T3_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 2, 2, 1 },
                    { "T3_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 2, 4, 3 },
                    { "T3_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 2, 5, 3 },
                    { "T3_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 2, 7, 6 },
                    { "T3_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 2, 10, 8 },
                    { "T3_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 2, 9, 8 },
                    { "T4_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 3, 12, 11 },
                    { "T4_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 3, 13, 11 },
                    { "T4_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 3, 2, 1 },
                    { "T4_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 3, 4, 3 },
                    { "T4_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 3, 5, 3 },
                    { "T4_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 3, 7, 6 },
                    { "T4_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 3, 10, 8 },
                    { "T4_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 3, 9, 8 },
                    { "T5_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 4, 12, 11 },
                    { "T5_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 4, 13, 11 },
                    { "T5_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 4, 2, 1 },
                    { "T5_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 4, 4, 3 },
                    { "T5_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 4, 5, 3 },
                    { "T5_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 4, 7, 6 },
                    { "T5_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 4, 10, 8 },
                    { "T5_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 4, 9, 8 },
                    { "T6_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 5, 12, 11 },
                    { "T6_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 5, 13, 11 },
                    { "T6_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 5, 2, 1 },
                    { "T6_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 5, 4, 3 },
                    { "T6_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 5, 5, 3 },
                    { "T6_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 5, 7, 6 },
                    { "T6_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 5, 10, 8 },
                    { "T6_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 5, 9, 8 },
                    { "T7_1112", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 20, 20, 0, 0), 6, 12, 11 },
                    { "T7_1113", new TimeSpan(0, 18, 30, 0, 0), new TimeSpan(0, 21, 10, 0, 0), 6, 13, 11 },
                    { "T7_12", new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 8, 30, 0, 0), 6, 2, 1 },
                    { "T7_34", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 10, 30, 0, 0), 6, 4, 3 },
                    { "T7_35", new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 12, 10, 0, 0), 6, 5, 3 },
                    { "T7_67", new TimeSpan(0, 13, 0, 0, 0), new TimeSpan(0, 14, 40, 0, 0), 6, 7, 6 },
                    { "T7_810", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 18, 20, 0, 0), 6, 10, 8 },
                    { "T7_89", new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 16, 40, 0, 0), 6, 9, 8 }
                });

            migrationBuilder.InsertData(
                table: "HocPhans",
                columns: new[] { "MaHP", "BatBuoc", "MaKhoa", "NgayBatDauHocPhan", "NgayKetThucHocPhan", "SoTinChi", "TenHP", "TrangThai" },
                values: new object[,]
                {
                    { "HP001", true, "CNTT", new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "Nhập môn lập trình", true },
                    { "HP002", true, "CNTT", new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "Cơ sở dữ liệu", true },
                    { "HP003", false, "CNTT", new DateTime(2022, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2022, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Mạng máy tính", true },
                    { "HP004", true, "CNTT", new DateTime(2021, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2021, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Lập trình Web", true },
                    { "HP005", false, "CNTT", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "Hệ điều hành", true },
                    { "HP006", false, "CNTT", new DateTime(2023, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3, "Trí tuệ nhân tạo", true },
                    { "HP007", true, "CNTT", new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, "Phân tích thiết kế hệ thống", true }
                });

            migrationBuilder.InsertData(
                table: "TaiKhoans",
                columns: new[] { "TenDangNhap", "IdPhanQuyen", "MatKhau", "NgayHetHan", "NgayTao", "TrangThai" },
                values: new object[,]
                {
                    { "admin", 1, "$2a$12$mrJMPdp5GNHYt3J9ui1bp.9qglO50goThsUSKAgu2qfMmGl//kXhu", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv01", 2, "$2a$12$IQUJ49UAdzVqpidm5cEEk.Tp64rMn0swkRnYMRqwfIxr.1XjdmZr6", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv02", 2, "$2a$12$x1lWuSd9vEW9sPkMwj9E.ONN8WbV7ZH7a6ZsVV91fZUwqirpa/VEK", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv03", 2, "$2a$12$9iiNgmiQrzPhRNiMjfsLbeOsZG9UjtDjgLJ9osWjwybT3v/75aqoC", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv04", 2, "$2a$12$G3NgUMbjL.9DsuvbtNOzFu7RdkZ8SE1u573aL/QFNGha2pzTDzEjC", new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv05", 2, "$2a$12$ErPZck/3Yok9k9KqcgLfcO7gUdgidqeB8J5Fh.7uinZSjLW4lT7qS", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv01", 3, "$2a$12$.AbmLDehElecvfkdayTQ4.8k3OsoG7Jm3KVhSgZ7Jp1LrekSEpfI2", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv02", 3, "$2a$12$4j8nS8lxoFaB5vSz4FEyD.AF8j34oOMW1v.RYGssGYKhVBSqc20gW", new DateTime(2028, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv03", 3, "$2a$12$v84steTB8wPkZJePRmaWRuNmXR4Gy4arcIvZiCGknaoizI5q6YKji", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv04", 3, "$2a$12$lV2E60WN5xVzxF6hPR3Or.GoYSbbWLSlc7pT9OsTe8bM8w.usiHjS", new DateTime(2028, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv05", 3, "$2a$12$Gd2IEof0WUiQxXMkWccHMec3SDga0WGBEewr68NGnXERNOtk.DbLO", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv06", 3, "$2a$12$wTDkqgREhuQ7G/G3ZuTCZ..4CPd66W8Fcxub2F4VJ1EY7s.waPI6S", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "sv07", 3, "$2a$12$nAnOhN8c1mqVggaZ6s7qIeqOxwN.Yxdz7Y86uGYWoS1Y.4UhB8pg2", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true }
                });

            migrationBuilder.InsertData(
                table: "GiangViens",
                columns: new[] { "TenDangNhap", "Bomon", "HoTen", "MaKhoa", "NgayBatDauGiangDay", "NgayKetThucGiangDay", "TrangThai" },
                values: new object[,]
                {
                    { "gv01", "Khoa học máy tính", "Nguyễn Văn A", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true },
                    { "gv02", "Công nghệ phần mềm", "Trần Thị B", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv03", "Mạng máy tính", "Phạm Quốc Hùng", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true },
                    { "gv04", "Hệ điều hành", "Đinh Hoàng Nam", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), true },
                    { "gv05", "Lập trình web", "Trần Thị Mỹ", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, true }
                });

            migrationBuilder.InsertData(
                table: "SinhViens",
                columns: new[] { "TenDangNhap", "GioiTinh", "HoTen", "Lop", "MaKhoa", "NgayBatDauHoc", "NgayKetThucHoc", "NgaySinh", "TrangThai" },
                values: new object[,]
                {
                    { "sv01", true, "Nguyễn Văn C", "D21CNTT01", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2002, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv02", false, "Lê Thị D", "D21CNTT01", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2028, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2002, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv03", true, "Lê Văn K", "D21CNTT02", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2003, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv04", false, "Ngô Thị L", "D21CNTT02", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2028, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2002, 12, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv05", true, "Phan Nhật M", "D21CNTT03", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2003, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv06", true, "Đỗ Minh N", "D21CNTT03", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2029, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2003, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { "sv07", false, "Trịnh Lan O", "D21CNTT04", "CNTT", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2004, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), true }
                });

            migrationBuilder.InsertData(
                table: "LopHocPhans",
                columns: new[] { "MaHocKy", "MaLopHocPhan", "MaHP", "NgayBatDauDay", "NgayKetThucDay", "Phong", "SiSo", "SiSoToiDa", "TenDangNhapGV", "TietHocId", "TrangThai" },
                values: new object[,]
                {
                    { "HK24-25-1", "LHP001", "HP001", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "A101", 0, 50, "gv01", "T2_12", true },
                    { "HK24-25-1", "LHP002", "HP002", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "B203", 0, 50, "gv02", "T2_34", true },
                    { "HK24-25-2", "LHP003", "HP004", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "C105", 0, 50, "gv05", "T3_67", true },
                    { "HK24-25-2", "LHP004", "HP005", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "D307", 0, 50, "gv04", "T4_89", true }
                });

            migrationBuilder.InsertData(
                table: "KetQuaHocTap",
                columns: new[] { "MaHocKy", "MaLopHocPhan", "TenDangNhapSV", "DiemHe4", "DiemQT", "DiemThi", "DiemTongKet", "TrangThai", "XepLoai" },
                values: new object[,]
                {
                    { "HK24-25-1", "LHP001", "sv01", 3.04m, 8.5m, 7.0m, 7.6m, true, "B" },
                    { "HK24-25-1", "LHP002", "sv02", 2.16m, 6.0m, 5.0m, 5.4m, true, "C" },
                    { "HK24-25-2", "LHP003", "sv03", 3.72m, 9.0m, 9.5m, 9.3m, true, "A+" },
                    { "HK24-25-2", "LHP003", "sv04", 3.04m, 7.0m, 8.0m, 7.6m, true, "B" },
                    { "HK24-25-2", "LHP004", "sv05", 1.96m, 5.5m, 4.5m, 4.9m, true, "D" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiangViens_MaKhoa",
                table: "GiangViens",
                column: "MaKhoa");

            migrationBuilder.CreateIndex(
                name: "IX_HocPhans_MaKhoa",
                table: "HocPhans",
                column: "MaKhoa");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaHocTap_MaLopHocPhan_MaHocKy",
                table: "KetQuaHocTap",
                columns: new[] { "MaLopHocPhan", "MaHocKy" });

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhans_MaHocKy",
                table: "LopHocPhans",
                column: "MaHocKy");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhans_MaHP",
                table: "LopHocPhans",
                column: "MaHP");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhans_TenDangNhapGV",
                table: "LopHocPhans",
                column: "TenDangNhapGV");

            migrationBuilder.CreateIndex(
                name: "IX_LopHocPhans_TietHocId",
                table: "LopHocPhans",
                column: "TietHocId");

            migrationBuilder.CreateIndex(
                name: "IX_SinhViens_MaKhoa",
                table: "SinhViens",
                column: "MaKhoa");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoans_IdPhanQuyen",
                table: "TaiKhoans",
                column: "IdPhanQuyen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQuaHocTap");

            migrationBuilder.DropTable(
                name: "LopHocPhans");

            migrationBuilder.DropTable(
                name: "SinhViens");

            migrationBuilder.DropTable(
                name: "GiangViens");

            migrationBuilder.DropTable(
                name: "HocKys");

            migrationBuilder.DropTable(
                name: "HocPhans");

            migrationBuilder.DropTable(
                name: "TietHocs");

            migrationBuilder.DropTable(
                name: "TaiKhoans");

            migrationBuilder.DropTable(
                name: "Khoas");

            migrationBuilder.DropTable(
                name: "PhanQuyens");
        }
    }
}
