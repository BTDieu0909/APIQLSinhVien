using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.LopHocPhans
{
    public class LopHocPhanMultiDTO
    {
        [Required]
        public List<LopHocPhanKeyDTO> Keys { get; set; }
    }
}
