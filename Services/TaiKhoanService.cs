using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;
        private readonly ILopHocPhanService _lopHocPhanService;

        public TaiKhoanService(
            QLSVDBContext context,
            IMapper mapper,
            ILopHocPhanService lopHocPhanService)
        {
            _context = context;
            _mapper = mapper;
            _lopHocPhanService = lopHocPhanService;
        }

        public async Task<PaginationDTO<TaiKhoanDetailDTO>> GetAllAsync(TaiKhoanFilterDTO filter)
        {
            var q = BuildQuery(filter);
            var paged = await PaginatedList<TaiKhoan>
                .CreateAsync(q, filter.PageIndex, filter.PageSize);

            var dtos = _mapper.Map<List<TaiKhoanDetailDTO>>(paged);

            return new PaginationDTO<TaiKhoanDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = dtos
            };
        }

        public async Task<TaiKhoanDetailDTO> GetByIdAsync(string ten, TaiKhoanFilterDTO filter)
        {
            var entity = await BuildQuery(filter).FirstOrDefaultAsync(t => t.TenDangNhap == ten);
            if (entity == null) throw new KeyNotFoundException($"Không tìm thấy tài khoản '{ten}'.");
            return _mapper.Map<TaiKhoanDetailDTO>(entity);
        }

        public async Task<TaiKhoanDTO> CreateAsync(TaiKhoanCreateDTO dto)
        {
            if (await _context.TaiKhoans.AnyAsync(t => t.TenDangNhap == dto.TenDangNhap))
                throw new InvalidOperationException($"Tên đăng nhập '{dto.TenDangNhap}' đã tồn tại.");

            var entity = _mapper.Map<TaiKhoan>(dto);
            entity.MatKhau = BCrypt.Net.BCrypt.HashPassword(dto.MatKhau);
            _context.TaiKhoans.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<TaiKhoanDTO>(entity);
        }

        public async Task UpdateAsync(string ten, TaiKhoanUpdateDTO dto)
        {
            var entity = await _context.TaiKhoans.FindAsync(ten);
            if (entity == null) throw new KeyNotFoundException($"Không tìm thấy tài khoản '{ten}'.");

            var orig = entity.MatKhau;
            _mapper.Map(dto, entity);
            entity.MatKhau = string.IsNullOrEmpty(dto.MatKhau)
                ? orig
                : BCrypt.Net.BCrypt.HashPassword(dto.MatKhau);

            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(IEnumerable<string> tens)
            => await ExecuteMulti(tens, SoftDeleteLogic);

        public async Task RestoreAsync(IEnumerable<string> tens)
            => await ExecuteMulti(tens, RestoreLogic);

        private async Task ExecuteMulti(
            IEnumerable<string> keys,
            Func<TaiKhoan, Task<string>> op)
        {
            var list = keys?.ToList() ?? new List<string>();
            if (!list.Any()) throw new ArgumentException("Danh sách tên đăng nhập không được rỗng.");

            using var tx = await _context.Database.BeginTransactionAsync();
            var items = await _context.TaiKhoans
                .Include(t => t.PhanQuyen)
                .Where(t => list.Contains(t.TenDangNhap))
                .ToListAsync();

            var missing = list.Except(items.Select(t => t.TenDangNhap)).ToList();
            if (missing.Any())
                throw new KeyNotFoundException($"Không tìm thấy: {string.Join(", ", missing)}");

            var errors = new List<string>();
            foreach (var tk in items)
            {
                var e = await op(tk);
                if (!string.IsNullOrEmpty(e)) errors.Add(e);
            }
            if (errors.Any())
                throw new InvalidOperationException(string.Join("; ", errors));

            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }

        private async Task<string> SoftDeleteLogic(TaiKhoan tk)
        {
            if (!tk.TrangThai) return $"'{tk.TenDangNhap}' đã bị xóa.";
            if (tk.PhanQuyen?.TenQuyen == "Admin")
                return $"Không thể xóa Admin '{tk.TenDangNhap}'.";

            tk.TrangThai = false;
            await CascadeCleanup(tk.TenDangNhap);
            return null;
        }

        private async Task<string> RestoreLogic(TaiKhoan tk)
        {
            if (tk.TrangThai) return $"'{tk.TenDangNhap}' chưa bị xóa.";
            if (!tk.DangHoatDong)
                return $"Tài khoản '{tk.TenDangNhap}' không còn hiệu lực.";

            tk.TrangThai = true;
            await CascadeRestore(tk.TenDangNhap);
            return null;
        }

        private async Task CascadeCleanup(string ten)
        {
            var sv = await _context.SinhViens.FindAsync(ten);
            if (sv != null) sv.TrangThai = false;

            var gv = await _context.GiangViens.FindAsync(ten);
            if (gv != null) gv.TrangThai = false;

            var results = await _context.KetQuaHocTap
                .Where(r => r.TenDangNhapSV == ten && r.TrangThai)
                .ToListAsync();
            foreach (var r in results)
            {
                r.TrangThai = false;
                await _lopHocPhanService.CapNhatSiSoAsync(r.MaLopHocPhan, r.MaHocKy);
            }
        }

        private async Task CascadeRestore(string ten)
        {
            var sv = await _context.SinhViens.FindAsync(ten);
            if (sv != null) sv.TrangThai = true;

            var gv = await _context.GiangViens.FindAsync(ten);
            if (gv != null) gv.TrangThai = true;

            var results = await _context.KetQuaHocTap
                .Where(r => r.TenDangNhapSV == ten && !r.TrangThai)
                .ToListAsync();
            foreach (var r in results)
            {
                r.TrangThai = true;
                await _lopHocPhanService.CapNhatSiSoAsync(r.MaLopHocPhan, r.MaHocKy);
            }
        }

        private IQueryable<TaiKhoan> BuildQuery(TaiKhoanFilterDTO f)
        {
            var q = _context.TaiKhoans
                .Include(t => t.PhanQuyen)
                .Include(t => t.SinhVien)
                .Include(t => t.GiangVien)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(f.TenDangNhap))
                q = q.Where(t => t.TenDangNhap.Contains(f.TenDangNhap));
            if (f.IdPhanQuyen.HasValue)
                q = q.Where(t => t.IdPhanQuyen == f.IdPhanQuyen);
            if (f.TrangThai.HasValue)
                q = q.Where(t => t.TrangThai == f.TrangThai);
            if (f.NgayTao.HasValue)
                q = q.Where(t => t.NgayTao.Date == f.NgayTao.Value.Date);
            if (f.NgayHetHan.HasValue)
                q = q.Where(t => t.NgayHetHan.Value.Date == f.NgayHetHan.Value.Date);

            return q.OrderBy(t => t.TenDangNhap);
        }
    }
}
