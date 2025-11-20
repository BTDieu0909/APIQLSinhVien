using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.LopHocPhans
{
    public class LopHocPhanCreateDTO
    {
        public string MaLopHocPhan { get; set; }
        public string MaHP { get; set; }
        public string TenDangNhapGV { get; set; }
        public int SiSoToiDa { get; set; } = 50;
        public string MaHocKy { get; set; }
        public string? TietHocId { get; set; }
        [MaxLength(50)]
        public string? Phong { get; set; }
    }
}
