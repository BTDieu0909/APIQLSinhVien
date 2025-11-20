using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.SinhViens
{
    public class SinhVienMultiDTO
    {
        [Required]
        public List<string> TenDangNhaps { get; set; }
    }
}
