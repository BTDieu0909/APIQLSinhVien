using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.KetQuaHocTaps
{
    public class KetQuaHocTapDetailDTO : KetQuaHocTapDTO
    {
        public SinhVienDTO? SinhVien { get; set; }
        public LopHocPhanDTO? LopHocPhan { get; set; }
    }
}
