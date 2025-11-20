using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Interfaces
{
    public interface IKetQuaHocTapService
    {
        Task TinhDiemTongKet(string tenSV, string maLop, string maHK);
        Task TinhXepLoai(string tenSV, string maLop, string maHK);

        Task<KetQuaHocTapDTO> SaveOrTransferAsync(KetQuaHocTapCreateDTO dto);
        Task<bool> CancelRegistrationAsync(KetQuaHocTapKeyDTO keyDto);

        Task<List<KetQuaHocTapInformationDTO>> GetByStudentAsync(string tenSV);

        Task<PaginationDTO<KetQuaHocTapDetailDTO>> GetAllAsync(KetQuaHocTapFilterDTO filter);
        Task<KetQuaHocTapDetailDTO> GetByKeyAsync(string tenSV, string maLop, string maHK);
        Task UpdateAsync(string tenSV, string maLop, string maHK, KetQuaHocTapUpdateDTO dto);
        Task SoftDeleteAsync(string tenSV, string maLop, string maHK);
        Task RestoreAsync(string tenSV, string maLop, string maHK);
        Task MultiSoftDeleteAsync(KetQuaHocTapMultiDTO multiDTO);
        Task MultiRestoreAsync(KetQuaHocTapMultiDTO multiDTO);
        Task UpdateSiSoForKeysAsync(KetQuaHocTapMultiDTO multiDTO);
    }
}