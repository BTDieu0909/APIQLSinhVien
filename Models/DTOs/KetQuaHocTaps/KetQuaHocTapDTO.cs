using APIQLSinhVien.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.KetQuaHocTaps
{
    public class KetQuaHocTapDTO
    {
        public string TenDangNhapSV { get; set; }
        public string MaLopHocPhan { get; set; }
        public string MaHocKy { get; set; }
        public decimal DiemQT { get; set; }
        public decimal DiemThi { get; set; }
        public decimal DiemTongKet { get; set; }
        public decimal DiemHe4 { get; set; }
        public string? XepLoai { get; set; }
        public bool TrangThai { get; set; }
    }
}
