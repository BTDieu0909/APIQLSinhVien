using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.Khoas
{
    public class KhoaMultiDTO
    {
        [Required]
        public List<string> MaKhoas { get; set; }
    }
}
