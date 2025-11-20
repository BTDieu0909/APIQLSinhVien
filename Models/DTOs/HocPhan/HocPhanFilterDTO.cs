using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocPhan
{
    public class HocPhanFilterDTO
    {
        public string? MaHP { get; set; }
        public string? TenHP { get; set; }
        public int? SoTinChi { get; set; }
        public bool? BatBuoc { get; set; }
        public string? MaKhoa { get; set; }
        public bool? TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayBatDauHocPhan { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocPhan { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
