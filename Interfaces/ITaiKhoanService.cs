using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.DTOs.TaiKhoans;

namespace APIQLSinhVien.Interfaces
{
    public interface ITaiKhoanService
    {
        Task<PaginationDTO<TaiKhoanDetailDTO>> GetAllAsync(TaiKhoanFilterDTO filter);
        Task<TaiKhoanDetailDTO> GetByIdAsync(string tenDangNhap, TaiKhoanFilterDTO filter);
        Task<TaiKhoanDTO> CreateAsync(TaiKhoanCreateDTO createDto);
        Task UpdateAsync(string tenDangNhap, TaiKhoanUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<string> tenDangNhaps);
        Task RestoreAsync(IEnumerable<string> tenDangNhaps);
    }
}
