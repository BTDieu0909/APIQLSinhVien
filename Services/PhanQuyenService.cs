using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.PhanQuyens;
using APIQLSinhVien.Models.Entities;
using AutoMapper;

namespace APIQLSinhVien.Services
{
    public class PhanQuyenService : IPhanQuyenService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILopHocPhanService _lopHocPhanService;

        public PhanQuyenService(
            QLSVDBContext context,
            IMapper mapper,
            ILopHocPhanService lopHocPhanService)
        {
            _context = context;
            _mapper = mapper;
            _lopHocPhanService = lopHocPhanService;
        }

        public async Task<PaginatedList<PhanQuyenDetailDTO>> GetAllAsync(PhanQuyenFilterDTO filter)
        {
            var query = BuildQuery(filter);
            var paged = await PaginatedList<PhanQuyen>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var items = _mapper.Map<List<PhanQuyenDetailDTO>>(paged);
            return new PaginatedList<PhanQuyenDetailDTO>(items, paged.TotalCount, paged.PageIndex, paged.PageSize);
        }

        public async Task<PhanQuyenDetailDTO> GetByIdAsync(int id, PhanQuyenFilterDTO filter)
        {
            var entity = await BuildQuery(filter).FirstOrDefaultAsync(p => p.Id == id);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy phân quyền ID={id}");
            return _mapper.Map<PhanQuyenDetailDTO>(entity);
        }

        public async Task<PhanQuyenDTO> CreateAsync(PhanQuyenCreateDTO createDto)
        {
            var entity = _mapper.Map<PhanQuyen>(createDto);
            if (await _context.PhanQuyens.AnyAsync(p => p.TenQuyen == entity.TenQuyen))
                throw new InvalidOperationException($"Tên quyền '{entity.TenQuyen}' đã tồn tại.");

            _context.PhanQuyens.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<PhanQuyenDTO>(entity);
        }

        public async Task UpdateAsync(int id, PhanQuyenUpdateDTO updateDto)
        {
            var entity = await _context.PhanQuyens.FindAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy phân quyền ID={id}.");

            if (entity.TenQuyen == "Admin" && updateDto.TenQuyen != "Admin")
                throw new InvalidOperationException("Không thể đổi tên quyền Admin.");

            _mapper.Map(updateDto, entity);
            await _context.SaveChangesAsync();
        }

        public Task SoftDeleteAsync(IEnumerable<int> ids)
            => ExecuteMulti(ids, SoftDeleteLogic);

        public Task ForceSoftDeleteAsync(IEnumerable<int> ids)
            => ExecuteMulti(ids, ForceSoftDeleteLogic);

        public Task RestoreAsync(IEnumerable<int> ids)
            => ExecuteMulti(ids, RestoreLogic);

        private async Task ExecuteMulti(IEnumerable<int> ids, Func<PhanQuyen, Task<string>> op)
        {
            var list = ids?.ToList() ?? new List<int>();
            if (!list.Any())
                throw new ArgumentException("Danh sách ID không được rỗng.");

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var entities = await _context.PhanQuyens
                    .Include(p => p.TaiKhoans)
                    .Where(p => list.Contains(p.Id))
                    .ToListAsync();

                var missing = list.Except(entities.Select(e => e.Id));
                if (missing.Any())
                    throw new KeyNotFoundException($"Không tìm thấy ID: {string.Join(", ", missing)}");

                var errors = new List<string>();
                foreach (var e in entities)
                {
                    var err = await op(e);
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

        private Task<string> SoftDeleteLogic(PhanQuyen p)
        {
            if (p.TenQuyen == "Admin")
                return Task.FromResult($"Không thể xóa phân quyền Admin (ID={p.Id}).");
            if (!p.TrangThai)
                return Task.FromResult($"ID={p.Id} đã bị xóa.");
            p.TrangThai = false;
            return Task.FromResult<string>(null);
        }

        private async Task<string> ForceSoftDeleteLogic(PhanQuyen p)
        {
            var err = await SoftDeleteLogic(p);
            if (err != null) return err;

            var accs = await _context.TaiKhoans
                .Where(t => t.IdPhanQuyen == p.Id && t.TrangThai)
                .ToListAsync();

            foreach (var acc in accs)
            {
                acc.TrangThai = false;
                await ProcessCascadeAsync(acc.TenDangNhap, false);
            }
            return null;
        }

        private async Task<string> RestoreLogic(PhanQuyen p)
        {
            if (p.TrangThai)
                return $"ID={p.Id} chưa bị xóa.";
            p.TrangThai = true;

            var candidates = await _context.TaiKhoans
                .Where(t => t.IdPhanQuyen == p.Id && !t.TrangThai)
                .ToListAsync();       

            var accounts = candidates
                .Where(t => t.DangHoatDong) 
                .ToList();

            foreach (var acc in accounts)
            {
                acc.TrangThai = true;
                await ProcessCascadeAsync(acc.TenDangNhap, true);
            }
            return null;
        }

        private async Task ProcessCascadeAsync(string tenDn, bool restore)
        {
            var sv = await _context.SinhViens.FindAsync(tenDn);
            if (sv != null) sv.TrangThai = restore;

            var gv = await _context.GiangViens.FindAsync(tenDn);
            if (gv != null) gv.TrangThai = restore;

            var results = await _context.KetQuaHocTap
                .Where(k => k.TenDangNhapSV == tenDn)
                .ToListAsync();
            foreach (var kq in results)
            {
                kq.TrangThai = restore;
                if (restore)
                    await _lopHocPhanService.CapNhatSiSoAsync(kq.MaLopHocPhan, kq.MaHocKy);
            }
        }

        private IQueryable<PhanQuyen> BuildQuery(PhanQuyenFilterDTO f)
        {
            var q = _context.PhanQuyens.Include(p => p.TaiKhoans).AsQueryable();
            if (!string.IsNullOrWhiteSpace(f.TenQuyen))
                q = q.Where(p => p.TenQuyen.Contains(f.TenQuyen));
            if (f.TrangThai.HasValue)
                q = q.Where(p => p.TrangThai == f.TrangThai.Value);
            return q.OrderBy(p => p.Id);
        }
    }
}
