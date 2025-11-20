using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.DTOs.LopHocPhans;

namespace APIQLSinhVien.Controllers.GiangVienControllers
{
    [Route("api/giangvien/[controller]")]
    [ApiController]
    [Authorize(Roles = "GiangVien")]
    public class GiangViensController : ControllerBase
    {
        private readonly IGiangVienService _service;

        public GiangViensController(IGiangVienService service)
        {
            _service = service;
        }

        [HttpGet("thong-tin-giang-vien")]
        public async Task<ActionResult<GiangVienInformationDTO>> GetThongTinGiangVien()
        {
            var tenDangNhap = User.Identity?.Name;
            var dto = await _service.GetThongTinGiangVienAsync(tenDangNhap);
            return Ok(dto);
        }

        [HttpGet("thoi-khoa-bieu")]
        public async Task<ActionResult<IEnumerable<ThoiKhoaBieuDTO>>> GetThoiKhoaBieu()
        {
            var tenDangNhap = User.Identity?.Name;
            var list = await _service.GetThoiKhoaBieuAsync(tenDangNhap);
            return Ok(list);
        }

        [HttpGet("lop-hoc-phan")]
        public async Task<ActionResult<IEnumerable<LopHocPhanInformationDTO>>> GetLopHocPhan()
        {
            var tenDangNhap = User.Identity?.Name;
            var list = await _service.GetLopHocPhanByGiangVienAsync(tenDangNhap);
            return Ok(list);
        }

        [HttpGet("sinh-vien-lop/{maLopHocPhan}")]
        public async Task<ActionResult<IEnumerable<SinhVienInformationDTO>>> GetSinhVienTrongLop(string maLopHocPhan)
        {
            var tenDangNhap = User.Identity?.Name;
            if (string.IsNullOrEmpty(tenDangNhap))
                return Unauthorized("Không xác định được giảng viên.");

            var result = await _service.GetSinhViensInLopAsync(tenDangNhap, maLopHocPhan);
            return Ok(result);
        }

    }
}