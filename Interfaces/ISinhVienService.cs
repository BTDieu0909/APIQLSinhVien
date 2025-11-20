using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Interfaces
{
    public interface ISinhVienService
    {
        Task<PaginationDTO<SinhVienDetailDTO>> GetAllAsync(SinhVienFilterDTO filter);
        Task<SinhVienDetailDTO> GetByKeyAsync(string tenDangNhap);
        Task<SinhVienDTO> CreateAsync(SinhVienCreateDTO dto);
        Task UpdateAsync(string tenDangNhap, SinhVienUpdateDTO dto);

        Task SoftDeleteAsync(IEnumerable<string> tenDangNhaps);
        Task RestoreAsync(IEnumerable<string> tenDangNhaps);

        Task<SinhVienInformationDTO> GetMyProfileAsync(string tenDangNhap);
        Task<IEnumerable<ThoiKhoaBieuDTO>> GetThoiKhoaBieuAsync(string tenDangNhap);
    }
}
