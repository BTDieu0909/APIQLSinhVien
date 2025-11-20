using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.GiangViens
{
    public class GiangVienInformationDTO
    {
        public string HoTen { get; set; }

        public string? Bomon { get; set; }
        public string TenKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauGiangDay { get; set; }
    }
}
