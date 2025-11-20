using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.PhanQuyens
{
    public class PhanQuyenMultiDTO
    {
        [Required]
        public List<int> Ids { get; set; }
    }
}