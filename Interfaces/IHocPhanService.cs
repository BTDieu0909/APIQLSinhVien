using APIQLSinhVien.Models.DTOs.HocPhan;
using APIQLSinhVien.Models.DTOs.Pagination;

public interface IHocPhanService
{
    Task<PaginationDTO<HocPhanDetailDTO>> GetHocPhansAsync(HocPhanFilterDTO filter);
    Task<HocPhanDetailDTO> GetHocPhanByIdAsync(string maHP, HocPhanFilterDTO filter);
    Task<HocPhanDTO> CreateHocPhanAsync(HocPhanCreateDTO createDto);
    Task UpdateHocPhanAsync(string maHP, HocPhanUpdateDTO updateDto);
    Task<string> SoftDeleteAsync(string maHP);
    Task<string> RestoreAsync(string maHP);
    Task<List<string>> MultiSoftDeleteAsync(IEnumerable<string> maHPs);
    Task<List<string>> MultiRestoreAsync(IEnumerable<string> maHPs);
}
