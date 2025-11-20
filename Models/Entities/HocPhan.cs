using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class HocPhan
    {
        [Key]
        public string MaHP { get; set; }

        [Required, StringLength(100)]
        public string TenHP { get; set; }

        [Required, Range(1, 6)]
        public int SoTinChi { get; set; }

        [Required]
        public bool BatBuoc { get; set; } = true;

        [Required]
        [ForeignKey(nameof(Khoa))]
        public string MaKhoa { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayBatDauHocPhan { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocPhan { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangHoatDong
            => NgayKetThucHocPhan.HasValue
                   ? NgayKetThucHocPhan.Value > DateTime.UtcNow
                   : NgayBatDauHocPhan <= DateTime.UtcNow;

        public Khoa? Khoa { get; set; }
        public ICollection<LopHocPhan>? LopHocPhans { get; set; }
            = new List<LopHocPhan>();
    }
}
