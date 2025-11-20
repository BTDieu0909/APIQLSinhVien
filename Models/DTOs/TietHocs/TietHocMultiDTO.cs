using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TietHocs
{
    public class TietHocMultiDTO
    {
        [Required]
        public List<string> Ids { get; set; } = new List<string>();
    }
}
