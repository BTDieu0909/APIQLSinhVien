using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class LopHocPhan
    {
        [Key]
        public string MaLopHocPhan { get; set; }

        [Required]
        [ForeignKey(nameof(HocPhan))]
        public string MaHP { get; set; }

        [Required]
        [ForeignKey(nameof(GiangVien))]
        public string TenDangNhapGV { get; set; }

        [Required]
        [ForeignKey(nameof(HocKy))]
        public string MaHocKy { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayBatDauDay { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NgayKetThucDay { get; set; }

        public int SiSo { get; set; } = 0;
        [Range(1, 200)]
        public int SiSoToiDa { get; set; } = 50;

        [Required]
        [ForeignKey(nameof(TietHoc))]
        public string TietHocId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Phong { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangDay
            => NgayKetThucDay.HasValue
                   ? NgayKetThucDay.Value > DateTime.UtcNow
                   : NgayBatDauDay <= DateTime.UtcNow;

        public GiangVien? GiangVien { get; set; }
        public HocKy? HocKy { get; set; }
        public HocPhan? HocPhan { get; set; }
        public TietHoc? TietHoc { get; set; }
        public ICollection<KetQuaHocTap>? KetQuaHocTaps { get; set; } = new List<KetQuaHocTap>();
    }
}
