using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.SinhViens
{
    public class SinhVienCreateDTO
    {
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Lop { get; set; }
        public string MaKhoa { get; set; }
    }
}
