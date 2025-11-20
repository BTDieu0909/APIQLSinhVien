using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.SinhViens
{
    public class SinhVienFilterDTO
    {
        public string? TenDangNhap { get; set; }
        public string? HoTen { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }
        public bool? GioiTinh { get; set; }
        public string? Lop { get; set; }
        public string? MaKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayBatDauHoc { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHoc { get; set; }
        public bool? TrangThai { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
