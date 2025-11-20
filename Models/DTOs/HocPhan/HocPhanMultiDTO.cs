using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocPhan
{
    public class HocPhanMultiDTO
    {
        [Required]
        public List<string> MaHPs { get; set; }
    }
}
