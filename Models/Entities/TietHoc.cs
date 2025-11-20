using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.Entities
{
    public class TietHoc
    {
        [Key]
        public string Id { get; set; }

        [Required]
        public int TietDau { get; set; }

        [Required]
        public int TietCuoi { get; set; }

        [Required]
        public TimeSpan ThoiGianBatDau { get; set; }

        [Required]
        public TimeSpan ThoiGianKetThuc { get; set; }

        [Required]
        public DayOfWeek Thu { get; set; }

        public bool TrangThai { get; set; } = true;
        public ICollection<LopHocPhan>? LopHocPhans { get; set; }
    }
}
