using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Services
{
    public class GiangVienService : IGiangVienService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;

        public GiangVienService(QLSVDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaginationDTO<GiangVienDetailDTO>> GetAllAsync(GiangVienFilterDTO filter)
        {
            var paged = await PaginatedList<GiangVien>
                .CreateAsync(BuildQuery(filter), filter.PageIndex, filter.PageSize);

            var dtos = _mapper.Map<List<GiangVienDetailDTO>>(paged);

            return new PaginationDTO<GiangVienDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = dtos
            };
        }


        public async Task<GiangVienDetailDTO> GetByIdAsync(string tenDangNhap, GiangVienFilterDTO filter)
        {
            var query = BuildQuery(filter);
            var entity = await query.FirstOrDefaultAsync(gv => gv.TenDangNhap == tenDangNhap);
            if (entity == null)
                throw new KeyNotFoundException($"Giảng viên '{tenDangNhap}' không tìm thấy.");
            return _mapper.Map<GiangVienDetailDTO>(entity);
        }

        public async Task<GiangVienDTO> CreateAsync(GiangVienCreateDTO createDto)
        {
            var entity = _mapper.Map<GiangVien>(createDto);
            if (await _context.GiangViens.AnyAsync(gv => gv.TenDangNhap == entity.TenDangNhap))
                throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            _context.GiangViens.Add(entity);
            await _context.SaveChangesAsync();
            return _mapper.Map<GiangVienDTO>(entity);
        }

        public async Task UpdateAsync(string tenDangNhap, GiangVienUpdateDTO updateDto)
        {
            var entity = await _context.GiangViens.FindAsync(tenDangNhap);
            if (entity == null)
                throw new KeyNotFoundException();
            _mapper.Map(updateDto, entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(IEnumerable<string> tenDangNhaps)
        {
            var gis = await _context.GiangViens
                .Include(gv => gv.TaiKhoan)
                .Where(gv => tenDangNhaps.Contains(gv.TenDangNhap))
                .ToListAsync();
            foreach (var gv in gis)
            {
                if (gv.TrangThai)
                {
                    gv.TrangThai = false;
                    if (gv.TaiKhoan != null)
                        gv.TaiKhoan.TrangThai = false;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task RestoreAsync(IEnumerable<string> tenDangNhaps)
        {
            var gis = await _context.GiangViens
                .Include(gv => gv.TaiKhoan)
                .Where(gv => tenDangNhaps.Contains(gv.TenDangNhap))
                .ToListAsync();
            foreach (var gv in gis)
            {
                if (!gv.TrangThai)
                {
                    gv.TrangThai = true;
                    if (gv.TaiKhoan != null && gv.TaiKhoan.DangHoatDong)
                        gv.TaiKhoan.TrangThai = true;
                }
            }
            await _context.SaveChangesAsync();
        }

        public async Task<GiangVienInformationDTO> GetThongTinGiangVienAsync(string tenDangNhap)
        {
            var gv = await _context.GiangViens
                .Include(x => x.Khoa)
                .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap && x.TrangThai);
            if (gv == null)
                throw new KeyNotFoundException();
            return _mapper.Map<GiangVienInformationDTO>(gv);
        }

        public async Task<IEnumerable<ThoiKhoaBieuDTO>> GetThoiKhoaBieuAsync(string tenDangNhap)
        {
            var gv = await _context.GiangViens
                .Include(x => x.LopHocPhans)
                    .ThenInclude(lhp => lhp.TietHoc)
                .Include(x => x.LopHocPhans)
                    .ThenInclude(lhp => lhp.HocPhan)
                .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap && x.TrangThai);
            if (gv == null)
                throw new KeyNotFoundException();

            var lopHocPhans = gv.LopHocPhans
                .Where(lhp => lhp.TrangThai && lhp.DangDay);

            return _mapper.Map<List<ThoiKhoaBieuDTO>>(lopHocPhans);
        }

        private IQueryable<GiangVien> BuildQuery(GiangVienFilterDTO filter)
        {
            var query = _context.GiangViens
                .Include(gv => gv.TaiKhoan)
                .Include(gv => gv.Khoa)
                .Include(gv => gv.LopHocPhans)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.TenDangNhap))
                query = query.Where(gv => gv.TenDangNhap.Contains(filter.TenDangNhap));
            if (!string.IsNullOrWhiteSpace(filter.HoTen))
                query = query.Where(gv => gv.HoTen.Contains(filter.HoTen));
            if (!string.IsNullOrWhiteSpace(filter.Bomon))
                query = query.Where(gv => gv.Bomon.Contains(filter.Bomon));
            if (!string.IsNullOrWhiteSpace(filter.MaKhoa))
                query = query.Where(gv => gv.MaKhoa == filter.MaKhoa);
            if (filter.TrangThai.HasValue)
                query = query.Where(gv => gv.TrangThai == filter.TrangThai);
            if (filter.NgayBatDauGiangDay.HasValue)
                query = query.Where(gv => gv.NgayBatDauGiangDay.Date == filter.NgayBatDauGiangDay.Value.Date);
            if (filter.NgayKetThucGiangDay.HasValue)
                query = query.Where(gv => gv.NgayKetThucGiangDay.HasValue && gv.NgayKetThucGiangDay.Value.Date == filter.NgayKetThucGiangDay.Value.Date);

            return query.OrderBy(gv => gv.TenDangNhap);
        }

        public async Task<IEnumerable<LopHocPhanInformationDTO>> GetLopHocPhanByGiangVienAsync(string tenDangNhap)
        {
            var gv = await _context.GiangViens
                .Include(g => g.LopHocPhans)
                    .ThenInclude(lhp => lhp.HocPhan)
                .FirstOrDefaultAsync(g => g.TenDangNhap == tenDangNhap && g.TrangThai);

            if (gv == null)
                throw new KeyNotFoundException();

            var result = gv.LopHocPhans
                .Where(lhp => lhp.TrangThai)
                .Select(lhp => _mapper.Map<LopHocPhanInformationDTO>(lhp));

            return result;
        }
        public async Task<IEnumerable<SinhVienInformationDTO>> GetSinhViensInLopAsync(string tenDangNhapGV, string maLopHocPhan)
        {
            var giangVien = await _context.GiangViens
                .Include(gv => gv.LopHocPhans)
                .FirstOrDefaultAsync(gv => gv.TenDangNhap == tenDangNhapGV && gv.TrangThai);

            if (giangVien == null)
                throw new UnauthorizedAccessException("Không tìm thấy giảng viên.");

            var lopHocPhan = await _context.LopHocPhans
                .Include(lhp => lhp.KetQuaHocTaps)
                    .ThenInclude(kq => kq.SinhVien)
                .FirstOrDefaultAsync(lhp => lhp.MaLopHocPhan == maLopHocPhan && lhp.TrangThai);

            if (lopHocPhan == null)
                throw new KeyNotFoundException("Không tìm thấy lớp học phần.");

            if (lopHocPhan.TenDangNhapGV != tenDangNhapGV)
                throw new UnauthorizedAccessException("Bạn không được phép truy cập lớp học phần này.");

            var sinhViens = lopHocPhan.KetQuaHocTaps
                .Select(kq => kq.SinhVien)
                .Where(sv => sv.TrangThai)
                .Distinct()
                .ToList();

            return _mapper.Map<IEnumerable<SinhVienInformationDTO>>(sinhViens);
        }

    }
}
