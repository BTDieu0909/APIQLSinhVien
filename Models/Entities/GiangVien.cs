using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIQLSinhVien.Models.Entities
{
    public class GiangVien
    {
        [Key]
        [ForeignKey(nameof(TaiKhoan))]
        public string TenDangNhap { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        public string? Bomon { get; set; }

        [Required]
        [ForeignKey(nameof(Khoa))]
        public string MaKhoa { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayBatDauGiangDay { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucGiangDay { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangGiangDay =>
            NgayKetThucGiangDay.HasValue
              ? NgayKetThucGiangDay.Value > DateTime.Now
              : true;

        public TaiKhoan? TaiKhoan { get; set; }
        public Khoa? Khoa { get; set; }
        public ICollection<LopHocPhan>? LopHocPhans { get; set; } = new List<LopHocPhan>();
    }
}
