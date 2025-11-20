using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.TietHocs
{
    public class TietHocDetailDTO : TietHocDTO
    {
        public ICollection<LopHocPhan>? LopHocPhans { get; set; }
    }
}
