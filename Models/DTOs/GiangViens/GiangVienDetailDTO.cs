using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.GiangViens
{
    public class GiangVienDetailDTO : GiangVienDTO
    {
        public TaiKhoanDTO? TaiKhoan { get; set; }
        public KhoaDTO? Khoa { get; set; }
        public ICollection<LopHocPhanDTO>? LopHocPhans { get; set; } = new List<LopHocPhanDTO>();
    }
}
