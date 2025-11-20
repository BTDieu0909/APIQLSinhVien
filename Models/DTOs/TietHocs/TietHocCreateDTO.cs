using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TietHocs
{
    public class TietHocCreateDTO
    {
        [Required]
        public string Id { get; set; } = default!;

        [Required]
        public DayOfWeek Thu { get; set; }

        [Required]
        public int TietDau { get; set; }

        [Required]
        public int TietCuoi { get; set; }

        [Required]
        public TimeSpan ThoiGianBatDau { get; set; }

        [Required]
        public TimeSpan ThoiGianKetThuc { get; set; }
    }
}
