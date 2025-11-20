using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.Khoas
{
    public class KhoaFilterDTO
    {
        public string? Makhoa { get; set; }
        public string? TenKhoa { get; set; }
        public bool? TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayThanhLap { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThuc { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
