using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanFilterDTO
    {
        public string? TenDangNhap { get; set; }
        public int? IdPhanQuyen { get; set; }
        public bool? TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayTao { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayHetHan { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
