using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class TaiKhoan
    {
        [Key]
        public string TenDangNhap { get; set; }

        [Required, StringLength(255)]
        public string MatKhau { get; set; }

        [Required]
        [ForeignKey(nameof(PhanQuyen))]
        public int IdPhanQuyen { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayTao { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayHetHan { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangHoatDong
            => NgayHetHan.HasValue
                   ? NgayHetHan.Value > DateTime.UtcNow
                   : NgayTao <= DateTime.UtcNow;

        public PhanQuyen? PhanQuyen { get; set; }
        public SinhVien? SinhVien { get; set; }
        public GiangVien? GiangVien { get; set; }
    }
}
