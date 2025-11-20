using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Interfaces
{
    public interface IKhoaService
    {
        Task<PaginationDTO<KhoaDetailDTO>> GetAllAsync(KhoaFilterDTO filter);
        Task<KhoaDetailDTO> GetByIdAsync(string maKhoa, KhoaFilterDTO filter);
        Task<KhoaDTO> CreateAsync(KhoaCreateDTO createDto);
        Task UpdateAsync(string maKhoa, KhoaUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<string> maKhoas);
        Task RestoreAsync(IEnumerable<string> maKhoas);
    }
}
