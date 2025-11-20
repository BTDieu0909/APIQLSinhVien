using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace APIQLSinhVien.Models.Entities
{
    public class SinhVien
    {
        [Key]
        [ForeignKey(nameof(TaiKhoan))]
        public string TenDangNhap { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        [Required]
        public bool GioiTinh { get; set; }

        [Required]
        public string Lop { get; set; }

        [Required]
        [ForeignKey(nameof(Khoa))]
        public string MaKhoa { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayBatDauHoc { get; set; }
        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHoc { get; set; }

        public bool TrangThai { get; set; } = true;

        [NotMapped]
        public bool DangHoc => NgayKetThucHoc.HasValue
            ? NgayKetThucHoc.Value > DateTime.UtcNow 
            : true;

        public TaiKhoan? TaiKhoan { get; set; }
        public Khoa? Khoa { get; set; }
        public ICollection<KetQuaHocTap>? KetQuaHocTaps { get; set; } = new List<KetQuaHocTap>();
    }
}
