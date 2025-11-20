using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.PhanQuyens;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PhanQuyensController : ControllerBase
    {
        private readonly IPhanQuyenService _svc;

        public PhanQuyensController(IPhanQuyenService svc)
            => _svc = svc;

        [HttpGet]
        public async Task<ActionResult<PaginatedList<PhanQuyenDetailDTO>>> GetAll([FromQuery] PhanQuyenFilterDTO filter)
            => Ok(await _svc.GetAllAsync(filter));

        [HttpGet("{id}")]
        public async Task<ActionResult<PhanQuyenDetailDTO>> Get(int id, [FromQuery] PhanQuyenFilterDTO filter)
            => Ok(await _svc.GetByIdAsync(id, filter));

        [HttpPost]
        public async Task<ActionResult<PhanQuyenDTO>> Create(PhanQuyenCreateDTO dto)
        {
            var result = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PhanQuyenUpdateDTO dto)
        {
            await _svc.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _svc.SoftDeleteAsync(new[] { id });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple([FromBody] int[] ids)
        {
            await _svc.SoftDeleteAsync(ids);
            return NoContent();
        }

        [HttpDelete("force/{id}")]
        public async Task<IActionResult> ForceDelete(int id)
        {
            await _svc.ForceSoftDeleteAsync(new[] { id });
            return NoContent();
        }

        [HttpDelete("force-multi")]
        public async Task<IActionResult> ForceDeleteMultiple([FromBody] int[] ids)
        {
            await _svc.ForceSoftDeleteAsync(ids);
            return NoContent();
        }

        [HttpPost("restore/{id}")]
        public async Task<IActionResult> Restore(int id)
        {
            await _svc.RestoreAsync(new[] { id });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple([FromBody] int[] ids)
        {
            await _svc.RestoreAsync(ids);
            return NoContent();
        }
    }
}
