using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocKys
{
    public class HocKyMultiDTO
    {
        [Required]
        public List<string> MaHocKys { get; set; }
    }
}
