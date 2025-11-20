using APIQLSinhVien.Data;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Models.DTOs.HocPhan;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIQLSinhVien.Controllers.SinhVienControllers
{
    [Authorize(Roles = "SinhVien")]
    [Route("api/sinhvien/[controller]")]
    [ApiController]
    public class HocPhansController : ControllerBase
    {
        private readonly QLSVDBContext _context;
        private readonly IMapper _mapper;

        public HocPhansController(QLSVDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetHocPhansByMaKhoa([FromQuery] HocPhanFilterDTO filter)
        {
            var tenDangNhap = User.Identity?.Name;
            if (string.IsNullOrEmpty(tenDangNhap))
                return Unauthorized();

            var sinhVien = await _context.SinhViens.FindAsync(tenDangNhap);
            if (sinhVien == null)
                return NotFound("Không tìm thấy sinh viên.");

            filter.MaKhoa = sinhVien.MaKhoa;

            var query = _context.HocPhans
                .Where(hp => hp.TrangThai && hp.MaKhoa == sinhVien.MaKhoa);

            if (!string.IsNullOrEmpty(filter.MaHP))
                query = query.Where(hp => hp.MaHP.Contains(filter.MaHP));

            var paginated = await PaginatedList<HocPhan>.CreateAsync(query, filter.PageIndex, filter.PageSize);
            var dtos = _mapper.Map<List<HocPhanDetailDTO>>(paginated);

            return Ok(dtos);
        }
    }
}