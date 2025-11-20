using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.PhanQuyens;

namespace APIQLSinhVien.Interfaces
{
    public interface IPhanQuyenService
    {
        Task<PaginatedList<PhanQuyenDetailDTO>> GetAllAsync(PhanQuyenFilterDTO filter);
        Task<PhanQuyenDetailDTO> GetByIdAsync(int id, PhanQuyenFilterDTO filter);
        Task<PhanQuyenDTO> CreateAsync(PhanQuyenCreateDTO createDto);
        Task UpdateAsync(int id, PhanQuyenUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<int> ids);
        Task ForceSoftDeleteAsync(IEnumerable<int> ids);
        Task RestoreAsync(IEnumerable<int> ids);
    }
}
