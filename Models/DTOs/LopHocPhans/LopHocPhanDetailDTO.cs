using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.HocKys;
using APIQLSinhVien.Models.DTOs.HocPhan;
using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.TietHocs;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.LopHocPhans
{
    public class LopHocPhanDetailDTO : LopHocPhanDTO
    {
        public GiangVienDTO? GiangVien { get; set; }
        public HocKyDTO? HocKy { get; set; }
        public HocPhanDTO? HocPhan { get; set; }
        public TietHocDTO? TietHoc { get; set; }
        public ICollection<KetQuaHocTapDTO>? KetQuaHocTaps { get; set; } = new List<KetQuaHocTapDTO>();
    }
}
