using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.HocKys;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class HocKyService : IHocKyService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILopHocPhanService _lopHocPhanService;

        public HocKyService(
            QLSVDBContext context,
            IMapper mapper,
            ILopHocPhanService lopHocPhanService)
        {
            _context = context;
            _mapper = mapper;
            _lopHocPhanService = lopHocPhanService;
        }

        public async Task<PaginationDTO<HocKyDetailDTO>> GetAllAsync(HocKyFilterDTO filter)
        {
            if (filter.PageIndex <= 0)
                throw new ArgumentException("PageIndex phải lớn hơn 0");

            var query = BuildQuery(filter);
            var paged = await PaginatedList<HocKy>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var items = _mapper.Map<List<HocKyDetailDTO>>(paged);

            return new PaginationDTO<HocKyDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = items
            };
        }

        public async Task<HocKyDetailDTO> GetByIdAsync(string maHocKy, HocKyFilterDTO filter)
        {
            var query = BuildQuery(filter);
            var entity = await query.FirstOrDefaultAsync(hk => hk.MaHocKy == maHocKy);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy học kỳ '{maHocKy}'.");
            return _mapper.Map<HocKyDetailDTO>(entity);
        }

        public async Task<HocKyDTO> CreateAsync(HocKyCreateDTO createDto)
        {
            var entity = _mapper.Map<HocKy>(createDto);
            if (await _context.HocKys.AnyAsync(hk => hk.MaHocKy == entity.MaHocKy))
                throw new InvalidOperationException($"Mã học kỳ '{entity.MaHocKy}' đã tồn tại.");

            _context.HocKys.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<HocKyDTO>(entity);
        }

        public async Task UpdateAsync(string maHocKy, HocKyUpdateDTO updateDto)
        {
            var entity = await _context.HocKys.FindAsync(maHocKy);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy học kỳ '{maHocKy}'.");

            _mapper.Map(updateDto, entity);
            await _context.SaveChangesAsync();
        }

        public Task SoftDeleteAsync(IEnumerable<string> maHocKys)
            => ExecuteMultiOperation(maHocKys, SoftDeleteLogic);

        public Task RestoreAsync(IEnumerable<string> maHocKys)
            => ExecuteMultiOperation(maHocKys, RestoreLogic);

        private async Task ExecuteMultiOperation(
            IEnumerable<string> keys,
            Func<HocKy, Task<string>> operation)
        {
            var list = keys?.ToList() ?? new List<string>();
            if (!list.Any())
                throw new ArgumentException("Danh sách mã học kỳ không được rỗng.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var entities = await _context.HocKys
                    .Include(hk => hk.LopHocPhans)
                        .ThenInclude(lhp => lhp.KetQuaHocTaps)
                    .Where(hk => list.Contains(hk.MaHocKy))
                    .ToListAsync();

                var found = entities.Select(hk => hk.MaHocKy).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missing = list.Except(found);
                if (missing.Any())
                    throw new KeyNotFoundException($"Không tìm thấy học kỳ: {string.Join(", ", missing)}");

                var errors = new List<string>();
                foreach (var hk in entities)
                {
                    var err = await operation(hk);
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

        private Task<string> SoftDeleteLogic(HocKy hk)
        {
            if (!hk.TrangThai)
                return Task.FromResult($"Học kỳ '{hk.MaHocKy}' đã bị xóa trước đó.");

            hk.TrangThai = false;
            foreach (var lhp in hk.LopHocPhans.Where(l => l.TrangThai))
                lhp.TrangThai = false;

            return Task.FromResult<string>(null);
        }

        private async Task<string> RestoreLogic(HocKy hk)
        {
            if (hk.TrangThai)
                return $"Học kỳ '{hk.MaHocKy}' chưa bị xóa.";
            if (!hk.DangHoatDong)
                return $"Học kỳ '{hk.MaHocKy}' không còn hoạt động.";

            hk.TrangThai = true;
            foreach (var lhp in hk.LopHocPhans.Where(l => !l.TrangThai))
            {
                lhp.TrangThai = true;
                if (lhp.KetQuaHocTaps != null)
                {
                    foreach (var kq in lhp.KetQuaHocTaps.Where(k => k.TrangThai))
                        await _lopHocPhanService.CapNhatSiSoAsync(lhp.MaLopHocPhan, hk.MaHocKy);
                }
            }

            return null;
        }

        private IQueryable<HocKy> BuildQuery(HocKyFilterDTO filter)
        {
            var q = _context.HocKys
                .Include(hk => hk.LopHocPhans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.MaHocKy))
                q = q.Where(hk => hk.MaHocKy.Contains(filter.MaHocKy));
            if (filter.HocKySo.HasValue)
                q = q.Where(hk => hk.HocKySo == filter.HocKySo);
            if (filter.TrangThai.HasValue)
                q = q.Where(hk => hk.TrangThai == filter.TrangThai);
            if (filter.NgayBatDauHocKy.HasValue)
                q = q.Where(hk => hk.NgayBatDauHocKy.Date == filter.NgayBatDauHocKy.Value.Date);
            if (filter.NgayKetThucHocKy.HasValue)
                q = q.Where(hk => hk.NgayKetThucHocKy.HasValue &&
                                  hk.NgayKetThucHocKy.Value.Date == filter.NgayKetThucHocKy.Value.Date);

            return q.OrderBy(hk => hk.MaHocKy);
        }
    }
}
