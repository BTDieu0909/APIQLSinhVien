using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.Pagination;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APIQLSinhVien.Services
{
    public class LopHocPhanService : ILopHocPhanService
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;

        public LopHocPhanService(QLSVDBContext context, IMapper mapper)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<PaginationDTO<LopHocPhanDetailDTO>> GetAllAsync(LopHocPhanFilterDTO filter)
        {
            if (filter.PageIndex <= 0)
                throw new ArgumentException("PageIndex phải lớn hơn 0.");

            var query = BuildQuery(filter);
            var paged = await PaginatedList<LopHocPhan>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var items = _mapper.Map<List<LopHocPhanDetailDTO>>(paged);

            return new PaginationDTO<LopHocPhanDetailDTO>
            {
                PageIndex = paged.PageIndex,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                Items = items
            };
        }

        public async Task<LopHocPhanDetailDTO> GetByIdAsync(string maLopHocPhan, string maHocKy)
    {
        var entity = await _context.LopHocPhans
            .Include(l => l.GiangVien)
            .Include(l => l.HocKy)
            .Include(l => l.HocPhan)
            .Include(l => l.TietHoc)
            .Include(l => l.KetQuaHocTaps)
            .FirstOrDefaultAsync(l => l.MaLopHocPhan == maLopHocPhan && l.MaHocKy == maHocKy);
        if (entity == null)
            throw new KeyNotFoundException($"Không tìm thấy LớpHocPhan '{maLopHocPhan}' / '{maHocKy}'.");
        return _mapper.Map<LopHocPhanDetailDTO>(entity);
    }

        public async Task<LopHocPhanDTO> CreateAsync(LopHocPhanCreateDTO createDto)
        {
            var entity = _mapper.Map<LopHocPhan>(createDto);

            if (await _context.LopHocPhans.AnyAsync(l =>
                l.MaLopHocPhan == entity.MaLopHocPhan &&
                l.MaHocKy == entity.MaHocKy))
                throw new InvalidOperationException($"LớpHocPhan '{entity.MaLopHocPhan}' / '{entity.MaHocKy}' đã tồn tại.");

            if (await IsTeacherAvailable(entity.TenDangNhapGV, entity.TietHocId))
                throw new InvalidOperationException("Giảng viên đã có lịch dạy tiết này.");
            if (await IsRoomAvailable(entity.Phong, entity.TietHocId))
                throw new InvalidOperationException("Phòng đã được sử dụng tiết này.");

            var hocKy = await _context.HocKys
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.MaHocKy == entity.MaHocKy);
            if (hocKy == null)
                throw new KeyNotFoundException($"Không tìm thấy HọcKỳ '{entity.MaHocKy}'.");

            entity.NgayBatDauDay = hocKy.NgayBatDauHocKy;
            entity.NgayKetThucDay = hocKy.NgayKetThucHocKy;
            entity.TrangThai = true;
            entity.SiSo = 0;

            _context.LopHocPhans.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<LopHocPhanDTO>(entity);
        }

        public async Task UpdateLopHocPhanAsync(string maLopHocPhan, string maHocKy, LopHocPhanUpdateDTO dto)
        {
            var lop = await FindOrThrow(maLopHocPhan, maHocKy);
            bool isModified = false;

            if (dto.SiSoToiDa.HasValue && dto.SiSoToiDa.Value != lop.SiSoToiDa)
            {
                if (dto.SiSoToiDa.Value < lop.SiSo)
                    throw new InvalidOperationException("Sỉ số tối đa không thể nhỏ hơn sỉ số hiện tại.");
                lop.SiSoToiDa = dto.SiSoToiDa.Value;
                isModified = true;
            }

            if (!string.IsNullOrEmpty(dto.TietHocId) && dto.TietHocId != lop.TietHocId)
            {
                var tiet = await _context.TietHocs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(t => t.Id == dto.TietHocId);
                if (tiet == null)
                    throw new KeyNotFoundException($"TiếtHoc '{dto.TietHocId}' không tồn tại.");

                if (await IsTeacherOverlapping(lop.TenDangNhapGV, dto.TietHocId, maLopHocPhan, maHocKy))
                    throw new InvalidOperationException($"Giảng viên '{lop.TenDangNhapGV}' đã có lịch tiết {dto.TietHocId}.");

                lop.TietHocId = dto.TietHocId;
                isModified = true;
            }

            if (!string.IsNullOrEmpty(dto.Phong) && dto.Phong != lop.Phong)
            {
                if (string.IsNullOrEmpty(dto.TietHocId) && lop.TietHocId == null)
                    throw new ArgumentException("Phải cung cấp TietHocId khi muốn đổi phòng.");

                var currentTietId = dto.TietHocId ?? lop.TietHocId!;
                if (await IsRoomOverlapping(dto.Phong, currentTietId, maLopHocPhan, maHocKy))
                    throw new InvalidOperationException($"Phòng '{dto.Phong}' đã có lịch tiết {currentTietId}.");

                lop.Phong = dto.Phong;
                isModified = true;
            }

            if (!string.IsNullOrEmpty(dto.TenDangNhapGVMoi) && dto.TenDangNhapGVMoi != lop.TenDangNhapGV)
            {
                var gv = await _context.GiangViens
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.TenDangNhap == dto.TenDangNhapGVMoi && g.TrangThai);
                if (gv == null)
                    throw new KeyNotFoundException($"Giảng viên '{dto.TenDangNhapGVMoi}' không tồn tại hoặc không hoạt động.");

                if (await IsTeacherOverlapping(dto.TenDangNhapGVMoi, lop.TietHocId!, maLopHocPhan, maHocKy))
                    throw new InvalidOperationException($"Giảng viên '{dto.TenDangNhapGVMoi}' đã có lịch tiết {lop.TietHocId}.");

                lop.TenDangNhapGV = dto.TenDangNhapGVMoi;
                isModified = true;
            }

            if (isModified)
                await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(string maLopHocPhan, string maHocKy)
        {
            var lop = await FindOrThrow(maLopHocPhan, maHocKy);
            if (!lop.TrangThai) return;
            lop.TrangThai = false;

            foreach (var kq in lop.KetQuaHocTaps.Where(k => k.TrangThai))
            {
                kq.TrangThai = false;
                lop.SiSo--;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RestoreAsync(string maLopHocPhan, string maHocKy)
        {
            var lop = await FindOrThrow(maLopHocPhan, maHocKy);
            if (lop.TrangThai) return;

            var hk = await _context.HocKys.AsNoTracking()
                .FirstOrDefaultAsync(h => h.MaHocKy == lop.MaHocKy && h.TrangThai);
            if (hk == null)
                throw new InvalidOperationException($"Học kỳ '{lop.MaHocKy}' không hoạt động.");

            if (!await _context.GiangViens.AnyAsync(g => g.TenDangNhap == lop.TenDangNhapGV && g.TrangThai))
                throw new InvalidOperationException($"Giảng viên '{lop.TenDangNhapGV}' không hoạt động.");

            lop.TrangThai = true;

            foreach (var kq in lop.KetQuaHocTaps.Where(k => !k.TrangThai))
            {
                kq.TrangThai = true;
                lop.SiSo++;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<LopHocPhanInformationDTO>> GetByMaHPAsync(string maHP)
        {
            var list = await _context.LopHocPhans
                .Include(l => l.GiangVien)
                .Include(l => l.HocKy)
                .Include(l => l.HocPhan)
                .Where(l => l.MaHP == maHP && l.TrangThai)
                .OrderBy(l => l.MaLopHocPhan)
                .ToListAsync();

            return _mapper.Map<List<LopHocPhanInformationDTO>>(list);
        }

        private IQueryable<LopHocPhan> BuildQuery(LopHocPhanFilterDTO filter)
        {
            var q = _context.LopHocPhans
                .Include(l => l.GiangVien)
                .Include(l => l.HocKy)
                .Include(l => l.HocPhan)
                .Include(l => l.KetQuaHocTaps)
                .Include(l => l.TietHoc)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.MaLopHocPhan))
                q = q.Where(l => l.MaLopHocPhan.Contains(filter.MaLopHocPhan));
            if (!string.IsNullOrWhiteSpace(filter.MaHP))
                q = q.Where(l => l.MaHP == filter.MaHP);
            if (!string.IsNullOrWhiteSpace(filter.TenDangNhapGV))
                q = q.Where(l => l.TenDangNhapGV == filter.TenDangNhapGV);
            if (!string.IsNullOrWhiteSpace(filter.MaHocKy))
                q = q.Where(l => l.MaHocKy == filter.MaHocKy);
            if (filter.SiSo.HasValue)
                q = q.Where(l => l.SiSo == filter.SiSo.Value);
            if (filter.SiSoToiDa.HasValue)
                q = q.Where(l => l.SiSoToiDa == filter.SiSoToiDa.Value);
            if (filter.TrangThai.HasValue)
                q = q.Where(l => l.TrangThai == filter.TrangThai.Value);
            if (filter.NgayBatDauDay.HasValue)
                q = q.Where(l => l.NgayBatDauDay.Date == filter.NgayBatDauDay.Value.Date);
            if (filter.NgayKetThucDay.HasValue)
                q = q.Where(l => l.NgayKetThucDay.HasValue && l.NgayKetThucDay.Value.Date == filter.NgayKetThucDay.Value.Date);
            if (!string.IsNullOrWhiteSpace(filter.TietHocId))
                q = q.Where(l => l.TietHocId == filter.TietHocId);
            if (!string.IsNullOrWhiteSpace(filter.Phong))
                q = q.Where(l => l.Phong.Contains(filter.Phong));

            return q.OrderBy(l => l.MaLopHocPhan);
        }

        private async Task<LopHocPhan> FindOrThrow(string maLhp, string maHk)
        {
            var lop = await _context.LopHocPhans
                .Include(l => l.KetQuaHocTaps)
                .FirstOrDefaultAsync(l => l.MaLopHocPhan == maLhp && l.MaHocKy == maHk);
            if (lop == null)
                throw new KeyNotFoundException($"Không tìm thấy LớpHocPhan '{maLhp}' / '{maHk}'.");
            return lop;
        }

        private Task<bool> IsTeacherAvailable(string tenGV, string tietHocId)
        {
            return _context.LopHocPhans.AnyAsync(l =>
                l.TenDangNhapGV == tenGV &&
                l.TietHocId == tietHocId &&
                l.TrangThai);
        }

        private Task<bool> IsRoomAvailable(string phong, string tietHocId)
        {
            return _context.LopHocPhans.AnyAsync(l =>
                l.Phong == phong &&
                l.TietHocId == tietHocId &&
                l.TrangThai);
        }

        private Task<bool> IsTeacherOverlapping(string tenGV, string tietHocId, string excludeMaLhp, string excludeMaHk)
        {
            return _context.LopHocPhans.AnyAsync(l =>
                l.TenDangNhapGV == tenGV &&
                l.TietHocId == tietHocId &&
                l.TrangThai &&
                !(l.MaLopHocPhan == excludeMaLhp && l.MaHocKy == excludeMaHk));
        }

        private Task<bool> IsRoomOverlapping(string phong, string tietHocId, string excludeMaLhp, string excludeMaHk)
        {
            return _context.LopHocPhans.AnyAsync(l =>
                l.Phong == phong &&
                l.TietHocId == tietHocId &&
                l.TrangThai &&
                !(l.MaLopHocPhan == excludeMaLhp && l.MaHocKy == excludeMaHk));
        }
        public async Task CapNhatSiSoAsync(string maLop, string maHK)
        {
            var count = await _context.KetQuaHocTap.CountAsync(k => k.MaLopHocPhan == maLop && k.MaHocKy == maHK && k.TrangThai);
            var lop = await _context.LopHocPhans.FirstOrDefaultAsync(l => l.MaLopHocPhan == maLop && l.MaHocKy == maHK);
            if (lop != null) { lop.SiSo = count; await _context.SaveChangesAsync(); }
        }

        public async Task<IEnumerable<LopHocPhanInformationDTO>> GetLopHocPhanTheoHocPhanAsync(string tenDangNhapSV, string maHP)
        {
            var sv = await _context.SinhViens
                .Include(s => s.Khoa)
                .FirstOrDefaultAsync(s => s.TenDangNhap == tenDangNhapSV);

            if (sv == null)
                throw new KeyNotFoundException("Không tìm thấy sinh viên.");

            var hocPhan = await _context.HocPhans
                .FirstOrDefaultAsync(hp => hp.MaHP == maHP);

            if (hocPhan == null)
                throw new KeyNotFoundException("Không tìm thấy học phần.");

            if (hocPhan.MaKhoa != sv.MaKhoa)
                throw new UnauthorizedAccessException("Bạn không thuộc khoa có học phần này.");

            var lopHocPhans = await _context.LopHocPhans
                .Where(lhp => lhp.MaHP == maHP && lhp.TrangThai)
                .Include(lhp => lhp.HocPhan)
                .ToListAsync();

            return _mapper.Map<IEnumerable<LopHocPhanInformationDTO>>(lopHocPhans);
        }
    }
}
