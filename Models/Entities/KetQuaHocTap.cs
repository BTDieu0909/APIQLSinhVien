using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class KetQuaHocTap
    {
        [Required]
        [ForeignKey(nameof(SinhVien))]
        public string TenDangNhapSV { get; set; }
        [Required]
        public string MaLopHocPhan { get; set; }
        [Required]
        public string MaHocKy { get; set; }
        [Precision(3, 1)]
        [Range(0, 10.0)]
        public decimal DiemQT { get; set; } = 0;
        [Precision(3, 1)]
        [Range(0, 10.0)]
        public decimal DiemThi { get; set; } = 0;
        [Precision(3, 1)]
        [Range(0, 10.0)]
        public decimal DiemTongKet { get; set; } = 0;
        [Precision(3, 2)]
        [Range(0, 4.00)]
        public decimal DiemHe4 { get; set; } = 0;
        public string? XepLoai { get; set; }
        public bool TrangThai { get; set; } = true;
        [ForeignKey("MaLopHocPhan,MaHocKy")]
        public LopHocPhan? LopHocPhan { get; set; }
        public SinhVien? SinhVien { get; set; }
    }
}
