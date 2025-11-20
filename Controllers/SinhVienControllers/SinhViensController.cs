using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Controllers.SinhVienControllers
{
    [ApiController]
    [Route("api/sinhvien/[controller]")]
    [Authorize(Roles = "SinhVien")]
    public class SinhViensController : ControllerBase
    {
        private readonly ISinhVienService _service;

        public SinhViensController(ISinhVienService service)
            => _service = service;

        [HttpGet("thong-tin-ca-nhan")]
        public async Task<ActionResult<SinhVienInformationDTO>> GetMyProfile()
        {
            var tenDangNhap = User.Identity.Name;
            var dto = await _service.GetMyProfileAsync(tenDangNhap);
            return dto != null ? Ok(dto) : NotFound();
        }

        [HttpGet("thoi-khoa-bieu")]
        public async Task<ActionResult<IEnumerable<ThoiKhoaBieuDTO>>> GetThoiKhoaBieu()
        {
            var tenSV = User.Identity?.Name;
            if (string.IsNullOrEmpty(tenSV))
                return Unauthorized();

            var result = await _service.GetThoiKhoaBieuAsync(tenSV);
            return Ok(result);
        }

    }
}