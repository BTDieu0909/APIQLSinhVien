using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.SinhViens
{
    public class SinhVienUpdateDTO
    {
        public string HoTen { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string Lop { get; set; }
        public string MaKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauHoc { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayKetThucHoc { get; set; }
    }
}
