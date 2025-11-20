using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TietHocs;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class TietHocService : ITietHocService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;

        public TietHocService(QLSVDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaginationDTO<TietHocDetailDTO>> GetAllAsync(TietHocFilterDTO filter)
        {
            var query = BuildQuery(filter);
            var paged = await PaginatedList<TietHoc>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var items = _mapper.Map<List<TietHocDetailDTO>>(paged);

            return new PaginationDTO<TietHocDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = items
            };
        }

        public async Task<TietHocDetailDTO> GetByIdAsync(string id, TietHocFilterDTO filter)
        {
            var entity = await BuildQuery(filter).FirstOrDefaultAsync(th => th.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy tiết học '{id}'.");
            return _mapper.Map<TietHocDetailDTO>(entity);
        }

        public async Task<TietHocDetailDTO> CreateAsync(TietHocCreateDTO createDto)
        {
            if (await _context.TietHocs.AnyAsync(th => th.Id == createDto.Id))
                throw new InvalidOperationException($"Id '{createDto.Id}' đã tồn tại.");

            var entity = _mapper.Map<TietHoc>(createDto);
            _context.TietHocs.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<TietHocDetailDTO>(entity);
        }

        public async Task UpdateAsync(string id, TietHocUpdateDTO updateDto)
        {
            if (id != updateDto.Id)
                throw new ArgumentException("Id không khớp.");

            var entity = await _context.TietHocs.FindAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy tiết học '{id}'.");

            _mapper.Map(updateDto, entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(IEnumerable<string> ids)
        {
            var list = ids?.ToList() ?? new List<string>();
            if (!list.Any())
                throw new ArgumentException("Danh sách Id không được rỗng.");

            var entities = await _context.TietHocs
                .Include(th => th.LopHocPhans)
                .Where(th => list.Contains(th.Id))
                .ToListAsync();

            var missing = list.Except(entities.Select(e => e.Id)).ToList();
            if (missing.Any())
                throw new KeyNotFoundException($"Không tìm thấy Id: {string.Join(", ", missing)}");

            foreach (var th in entities)
            {
                th.TrangThai = false;
                foreach (var lop in th.LopHocPhans ?? Enumerable.Empty<LopHocPhan>())
                    lop.TrangThai = false;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RestoreAsync(IEnumerable<string> ids)
        {
            var list = ids?.ToList() ?? new List<string>();
            if (!list.Any())
                throw new ArgumentException("Danh sách Id không được rỗng.");

            var entities = await _context.TietHocs
                .Include(th => th.LopHocPhans)
                .Where(th => list.Contains(th.Id))
                .ToListAsync();

            var missing = list.Except(entities.Select(e => e.Id)).ToList();
            if (missing.Any())
                throw new KeyNotFoundException($"Không tìm thấy Id: {string.Join(", ", missing)}");

            foreach (var th in entities)
            {
                th.TrangThai = true;
                foreach (var lop in th.LopHocPhans ?? Enumerable.Empty<LopHocPhan>())
                    lop.TrangThai = true;
            }

            await _context.SaveChangesAsync();
        }

        private IQueryable<TietHoc> BuildQuery(TietHocFilterDTO filter)
        {
            var q = _context.TietHocs
                .Include(th => th.LopHocPhans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.Id))
                q = q.Where(th => th.Id.Contains(filter.Id));
            if (filter.Thu.HasValue)
                q = q.Where(th => th.Thu == filter.Thu.Value);
            if (filter.TrangThai.HasValue)
                q = q.Where(th => th.TrangThai == filter.TrangThai.Value);

            return q.OrderBy(th => th.Thu).ThenBy(th => th.TietDau);
        }
    }
}
