using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.KetQuaHocTaps
{
    public class KetQuaHocTapKeyDTO
    {
        [Required]
        public string TenDangNhapSV { get; set; }
        [Required]
        public string MaLopHocPhan { get; set; }
        [Required]
        public string MaHocKy { get; set; }
    }
}
