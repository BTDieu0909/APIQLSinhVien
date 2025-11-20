using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.KetQuaHocTaps
{
    public class KetQuaHocTapMultiDTO
    {
        [Required]
        public List<KetQuaHocTapKeyDTO> Keys { get; set; }
    }
}
