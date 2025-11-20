using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Interfaces
{
    public interface IGiangVienService
    {
        Task<PaginationDTO<GiangVienDetailDTO>> GetAllAsync(GiangVienFilterDTO filter);
        Task<GiangVienDetailDTO> GetByIdAsync(string tenDangNhap, GiangVienFilterDTO filter);
        Task<GiangVienDTO> CreateAsync(GiangVienCreateDTO createDto);
        Task UpdateAsync(string tenDangNhap, GiangVienUpdateDTO updateDto);
        Task SoftDeleteAsync(IEnumerable<string> tenDangNhaps);
        Task RestoreAsync(IEnumerable<string> tenDangNhaps);
        Task<GiangVienInformationDTO> GetThongTinGiangVienAsync(string tenDangNhap);
        Task<IEnumerable<ThoiKhoaBieuDTO>> GetThoiKhoaBieuAsync(string tenDangNhap);
        Task<IEnumerable<LopHocPhanInformationDTO>> GetLopHocPhanByGiangVienAsync(string tenDangNhap);
        Task<IEnumerable<SinhVienInformationDTO>> GetSinhViensInLopAsync(string tenDangNhapGV, string maLopHocPhan);


    }
}