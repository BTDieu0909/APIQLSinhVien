using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.GiangViens
{
    public class GiangVienUpdateDTO
    {
        public string HoTen { get; set; }

        public string? Bomon { get; set; }
        public string MaKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauGiangDay { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucGiangDay { get; set; }
    }
}
