using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TietHocs;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TietHocsController : ControllerBase
    {
        private readonly ITietHocService _svc;

        public TietHocsController(ITietHocService svc)
            => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<TietHocDetailDTO>>> GetAll([FromQuery] TietHocFilterDTO filter)
        {
            var result = await _svc.GetAllAsync(filter);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<TietHocDetailDTO>> GetById(string id, [FromQuery] TietHocFilterDTO filter)
            => Ok(await _svc.GetByIdAsync(id, filter));

        [HttpPost]
        public async Task<ActionResult<TietHocDetailDTO>> Create([FromBody] TietHocCreateDTO dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] TietHocUpdateDTO dto)
        {
            await _svc.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(string id)
        {
            await _svc.SoftDeleteAsync(new[] { id });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple([FromBody] string[] ids)
        {
            await _svc.SoftDeleteAsync(ids);
            return NoContent();
        }

        [HttpPost("restore/{id}")]
        public async Task<IActionResult> Restore(string id)
        {
            await _svc.RestoreAsync(new[] { id });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple([FromBody] string[] ids)
        {
            await _svc.RestoreAsync(ids);
            return NoContent();
        }
    }
}
