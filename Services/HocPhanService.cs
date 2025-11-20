using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.Entities;
using APIQLSinhVien.Models.DTOs.HocPhan;
using AutoMapper;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class HocPhanService : IHocPhanService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILopHocPhanService _lopHocPhanService;

        public HocPhanService(
            QLSVDBContext context,
            IMapper mapper,
            ILopHocPhanService lopHocPhanService)
        {
            _context = context;
            _mapper = mapper;
            _lopHocPhanService = lopHocPhanService;
        }

        public async Task<PaginationDTO<HocPhanDetailDTO>> GetHocPhansAsync(HocPhanFilterDTO filter)
        {
            if (filter.PageIndex <= 0)
                throw new ArgumentException("PageIndex phải lớn hơn 0");

            var query = BuildQuery(filter);
            var paginated = await PaginatedList<HocPhan>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var items = _mapper.Map<List<HocPhanDetailDTO>>(paginated);

            return new PaginationDTO<HocPhanDetailDTO>
            {
                PageIndex = paginated.PageIndex,
                PageSize = paginated.PageSize,
                TotalCount = paginated.TotalCount,
                Items = items
            };
        }
        public async Task<HocPhanDetailDTO> GetHocPhanByIdAsync(string maHP, HocPhanFilterDTO filter)
        {
            var query = BuildQuery(filter);
            var hocPhan = await query.FirstOrDefaultAsync(hp => hp.MaHP == maHP);
            if (hocPhan == null)
                throw new KeyNotFoundException($"Không tìm thấy học phần với mã '{maHP}'");

            return _mapper.Map<HocPhanDetailDTO>(hocPhan);
        }

        public async Task<HocPhanDTO> CreateHocPhanAsync(HocPhanCreateDTO dto)
        {
            if (HocPhanExists(dto.MaHP))
                throw new InvalidOperationException($"Mã học phần '{dto.MaHP}' đã tồn tại.");

            var entity = _mapper.Map<HocPhan>(dto);
            _context.HocPhans.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<HocPhanDTO>(entity);
        }

        public async Task UpdateHocPhanAsync(string maHP, HocPhanUpdateDTO dto)
        {
            var entity = await _context.HocPhans.FindAsync(maHP);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy học phần với mã '{maHP}'");

            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
        }

        public async Task<string> SoftDeleteAsync(string maHP)
        {
            var hocPhan = await _context.HocPhans
                .Include(hp => hp.LopHocPhans)
                    .ThenInclude(lhp => lhp.KetQuaHocTaps)
                .FirstOrDefaultAsync(hp => hp.MaHP == maHP);

            if (hocPhan == null)
                return $"Không tìm thấy học phần với mã '{maHP}'";

            if (!hocPhan.TrangThai)
                return $"Học phần với mã '{maHP}' đã bị xóa trước đó.";

            hocPhan.TrangThai = false;

            foreach (var lhp in hocPhan.LopHocPhans.Where(l => l.TrangThai))
            {
                lhp.TrangThai = false;
                foreach (var kq in lhp.KetQuaHocTaps.Where(k => k.TrangThai))
                {
                    kq.TrangThai = false;
                    await _lopHocPhanService.CapNhatSiSoAsync(lhp.MaLopHocPhan, lhp.MaHocKy);
                }
            }

            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<string> RestoreAsync(string maHP)
        {
            var hocPhan = await _context.HocPhans
                .Include(hp => hp.Khoa)
                .Include(hp => hp.LopHocPhans)
                    .ThenInclude(lhp => lhp.HocKy)
                .Include(hp => hp.LopHocPhans)
                    .ThenInclude(lhp => lhp.GiangVien)
                .Include(hp => hp.LopHocPhans)
                    .ThenInclude(lhp => lhp.KetQuaHocTaps)
                .FirstOrDefaultAsync(hp => hp.MaHP == maHP);

            if (hocPhan == null)
                return $"Không tìm thấy học phần với mã '{maHP}'";

            if (hocPhan.TrangThai)
                return $"Học phần với mã '{maHP}' chưa bị xóa.";

            if (!hocPhan.DangHoatDong)
                return $"Học phần '{maHP}' không còn hoạt động.";

            if (hocPhan.Khoa != null && !hocPhan.Khoa.DangHoatDong)
                return $"Khoa '{hocPhan.MaKhoa}' của học phần '{maHP}' không còn hoạt động.";

            hocPhan.TrangThai = true;

            foreach (var lhp in hocPhan.LopHocPhans.Where(l => !l.TrangThai))
            {
                if (lhp.HocKy != null && !lhp.HocKy.TrangThai)
                    return $"Học kỳ '{lhp.MaHocKy}' của lớp '{lhp.MaLopHocPhan}' không hoạt động.";

                if (lhp.GiangVien != null && !lhp.GiangVien.TrangThai)
                    return $"Giảng viên '{lhp.TenDangNhapGV}' không hoạt động.";

                lhp.TrangThai = true;

                foreach (var kq in lhp.KetQuaHocTaps.Where(k => !k.TrangThai))
                {
                    kq.TrangThai = true;
                    await _lopHocPhanService.CapNhatSiSoAsync(lhp.MaLopHocPhan, lhp.MaHocKy);
                }
            }

            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<List<string>> MultiSoftDeleteAsync(IEnumerable<string> maHPs)
        {
            var errors = new List<string>();
            foreach (var ma in maHPs)
            {
                var err = await SoftDeleteAsync(ma);
                if (!string.IsNullOrEmpty(err)) errors.Add(err);
            }
            return errors;
        }

        public async Task<List<string>> MultiRestoreAsync(IEnumerable<string> maHPs)
        {
            var errors = new List<string>();
            foreach (var ma in maHPs)
            {
                var err = await RestoreAsync(ma);
                if (!string.IsNullOrEmpty(err)) errors.Add(err);
            }
            return errors;
        }

        private IQueryable<HocPhan> BuildQuery(HocPhanFilterDTO filter)
        {
            var query = _context.HocPhans
                .Include(hp => hp.Khoa)
                .Include(hp => hp.LopHocPhans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.MaHP))
                query = query.Where(hp => hp.MaHP.Contains(filter.MaHP));
            if (filter.SoTinChi.HasValue)
                query = query.Where(hp => hp.SoTinChi == filter.SoTinChi.Value);
            if (filter.BatBuoc.HasValue)
                query = query.Where(hp => hp.BatBuoc == filter.BatBuoc);
            if (!string.IsNullOrWhiteSpace(filter.MaKhoa))
                query = query.Where(hp => hp.MaKhoa == filter.MaKhoa);
            if (filter.TrangThai.HasValue)
                query = query.Where(hp => hp.TrangThai == filter.TrangThai);
            if (filter.NgayBatDauHocPhan.HasValue)
                query = query.Where(hp => hp.NgayBatDauHocPhan.Date == filter.NgayBatDauHocPhan.Value.Date);
            if (filter.NgayKetThucHocPhan.HasValue)
                query = query.Where(hp => hp.NgayKetThucHocPhan.HasValue && hp.NgayKetThucHocPhan.Value.Date == filter.NgayKetThucHocPhan.Value.Date);

            return query.OrderBy(hp => hp.MaHP);
        }

        private bool HocPhanExists(string maHP)
            => _context.HocPhans.Any(hp => hp.MaHP == maHP);
    }
}
