using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class HocKy
    {
        [Key]
        public string MaHocKy { get; set; }

        [Required]
        public string NamHoc { get; set; }

        [Required, Range(1, 3)]
        public int HocKySo { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayBatDauHocKy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocKy { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangHoatDong
            => NgayKetThucHocKy.HasValue
                   ? NgayKetThucHocKy.Value > DateTime.UtcNow
                   : NgayBatDauHocKy <= DateTime.UtcNow;

        public ICollection<LopHocPhan>? LopHocPhans { get; set; } = new List<LopHocPhan>();
    }
}
