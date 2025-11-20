using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanMultiDTO
    {
        [Required]
        public List<string> TenDangNhaps { get; set; }
    }
}
