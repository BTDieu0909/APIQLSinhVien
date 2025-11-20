using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.Khoas
{
    public class KhoaDTO
    {
        public string Makhoa { get; set; }
        public string TenKhoa { get; set; }
        public string? Mota { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayThanhLap { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThuc { get; set; }
        public bool TrangThai { get; set; }
    }
}
