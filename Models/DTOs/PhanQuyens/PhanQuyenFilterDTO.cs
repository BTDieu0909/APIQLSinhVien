namespace APIQLSinhVien.Models.DTOs.PhanQuyens
{
    public class PhanQuyenFilterDTO
    {
        public string? TenQuyen { get; set; }
        public bool? TrangThai { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
