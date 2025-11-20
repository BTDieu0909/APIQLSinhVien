using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Interfaces
{
    public interface ILopHocPhanService
    {
        Task<PaginationDTO<LopHocPhanDetailDTO>> GetAllAsync(LopHocPhanFilterDTO filter);
        Task<LopHocPhanDetailDTO> GetByIdAsync(string maLopHocPhan, string maHocKy);
        Task<LopHocPhanDTO> CreateAsync(LopHocPhanCreateDTO createDto);
        Task UpdateLopHocPhanAsync(string maLopHocPhan, string maHocKy, LopHocPhanUpdateDTO dto);
        Task SoftDeleteAsync(string maLopHocPhan, string maHocKy);
        Task RestoreAsync(string maLopHocPhan, string maHocKy);
        Task<IEnumerable<LopHocPhanInformationDTO>> GetByMaHPAsync(string maHP);
        Task CapNhatSiSoAsync(string maLopHocPhan, string maHocKy);
        Task<IEnumerable<LopHocPhanInformationDTO>> GetLopHocPhanTheoHocPhanAsync(string tenDangNhapSV, string maHP);
    }
}
