using APIQLSinhVien.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.GiangViens
{
    public class GiangVienDTO
    {
        public string TenDangNhap { get; set; }
        public string HoTen { get; set; }

        public string? Bomon { get; set; }
        public string MaKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauGiangDay { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucGiangDay { get; set; }
        public bool TrangThai { get; set; }
    }
}
