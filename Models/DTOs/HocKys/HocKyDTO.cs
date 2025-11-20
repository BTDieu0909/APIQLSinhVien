using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocKys
{
    public class HocKyDTO
    {
        public string MaHocKy { get; set; }
        public string NamHoc { get; set; }
        public int HocKySo { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauHocKy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocKy { get; set; }
        public bool TrangThai { get; set; } = true;
    }
}
