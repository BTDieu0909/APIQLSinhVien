using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.HocKys;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Interfaces
{
    public interface IHocKyService
    {
        Task<PaginationDTO<HocKyDetailDTO>> GetAllAsync(HocKyFilterDTO filter);
        Task<HocKyDetailDTO> GetByIdAsync(string maHocKy, HocKyFilterDTO filter);
        Task<HocKyDTO> CreateAsync(HocKyCreateDTO createDto);
        Task UpdateAsync(string maHocKy, HocKyUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<string> maHocKys);
        Task RestoreAsync(IEnumerable<string> maHocKys);
    }
}
