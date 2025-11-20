using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.GiangViens
{
    public class GiangVienMultiDTO
    {
        [Required]
        public List<string> TenDangNhaps { get; set; }
    }
}
