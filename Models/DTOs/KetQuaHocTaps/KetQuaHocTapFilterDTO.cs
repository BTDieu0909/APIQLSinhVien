namespace APIQLSinhVien.Models.DTOs.KetQuaHocTaps
{
    public class KetQuaHocTapFilterDTO
    {
        public string? TenDangNhapSV { get; set; }
        public string? MaLopHocPhan { get; set; }
        public string? MaHocKy { get; set; }
        public decimal? DiemQT { get; set; }
        public decimal? DiemThi { get; set; }
        public decimal? DiemTongKet { get; set; }
        public decimal? DiemHe4 { get; set; }
        public string? XepLoai { get; set; }
        public bool? TrangThai { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
