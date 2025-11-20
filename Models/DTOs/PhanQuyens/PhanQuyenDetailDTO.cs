using APIQLSinhVien.Models.DTOs.TaiKhoans;

namespace APIQLSinhVien.Models.DTOs.PhanQuyens
{
    public class PhanQuyenDetailDTO : PhanQuyenDTO
    {
        
        public List<TaiKhoanDTO> taiKhoans { get; set; } = new List<TaiKhoanDTO>();
    }
}
