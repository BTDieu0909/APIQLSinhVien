using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TaiKhoansController : ControllerBase
    {
        private readonly ITaiKhoanService _svc;

        public TaiKhoansController(ITaiKhoanService svc)
            => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<TaiKhoanDetailDTO>>> GetAll([FromQuery] TaiKhoanFilterDTO filter)
            => Ok(await _svc.GetAllAsync(filter));

        [HttpGet("{tenDangNhap}")]
        public async Task<ActionResult<TaiKhoanDetailDTO>> Get(string tenDangNhap, [FromQuery] TaiKhoanFilterDTO filter)
            => Ok(await _svc.GetByIdAsync(tenDangNhap, filter));

        [HttpPost]
        public async Task<ActionResult<TaiKhoanDTO>> Create([FromBody] TaiKhoanCreateDTO dto)
        {
            var r = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { tenDangNhap = r.TenDangNhap }, r);
        }

        [HttpPut("{tenDangNhap}")]
        public async Task<IActionResult> Update(string tenDangNhap, [FromBody] TaiKhoanUpdateDTO dto)
        {
            await _svc.UpdateAsync(tenDangNhap, dto);
            return NoContent();
        }

        [HttpDelete("{tenDangNhap}")]
        public async Task<IActionResult> SoftDelete(string tenDangNhap)
        {
            await _svc.SoftDeleteAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple([FromBody] string[] tens)
        {
            await _svc.SoftDeleteAsync(tens);
            return NoContent();
        }

        [HttpPost("restore/{tenDangNhap}")]
        public async Task<IActionResult> Restore(string tenDangNhap)
        {
            await _svc.RestoreAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple([FromBody] string[] tens)
        {
            await _svc.RestoreAsync(tens);
            return NoContent();
        }
    }
}
