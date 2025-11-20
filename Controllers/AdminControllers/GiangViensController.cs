using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.GiangViens;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class GiangViensController : ControllerBase
    {
        private readonly IGiangVienService _service;

        public GiangViensController(IGiangVienService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<GiangVienDetailDTO>>> GetAll(
            [FromQuery] GiangVienFilterDTO filter)
        {
            var result = await _service.GetAllAsync(filter);
            return Ok(result);
        }

        [HttpGet("{tenDangNhap}")]
        public async Task<ActionResult<GiangVienDetailDTO>> Get(string tenDangNhap, [FromQuery] GiangVienFilterDTO filter)
        {
            var dto = await _service.GetByIdAsync(tenDangNhap, filter);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<GiangVienDTO>> Create(GiangVienCreateDTO createDto)
        {
            var dto = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(Get), new { tenDangNhap = dto.TenDangNhap }, dto);
        }

        [HttpPut("{tenDangNhap}")]
        public async Task<IActionResult> Update(string tenDangNhap, GiangVienUpdateDTO updateDto)
        {
            await _service.UpdateAsync(tenDangNhap, updateDto);
            return NoContent();
        }

        [HttpDelete("{tenDangNhap}")]
        public async Task<IActionResult> SoftDelete(string tenDangNhap)
        {
            await _service.SoftDeleteAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDelete(GiangVienMultiDTO multiDto)
        {
            await _service.SoftDeleteAsync(multiDto.TenDangNhaps);
            return NoContent();
        }

        [HttpPost("restore/{tenDangNhap}")]
        public async Task<IActionResult> Restore(string tenDangNhap)
        {
            await _service.RestoreAsync(new[] { tenDangNhap });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> Restore(GiangVienMultiDTO multiDto)
        {
            await _service.RestoreAsync(multiDto.TenDangNhaps);
            return NoContent();
        }
    }
}