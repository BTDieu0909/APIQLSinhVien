using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.SinhViens
{
    public class SinhVienDetailDTO : SinhVienDTO
    {
        public TaiKhoanDTO? TaiKhoan { get; set; }
        public KhoaDTO? Khoa { get; set; }
        public ICollection<KetQuaHocTapDTO>? KetQuaHocTaps { get; set; } = new List<KetQuaHocTapDTO>();
    }
}
