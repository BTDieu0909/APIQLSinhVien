using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.PhanQuyens;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.Entities;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanDetailDTO : TaiKhoanDTO
    {
        public PhanQuyenDTO? PhanQuyen { get; set; }
        public SinhVienDTO? SinhVien { get; set; }
        public GiangVienDTO? GiangVien { get; set; }
    }
}
