using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.LopHocPhans
{
    public class LopHocPhanKeyDTO
    {
        [Required]
        public string MaLopHocPhan { get; set; }
        [Required]
        public string MaHocKy { get; set; }
    }
}
