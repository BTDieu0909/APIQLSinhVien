using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocKys
{
    public class HocKyFilterDTO
    {
        public string? MaHocKy { get; set; }
        public int? HocKySo { get; set; }
        public bool? TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayBatDauHocKy { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocKy { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
