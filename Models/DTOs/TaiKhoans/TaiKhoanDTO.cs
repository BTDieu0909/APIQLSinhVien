using APIQLSinhVien.Models.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int IdPhanQuyen { get; set; }
        public bool TrangThai { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayTao { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayHetHan { get; set; }
    }
}
