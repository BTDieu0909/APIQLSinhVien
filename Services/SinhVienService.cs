using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIQLSinhVien.Data;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.Entities;
using APIQLSinhVien.Helpers;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class SinhVienService : ISinhVienService
    {
        private readonly QLSVDBContext _context;
        private readonly ILopHocPhanService _lopService;
        private readonly IMapper _mapper;

        public SinhVienService(
            QLSVDBContext context,
            ILopHocPhanService lopService,
            IMapper mapper)
        {
            _context = context;
            _lopService = lopService;
            _mapper = mapper;
        }

        public async Task<PaginationDTO<SinhVienDetailDTO>> GetAllAsync(SinhVienFilterDTO filter)
        {
            if (filter.PageIndex <= 0)
                throw new ArgumentException("PageIndex phải lớn hơn 0.");

            var page = await PaginatedList<SinhVien>
                .CreateAsync(BuildQuery(filter), filter.PageIndex, filter.PageSize);

            var items = _mapper.Map<List<SinhVienDetailDTO>>(page);

            return new PaginationDTO<SinhVienDetailDTO>
            {
                PageIndex = page.PageIndex,
                PageSize = page.PageSize,
                TotalCount = page.TotalCount,
                Items = items
            };
        }

        public async Task<SinhVienDetailDTO> GetByKeyAsync(string tenDangNhap)
        {
            var entity = await _context.SinhViens
                .Include(s => s.TaiKhoan)
                .Include(s => s.Khoa)
                .Include(s => s.KetQuaHocTaps)
                .FirstOrDefaultAsync(s => s.TenDangNhap == tenDangNhap);
            if (entity == null) return null;
            return _mapper.Map<SinhVienDetailDTO>(entity);
        }

        public async Task<SinhVienDTO> CreateAsync(SinhVienCreateDTO dto)
        {
            if (await _context.SinhViens.AnyAsync(s => s.TenDangNhap == dto.TenDangNhap))
                throw new InvalidOperationException($"Tên đăng nhập '{dto.TenDangNhap}' đã tồn tại.");

            var today = DateTime.Today;
            var startYear = (today.Month < 9 || (today.Month == 9 && today.Day < 5))
                ? today.Year
                : today.Year + 1;
            var ngayBatDau = new DateTime(startYear, 9, 5);
            var ngayKetThuc = ngayBatDau.AddYears(8);

            var entity = _mapper.Map<SinhVien>(dto);

            entity.NgayBatDauHoc = ngayBatDau;
            entity.NgayKetThucHoc = ngayKetThuc;

            _context.SinhViens.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<SinhVienDTO>(entity);
        }

        public async Task UpdateAsync(string tenDangNhap, SinhVienUpdateDTO dto)
        {
            var entity = await _context.SinhViens.FindAsync(tenDangNhap)
                         ?? throw new KeyNotFoundException($"Không tìm thấy '{tenDangNhap}'.");
            _mapper.Map(dto, entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(IEnumerable<string> tenDangNhaps)
        {
            var list = await _context.SinhViens
                .Include(s => s.TaiKhoan)
                .Include(s => s.KetQuaHocTaps)
                .Where(s => tenDangNhaps.Contains(s.TenDangNhap))
                .ToListAsync();

            foreach (var sv in list)
            {
                if (!sv.TrangThai) continue;
                sv.TrangThai = false;
                if (sv.TaiKhoan != null) sv.TaiKhoan.TrangThai = false;

                foreach (var kq in sv.KetQuaHocTaps.Where(k => k.TrangThai))
                {
                    kq.TrangThai = false;
                    await _lopService.CapNhatSiSoAsync(kq.MaLopHocPhan, kq.MaHocKy);
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task RestoreAsync(IEnumerable<string> tenDangNhaps)
        {
            var list = await _context.SinhViens
                .Include(s => s.TaiKhoan)
                .Where(s => tenDangNhaps.Contains(s.TenDangNhap))
                .ToListAsync();

            foreach (var sv in list)
            {
                if (sv.TrangThai) continue;
                if (sv.TaiKhoan != null && !sv.TaiKhoan.DangHoatDong)
                    throw new InvalidOperationException($"Tài khoản '{sv.TenDangNhap}' không hoạt động.");

                sv.TrangThai = true;
                if (sv.TaiKhoan != null) sv.TaiKhoan.TrangThai = true;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<SinhVienInformationDTO> GetMyProfileAsync(string tenDangNhap)
        {
            var sv = await _context.SinhViens
                .Include(s => s.TaiKhoan)
                .Include(s => s.Khoa)
                .FirstOrDefaultAsync(s => s.TenDangNhap == tenDangNhap);
            return sv == null
                ? null
                : _mapper.Map<SinhVienInformationDTO>(sv);
        }

        private IQueryable<SinhVien> BuildQuery(SinhVienFilterDTO filter)
        {
            var q = _context.SinhViens
                .Include(sv => sv.TaiKhoan)
                .Include(sv => sv.Khoa)
                .Include(sv => sv.KetQuaHocTaps)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.TenDangNhap))
                q = q.Where(sv => sv.TenDangNhap.Contains(filter.TenDangNhap));
            if (!string.IsNullOrWhiteSpace(filter.HoTen))
                q = q.Where(sv => sv.HoTen.Contains(filter.HoTen));
            if (filter.NgaySinh.HasValue)
                q = q.Where(sv => sv.NgaySinh.Date == filter.NgaySinh.Value.Date);
            if (filter.GioiTinh.HasValue)
                q = q.Where(sv => sv.GioiTinh == filter.GioiTinh.Value);
            if (!string.IsNullOrWhiteSpace(filter.Lop))
                q = q.Where(sv => sv.Lop.Contains(filter.Lop));
            if (!string.IsNullOrWhiteSpace(filter.MaKhoa))
                q = q.Where(sv => sv.MaKhoa == filter.MaKhoa);
            if (filter.TrangThai.HasValue)
                q = q.Where(sv => sv.TrangThai == filter.TrangThai.Value);
            if (filter.NgayBatDauHoc.HasValue)
                q = q.Where(sv => sv.NgayBatDauHoc.Date == filter.NgayBatDauHoc.Value.Date);
            if (filter.NgayKetThucHoc.HasValue)
                q = q.Where(sv =>
                    sv.NgayKetThucHoc.HasValue &&
                    sv.NgayKetThucHoc.Value.Date == filter.NgayKetThucHoc.Value.Date);

            return q.OrderBy(sv => sv.TenDangNhap);
        }

        public async Task<IEnumerable<ThoiKhoaBieuDTO>> GetThoiKhoaBieuAsync(string tenDangNhap)
        {
            var sinhVien = await _context.SinhViens
                .Include(sv => sv.KetQuaHocTaps.Where(kq => kq.TrangThai))
                    .ThenInclude(kq => kq.LopHocPhan)
                        .ThenInclude(lhp => lhp.TietHoc)
                .Include(sv => sv.KetQuaHocTaps)
                    .ThenInclude(kq => kq.LopHocPhan)
                        .ThenInclude(lhp => lhp.HocPhan)
                .Include(sv => sv.KetQuaHocTaps)
                    .ThenInclude(kq => kq.LopHocPhan)
                        .ThenInclude(lhp => lhp.GiangVien)
                .FirstOrDefaultAsync(sv => sv.TenDangNhap == tenDangNhap);

            if (sinhVien == null)
                throw new ArgumentException("Không tìm thấy sinh viên.");

            var ketQuaHocTaps = sinhVien.KetQuaHocTaps
                .Where(kq => kq.LopHocPhan != null && kq.LopHocPhan.DangDay);

            return _mapper.Map<List<ThoiKhoaBieuDTO>>(ketQuaHocTaps);
        }
    }
}
