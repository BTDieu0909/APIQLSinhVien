using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.HocPhan;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Models.DTOs.Khoas
{
    public class KhoaDetailDTO : KhoaDTO
    {
        public ICollection<SinhVienDTO>? SinhViens { get; set; } = new List<SinhVienDTO>();
        public ICollection<GiangVienDTO>? GiangViens { get; set; } = new List<GiangVienDTO>();
        public ICollection<HocPhanDTO>? HocPhans { get; set; } = new List<HocPhanDTO>();
    }
}
