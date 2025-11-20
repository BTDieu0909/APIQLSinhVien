using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.HocKys
{
    public class HocKyDetailDTO : HocKyDTO
    {
        public ICollection<LopHocPhanDTO>? LopHocPhans { get; set; } = new List<LopHocPhanDTO>();
    }
}
