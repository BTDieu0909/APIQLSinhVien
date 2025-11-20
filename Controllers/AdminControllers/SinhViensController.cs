using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.SinhViens;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class SinhViensController : ControllerBase
    {
        private readonly ISinhVienService _service;

        public SinhViensController(ISinhVienService service)
            => _service = service;

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<SinhVienDetailDTO>>> GetAll([FromQuery] SinhVienFilterDTO filter)
        {
            var result = await _service.GetAllAsync(filter);
            return Ok(result);
        }

        [HttpGet("{tenDangNhap}")]
        public async Task<ActionResult<SinhVienDetailDTO>> GetOne(
            string tenDangNhap)
        {
            var dto = await _service.GetByKeyAsync(tenDangNhap);
            return dto != null ? Ok(dto) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<SinhVienDTO>> Create([FromBody] SinhVienCreateDTO dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetOne),
                new { tenDangNhap = created.TenDangNhap }, created);
        }

        [HttpPut("{tenDangNhap}")]
        public async Task<IActionResult> Update(string tenDangNhap, [FromBody] SinhVienUpdateDTO dto)
        {
            await _service.UpdateAsync(tenDangNhap, dto);
            return NoContent();
        }

        [HttpDelete("{tenDangNhap}")]
        public async Task<IActionResult> SoftDeleteOne(string tenDangNhap)
        {
            await _service.SoftDeleteAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple([FromBody] SinhVienMultiDTO multi)
        {
            await _service.SoftDeleteAsync(multi.TenDangNhaps);
            return NoContent();
        }

        [HttpPost("restore/{tenDangNhap}")]
        public async Task<IActionResult> RestoreOne(string tenDangNhap)
        {
            await _service.RestoreAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple([FromBody] SinhVienMultiDTO multi)
        {
            await _service.RestoreAsync(multi.TenDangNhaps);
            return NoContent();
        }
    }
}
