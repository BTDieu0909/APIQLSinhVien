using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.HocPhan
{
    public class HocPhanDetailDTO : HocPhanDTO
    {
        public KhoaDTO? Khoa { get; set; }
        public ICollection<LopHocPhanDTO>? LopHocPhans { get; set; } = new List<LopHocPhanDTO>();
    }
}
