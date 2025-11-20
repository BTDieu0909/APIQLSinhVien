using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class KhoaService : IKhoaService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILopHocPhanService _lopHocPhanService;

        public KhoaService(
            QLSVDBContext context,
            IMapper mapper,
            ILopHocPhanService lopHocPhanService)
        {
            _context = context;
            _mapper = mapper;
            _lopHocPhanService = lopHocPhanService;
        }

        public async Task<PaginationDTO<KhoaDetailDTO>> GetAllAsync(KhoaFilterDTO filter)
        {
            var paged = await PaginatedList<Khoa>
                .CreateAsync(BuildQuery(filter), filter.PageIndex, filter.PageSize);

            var dtos = _mapper.Map<List<KhoaDetailDTO>>(paged);

            return new PaginationDTO<KhoaDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = dtos
            };
        }

        public async Task<KhoaDetailDTO> GetByIdAsync(string maKhoa, KhoaFilterDTO filter)
        {
            var entity = await BuildQuery(filter)
                .FirstOrDefaultAsync(k => k.Makhoa == maKhoa);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy khoa '{maKhoa}'.");
            return _mapper.Map<KhoaDetailDTO>(entity);
        }

        public async Task<KhoaDTO> CreateAsync(KhoaCreateDTO createDto)
        {
            var entity = _mapper.Map<Khoa>(createDto);
            if (await _context.Khoas.AnyAsync(k => k.Makhoa == entity.Makhoa))
                throw new InvalidOperationException($"Mã khoa '{entity.Makhoa}' đã tồn tại.");

            _context.Khoas.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<KhoaDTO>(entity);
        }

        public async Task UpdateAsync(string maKhoa, KhoaUpdateDTO updateDto)
        {
            var entity = await _context.Khoas.FindAsync(maKhoa);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy khoa '{maKhoa}'.");

            _mapper.Map(updateDto, entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(IEnumerable<string> maKhoas)
        {
            await ExecuteMulti(maKhoas, SoftDeleteLogic);
        }

        public async Task RestoreAsync(IEnumerable<string> maKhoas)
        {
            await ExecuteMulti(maKhoas, RestoreLogic);
        }

        private async Task ExecuteMulti(
            IEnumerable<string> keys,
            Func<Khoa, Task<string>> operation)
        {
            var list = keys?.ToList() ?? new List<string>();
            if (!list.Any())
                throw new ArgumentException("Danh sách mã khoa không được rỗng.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var entities = await _context.Khoas
                    .Include(k => k.SinhViens)
                    .Include(k => k.GiangViens)
                    .Include(k => k.HocPhans)
                        .ThenInclude(hp => hp.LopHocPhans)
                            .ThenInclude(lhp => lhp.HocKy)
                    .Include(k => k.HocPhans)
                        .ThenInclude(hp => hp.LopHocPhans)
                            .ThenInclude(lhp => lhp.GiangVien)
                    .Include(k => k.HocPhans)
                        .ThenInclude(hp => hp.LopHocPhans)
                            .ThenInclude(lhp => lhp.KetQuaHocTaps)
                    .Where(k => list.Contains(k.Makhoa))
                    .ToListAsync();

                var found = entities.Select(e => e.Makhoa).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missing = list.Except(found).ToList();
                if (missing.Any())
                    throw new KeyNotFoundException($"Không tìm thấy khoa: {string.Join(", ", missing)}");

                var errors = new List<string>();
                foreach (var khoa in entities)
                {
                    var err = await operation(khoa);
                    if (!string.IsNullOrEmpty(err))
                        errors.Add(err);
                }
                if (errors.Any())
                    throw new InvalidOperationException(string.Join("; ", errors));

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        private Task<string> SoftDeleteLogic(Khoa k)
        {
            if (!k.TrangThai)
                return Task.FromResult($"Khoa '{k.Makhoa}' đã bị xóa trước đó.");

            k.TrangThai = false;

            foreach (var sv in k.SinhViens.Where(s => s.TrangThai))
                sv.TrangThai = false;
            foreach (var gv in k.GiangViens.Where(g => g.TrangThai))
                gv.TrangThai = false;

            foreach (var hp in k.HocPhans.Where(hp => hp.TrangThai))
            {
                hp.TrangThai = false;
                foreach (var lhp in hp.LopHocPhans.Where(l => l.TrangThai))
                {
                    lhp.TrangThai = false;
                    foreach (var kq in lhp.KetQuaHocTaps.Where(kq => kq.TrangThai))
                        kq.TrangThai = false;
                }
            }

            return Task.FromResult<string>(null);
        }

        private async Task<string> RestoreLogic(Khoa k)
        {
            if (k.TrangThai)
                return $"Khoa '{k.Makhoa}' chưa bị xóa.";
            if (!k.DangHoatDong)
                return $"Khoa '{k.Makhoa}' đã giải thể và không thể khôi phục.";

            k.TrangThai = true;

            foreach (var sv in k.SinhViens.Where(s => !s.TrangThai))
                sv.TrangThai = true;
            foreach (var gv in k.GiangViens.Where(g => !g.TrangThai))
                gv.TrangThai = true;

            foreach (var hp in k.HocPhans.Where(hp => !hp.TrangThai))
            {
                hp.TrangThai = true;
                foreach (var lhp in hp.LopHocPhans.Where(l => !l.TrangThai))
                {
                    if (lhp.HocKy != null && !lhp.HocKy.TrangThai)
                        return $"Học kỳ '{lhp.MaHocKy}' của lớp '{lhp.MaLopHocPhan}' không hoạt động.";
                    if (lhp.GiangVien != null && !lhp.GiangVien.TrangThai)
                        return $"Giảng viên '{lhp.TenDangNhapGV}' của lớp '{lhp.MaLopHocPhan}' không hoạt động.";

                    lhp.TrangThai = true;
                    foreach (var kq in lhp.KetQuaHocTaps.Where(kq => !kq.TrangThai))
                    {
                        kq.TrangThai = true;
                        await _lopHocPhanService.CapNhatSiSoAsync(lhp.MaLopHocPhan, lhp.MaHocKy);
                    }
                }
            }

            return null;
        }

        private IQueryable<Khoa> BuildQuery(KhoaFilterDTO filter)
        {
            var q = _context.Khoas
                .Include(k => k.SinhViens)
                .Include(k => k.GiangViens)
                .Include(k => k.HocPhans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Makhoa))
                q = q.Where(k => k.Makhoa.Contains(filter.Makhoa));
            if (!string.IsNullOrWhiteSpace(filter.TenKhoa))
                q = q.Where(k => k.TenKhoa.Contains(filter.TenKhoa));
            if (filter.TrangThai.HasValue)
                q = q.Where(k => k.TrangThai == filter.TrangThai.Value);
            if (filter.NgayThanhLap.HasValue)
                q = q.Where(k => k.NgayThanhLap.Date == filter.NgayThanhLap.Value.Date);
            if (filter.NgayKetThuc.HasValue)
                q = q.Where(k => k.NgayKetThuc.HasValue
                                 && k.NgayKetThuc.Value.Date == filter.NgayKetThuc.Value.Date);

            return q.OrderBy(k => k.Makhoa);
        }
    }
}
