namespace APIQLSinhVien.Models.DTOs.TietHocs
{
    public class TietHocFilterDTO
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
        public string? Id { get; set; }
        public int? TietDau { get; set; }
        public int? TietCuoi { get; set; }
        public TimeSpan? ThoiGianBatDau { get; set; }
        public TimeSpan? ThoiGianKetThuc { get; set; }
        public DayOfWeek? Thu { get; set; }
        public bool? TrangThai { get; set; } = true;
    }
}
