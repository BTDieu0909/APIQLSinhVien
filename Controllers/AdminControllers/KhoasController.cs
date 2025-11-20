using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.Khoas;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class KhoasController : ControllerBase
    {
        private readonly IKhoaService _svc;

        public KhoasController(IKhoaService svc)
            => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<KhoaDetailDTO>>> GetAll([FromQuery] KhoaFilterDTO filter)
            => Ok(await _svc.GetAllAsync(filter));

        [HttpGet("{maKhoa}")]
        public async Task<ActionResult<KhoaDetailDTO>> Get(string maKhoa, [FromQuery] KhoaFilterDTO filter)
            => Ok(await _svc.GetByIdAsync(maKhoa, filter));

        [HttpPost]
        public async Task<ActionResult<KhoaDTO>> Create([FromBody] KhoaCreateDTO dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { maKhoa = result.Makhoa }, result);
        }

        [HttpPut("{maKhoa}")]
        public async Task<IActionResult> Update(string maKhoa, [FromBody] KhoaUpdateDTO dto)
        {
            await _svc.UpdateAsync(maKhoa, dto);
            return NoContent();
        }

        [HttpDelete("{maKhoa}")]
        public async Task<IActionResult> SoftDelete(string maKhoa)
        {
            await _svc.SoftDeleteAsync(new[] { maKhoa });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple([FromBody] string[] maKhoas)
        {
            await _svc.SoftDeleteAsync(maKhoas);
            return NoContent();
        }

        [HttpPost("restore/{maKhoa}")]
        public async Task<IActionResult> Restore(string maKhoa)
        {
            await _svc.RestoreAsync(new[] { maKhoa });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple([FromBody] string[] maKhoas)
        {
            await _svc.RestoreAsync(maKhoas);
            return NoContent();
        }
    }
}
