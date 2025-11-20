using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class Khoa
    {
        [Key]
        public string Makhoa { get; set; }

        [Required, StringLength(100)]
        public string TenKhoa { get; set; }

        public string? Mota { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayThanhLap { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThuc { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangHoatDong
            => NgayKetThuc.HasValue
                   ? NgayKetThuc.Value > DateTime.UtcNow
                   : NgayThanhLap <= DateTime.UtcNow;

        public ICollection<SinhVien>? SinhViens { get; set; } = new List<SinhVien>();
        public ICollection<GiangVien>? GiangViens { get; set; } = new List<GiangVien>();
        public ICollection<HocPhan>? HocPhans { get; set; } = new List<HocPhan>();
    }
}
