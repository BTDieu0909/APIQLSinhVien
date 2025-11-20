using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.DTOs.TietHocs;

namespace APIQLSinhVien.Interfaces
{
    public interface ITietHocService
    {
        Task<PaginationDTO<TietHocDetailDTO>> GetAllAsync(TietHocFilterDTO filter);
        Task<TietHocDetailDTO> GetByIdAsync(string id, TietHocFilterDTO filter);
        Task<TietHocDetailDTO> CreateAsync(TietHocCreateDTO createDto);
        Task UpdateAsync(string id, TietHocUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<string> ids);
        Task RestoreAsync(IEnumerable<string> ids);
    }
}
