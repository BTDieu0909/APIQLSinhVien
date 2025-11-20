using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.LopHocPhans
{
    public class LopHocPhanFilterDTO
    {
        public string? MaLopHocPhan { get; set; }
        public string? MaHP { get; set; }
        public string? TenDangNhapGV { get; set; }
        public string? MaHocKy { get; set; }
        public int? SiSo { get; set; }
        public int? SiSoToiDa { get; set; }
        public bool? TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayBatDauDay { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucDay { get; set; }
        public string? TietHocId { get; set; }
        [MaxLength(50)]
        public string? Phong { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
