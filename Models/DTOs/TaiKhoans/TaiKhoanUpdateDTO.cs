using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanUpdateDTO
    {
        public string MatKhau { get; set; }
        public int IdPhanQuyen { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayTao { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayHetHan { get; set; }
    }
}
