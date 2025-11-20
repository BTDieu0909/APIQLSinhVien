using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.Entities;
using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Helpers;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Humanizer;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class KetQuaHocTapService : IKetQuaHocTapService
    {
        private readonly QLSVDBContext _context;
        private readonly ILopHocPhanService _lopHocPhanService;
        private readonly IKetQuaHocTapService _ketQuaHocTapService;
        private readonly IMapper _mapper;

        public KetQuaHocTapService(
            QLSVDBContext context,
            ILopHocPhanService lopHocPhanService,
            IMapper mapper)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _lopHocPhanService = lopHocPhanService ?? throw new ArgumentNullException(nameof(lopHocPhanService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task TinhDiemTongKet(string tenDangNhapSV, string maLopHocPhan, string maHocKy)
        {
            var kq = await TimKetQua(tenDangNhapSV, maLopHocPhan, maHocKy);
            kq.DiemTongKet = kq.DiemQT * 0.4m + kq.DiemThi * 0.6m;
            await _context.SaveChangesAsync();
        }

        public async Task TinhXepLoai(string tenDangNhapSV, string maLopHocPhan, string maHocKy)
        {
            var kq = await TimKetQua(tenDangNhapSV, maLopHocPhan, maHocKy);
            var diem4 = kq.DiemTongKet switch
            {
                >= 9.0m => 4.0m,
                >= 8.0m => 3.6m,
                >= 6.5m => 3.2m,
                >= 5.0m => 2.5m,
                >= 4.0m => 2.0m,
                _ => 0.0m
            };
            kq.DiemHe4 = diem4;
            kq.XepLoai = diem4 switch
            {
                >= 3.6m => "A+",
                >= 3.2m => "A",
                >= 2.5m => "B",
                >= 2.0m => "C",
                >= 1.0m => "D",
                _ => "F"
            };
            await _context.SaveChangesAsync();
        }

        public async Task<PaginationDTO<KetQuaHocTapDetailDTO>> GetAllAsync(KetQuaHocTapFilterDTO filter)
        {
            if (filter.PageIndex <= 0)
                throw new ArgumentException("PageIndex phải lớn hơn 0.");

            var page = await PaginatedList<KetQuaHocTap>
                .CreateAsync(BuildQuery(filter), filter.PageIndex, filter.PageSize);

            var items = _mapper.Map<List<KetQuaHocTapDetailDTO>>(page);

            return new PaginationDTO<KetQuaHocTapDetailDTO>
            {
                PageIndex = page.PageIndex,
                PageSize = page.PageSize,
                TotalCount = page.TotalCount,
                Items = items
            };
        }

        public async Task<KetQuaHocTapDetailDTO> GetByKeyAsync(string tenSV, string maLop, string maHK)
        {
            var ketQuaHocTap = await _context.KetQuaHocTap
                .Include(k => k.LopHocPhan)
                .Include(k => k.SinhVien)
                .Where(k => k.TenDangNhapSV == tenSV && k.MaLopHocPhan == maLop && k.MaHocKy == maHK)
                .FirstOrDefaultAsync();
            var ketQuaHocTapDto = _mapper.Map<KetQuaHocTapDetailDTO>(ketQuaHocTap);
            return ketQuaHocTapDto;
        }

        public async Task UpdateAsync(string tenSV, string maLop, string maHK, KetQuaHocTapUpdateDTO updateDTO)
        {
            var ketQuaHocTap = await _context.KetQuaHocTap.FindAsync(tenSV, maLop, maHK) ?? throw new KeyNotFoundException();
            _mapper.Map(updateDTO, ketQuaHocTap);
            await _context.SaveChangesAsync();
            await TinhDiemTongKet(tenSV, maLop, maHK);
            await TinhXepLoai(tenSV, maLop, maHK);
        }
        public async Task<KetQuaHocTapDTO> SaveOrTransferAsync(KetQuaHocTapCreateDTO createDto)
        {
            var lopMoi = await LoadTargetClassAsync(createDto.MaLopHocPhan, createDto.MaHocKy);
            var lopCu = await GetRegisteredClassByHocPhanAsync(createDto.TenDangNhapSV, createDto.MaHocKy, lopMoi.HocPhan.MaHP);

            if (lopCu == null)
            {
                return await RegisterAsync(createDto);
            }

            if (lopCu.MaLopHocPhan == createDto.MaLopHocPhan)
                throw new InvalidOperationException("Sinh viên đã đăng ký lớp học phần này rồi.");

            var transferDto = new KetQuaHocTapTransferDTO
            {
                TenDangNhapSV = createDto.TenDangNhapSV,
                MaHocKy = createDto.MaHocKy,
                MaLopHocPhanSource = lopCu.MaLopHocPhan,
                MaLopHocPhanDestination = createDto.MaLopHocPhan
            };

            await TransferAsync(transferDto);

            var updated = await _context.KetQuaHocTap
                .AsNoTracking()
                .FirstOrDefaultAsync(k =>
                    k.TenDangNhapSV == createDto.TenDangNhapSV &&
                    k.MaHocKy == createDto.MaHocKy &&
                    k.MaLopHocPhan == createDto.MaLopHocPhan);

            return _mapper.Map<KetQuaHocTapDTO>(updated!);
        }

        private async Task<LopHocPhan> LoadTargetClassAsync(string maLop, string maHocKy)
        {
            var lop = await _context.LopHocPhans
                .Include(l => l.HocPhan)
                .Include(l => l.TietHoc)
                .FirstOrDefaultAsync(l =>
                    l.MaLopHocPhan == maLop &&
                    l.MaHocKy == maHocKy);
            if (lop == null)
                throw new KeyNotFoundException("Lớp học phần không tồn tại.");
            return lop;
        }

        private async Task<LopHocPhan?> GetRegisteredClassByHocPhanAsync(string tenSV, string maHocKy, string maHocPhan)
        {
            var entry = await _context.KetQuaHocTap
                .Include(k => k.LopHocPhan)
                    .ThenInclude(l => l.HocPhan)
                .FirstOrDefaultAsync(k =>
                    k.TenDangNhapSV == tenSV &&
                    k.MaHocKy == maHocKy &&
                    k.LopHocPhan.HocPhan.MaHP == maHocPhan);
            return entry?.LopHocPhan;
        }

        public async Task<KetQuaHocTapDTO> RegisterAsync(KetQuaHocTapCreateDTO createDTO)
        {
            bool exists = await _context.KetQuaHocTap.AnyAsync(k =>
                k.TenDangNhapSV == createDTO.TenDangNhapSV &&
                k.MaLopHocPhan == createDTO.MaLopHocPhan &&
                k.MaHocKy == createDTO.MaHocKy);
            if (exists)
                throw new InvalidOperationException("Kết quả học tập đã tồn tại.");

            var lop = await _context.LopHocPhans
                .Include(l => l.TietHoc)
                .FirstOrDefaultAsync(l =>
                    l.MaLopHocPhan == createDTO.MaLopHocPhan &&
                    l.MaHocKy == createDTO.MaHocKy);
            if (lop == null)
                throw new KeyNotFoundException("Lớp học phần không tồn tại.");

            bool conflict = await HasStudentScheduleConflict(
                createDTO.TenDangNhapSV,
                lop.TietHocId,
                lop.TietHoc.Thu);
            if (conflict)
                throw new InvalidOperationException("Xung đột lịch học.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var entity = _mapper.Map<KetQuaHocTap>(createDTO);
                _context.KetQuaHocTap.Add(entity);
                await _context.SaveChangesAsync();

                await _lopHocPhanService.CapNhatSiSoAsync(entity.MaLopHocPhan, entity.MaHocKy);
                await TinhDiemTongKet(entity.TenDangNhapSV, entity.MaLopHocPhan, entity.MaHocKy);
                await TinhXepLoai(entity.TenDangNhapSV, entity.MaLopHocPhan, entity.MaHocKy);

                await tx.CommitAsync();
                return _mapper.Map<KetQuaHocTapDTO>(entity);
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task TransferAsync(KetQuaHocTapTransferDTO transferDTO)
        {
            if (transferDTO.MaLopHocPhanSource == transferDTO.MaLopHocPhanDestination)
                throw new ArgumentException("Lớp nguồn và đích không được trùng.");

            var src = await _context.KetQuaHocTap
                .FirstOrDefaultAsync(k =>
                    k.TenDangNhapSV == transferDTO.TenDangNhapSV &&
                    k.MaLopHocPhan == transferDTO.MaLopHocPhanSource &&
                    k.MaHocKy == transferDTO.MaHocKy);
            if (src == null)
                throw new KeyNotFoundException("Không tìm thấy kết quả học tập nguồn.");

            var destLop = await _context.LopHocPhans
                .Include(l => l.TietHoc)
                .FirstOrDefaultAsync(l =>
                    l.MaLopHocPhan == transferDTO.MaLopHocPhanDestination &&
                    l.MaHocKy == transferDTO.MaHocKy);
            if (destLop == null)
                throw new KeyNotFoundException("Lớp đích không tồn tại.");

            bool conflict = await HasStudentScheduleConflict(
                transferDTO.TenDangNhapSV,
                destLop.TietHocId,
                destLop.TietHoc.Thu,
                transferDTO.MaLopHocPhanSource);
            if (conflict)
                throw new InvalidOperationException("Sinh viên đã có lớp khác trùng tiết và ngày này.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var newKq = new KetQuaHocTap
                {
                    TenDangNhapSV = transferDTO.TenDangNhapSV,
                    MaLopHocPhan = transferDTO.MaLopHocPhanDestination,
                    MaHocKy = transferDTO.MaHocKy,
                };

                _context.KetQuaHocTap.Add(newKq);
                _context.KetQuaHocTap.Remove(src);
                await _context.SaveChangesAsync();

                await _lopHocPhanService.CapNhatSiSoAsync(transferDTO.MaLopHocPhanSource, transferDTO.MaHocKy);
                await _lopHocPhanService.CapNhatSiSoAsync(transferDTO.MaLopHocPhanDestination, transferDTO.MaHocKy);

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> CancelRegistrationAsync(KetQuaHocTapKeyDTO keyDto)
        {
            var record = await _context.KetQuaHocTap
                .FirstOrDefaultAsync(kq =>
                    kq.TenDangNhapSV == keyDto.TenDangNhapSV &&
                    kq.MaLopHocPhan == keyDto.MaLopHocPhan &&
                    kq.MaHocKy == keyDto.MaHocKy);

            if (record == null)
                return false;

            _context.KetQuaHocTap.Remove(record);
            await _context.SaveChangesAsync();

            var lop = await _context.LopHocPhans.FindAsync(keyDto.MaLopHocPhan, keyDto.MaHocKy);
            if (lop != null)
            {
                lop.SiSo = await _context.KetQuaHocTap
                    .CountAsync(k => k.MaLopHocPhan == keyDto.MaLopHocPhan && k.TrangThai);
                await _context.SaveChangesAsync();
            }

            return true;
        }

        public async Task<List<KetQuaHocTapInformationDTO>> GetByStudentAsync(string tenSV)
        {
            var ketQuaHocTap = await _context.KetQuaHocTap
                .Include(k => k.LopHocPhan)
                    .ThenInclude(k => k.HocPhan)
                .Where(k => k.TenDangNhapSV == tenSV).ToListAsync();
            var ketQuaHocTapDto = _mapper.Map<List<KetQuaHocTapInformationDTO>>(ketQuaHocTap);
            return ketQuaHocTapDto;
        }

        public async Task SoftDeleteAsync(string tenSV, string maLop, string maHK)
        {
            var kq = await TimKetQua(tenSV, maLop, maHK);
            if (kq.TrangThai == false)
                throw new InvalidOperationException("Kết quả học tập đã bị xóa.");

            kq.TrangThai = false;
            await _context.SaveChangesAsync();
        }

        public async Task RestoreAsync(string tenSV, string maLop, string maHK)
        {
            var kq = await TimKetQua(tenSV, maLop, maHK);

            if (kq.TrangThai == true)
                throw new InvalidOperationException("Kết quả học tập chưa bị xóa.");
            var lop = await _context.LopHocPhans
                .FirstOrDefaultAsync(l => l.MaLopHocPhan == maLop && l.MaHocKy == maHK);

            if (lop == null)
                throw new InvalidOperationException("Không tìm thấy lớp học phần.");

            if (!lop.DangDay)
                throw new InvalidOperationException("Không thể khôi phục vì lớp học phần không hoạt động.");

            kq.TrangThai = true;
            await _context.SaveChangesAsync();
        }

        public async Task MultiSoftDeleteAsync(KetQuaHocTapMultiDTO multiDTO)
        {
            foreach (var key in multiDTO.Keys)
                await SoftDeleteAsync(key.TenDangNhapSV, key.MaLopHocPhan, key.MaHocKy);
        }

        public async Task MultiRestoreAsync(KetQuaHocTapMultiDTO multiDTO)
        {
            foreach (var key in multiDTO.Keys)
                await SoftDeleteAsync(key.TenDangNhapSV, key.MaLopHocPhan, key.MaHocKy);
        }

        public async Task UpdateSiSoForKeysAsync(KetQuaHocTapMultiDTO multiDTO)
        {
            var lopGroups = multiDTO.Keys.Select(k => (k.MaLopHocPhan, k.MaHocKy)).Distinct();
            foreach (var (maLop, maHK) in lopGroups)
                await _lopHocPhanService.CapNhatSiSoAsync(maLop, maHK);
        }
        private async Task<bool> HasStudentScheduleConflict(
            string tenSV,
            string tietHocId,
            DayOfWeek thu,
            string? maLopHocPhanExclude = null)
        {
            return await _context.KetQuaHocTap
                .Include(k => k.LopHocPhan)
                    .ThenInclude(l => l.TietHoc)
                .AnyAsync(k =>
                    k.TenDangNhapSV == tenSV &&
                    k.LopHocPhan.TietHocId == tietHocId &&
                    k.LopHocPhan.TietHoc.Thu == thu &&
                    (maLopHocPhanExclude == null
                     || k.MaLopHocPhan != maLopHocPhanExclude) &&
                    k.MaHocKy == k.LopHocPhan.MaHocKy
                );
        }

        private IQueryable<KetQuaHocTap> BuildQuery(KetQuaHocTapFilterDTO filter)
        {
            var query = _context.KetQuaHocTap
                .Include(k => k.LopHocPhan)
                .Include(k => k.SinhVien)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.TenDangNhapSV))
                query = query.Where(k => k.TenDangNhapSV == filter.TenDangNhapSV);
            if (!string.IsNullOrEmpty(filter.MaLopHocPhan))
                query = query.Where(k => k.MaLopHocPhan == filter.MaLopHocPhan);
            if (!string.IsNullOrEmpty(filter.MaHocKy))
                query = query.Where(k => k.MaHocKy == filter.MaHocKy);
            if (filter.TrangThai.HasValue)
                query = query.Where(k => k.TrangThai == filter.TrangThai.Value);
            if (filter.DiemQT.HasValue)
                query = query.Where(k => k.DiemQT == filter.DiemQT.Value);
            if (filter.DiemThi.HasValue)
                query = query.Where(k => k.DiemThi == filter.DiemThi.Value);
            if (filter.DiemTongKet.HasValue)
                query = query.Where(k => k.DiemTongKet == filter.DiemTongKet.Value);
            if (filter.DiemHe4.HasValue)
                query = query.Where(k => k.DiemHe4 == filter.DiemHe4.Value);
            if (!string.IsNullOrEmpty(filter.XepLoai))
                query = query.Where(k => k.XepLoai == filter.XepLoai);

            return query.OrderBy(k => k.TenDangNhapSV);
        }

        private async Task<KetQuaHocTap> TimKetQua(string tenDangNhapSV, string maLop, string maHK)
        {
            var kq = await _context.KetQuaHocTap.FindAsync(tenDangNhapSV, maLop, maHK);
            return kq ?? throw new InvalidOperationException("Kết quả học tập không tồn tại.");
        }
    }
}
