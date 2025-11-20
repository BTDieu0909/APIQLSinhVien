using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Helpers;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.HocKys;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class HocKysController : ControllerBase
    {
        private readonly IHocKyService _service;

        public HocKysController(IHocKyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<HocKyDetailDTO>>> GetAll([FromQuery] HocKyFilterDTO filter)
            => Ok(await _service.GetAllAsync(filter));

        [HttpGet("{maHocKy}")]
        public async Task<ActionResult<HocKyDetailDTO>> GetById(string maHocKy, [FromQuery] HocKyFilterDTO filter)
        {
            var dto = await _service.GetByIdAsync(maHocKy, filter);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<HocKyDTO>> Create(HocKyCreateDTO createDto)
        {
            var dto = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { maHocKy = dto.MaHocKy }, dto);
        }

        [HttpPut("{maHocKy}")]
        public async Task<IActionResult> Update(string maHocKy, HocKyUpdateDTO updateDto)
        {
            await _service.UpdateAsync(maHocKy, updateDto);
            return NoContent();
        }

        [HttpDelete("{maHocKy}")]
        public async Task<IActionResult> SoftDelete(string maHocKy)
        {
            await _service.SoftDeleteAsync(new[] { maHocKy });
            return NoContent();
        }

        [HttpDelete("multi-delete")]
        public async Task<IActionResult> SoftDeleteMultiple(HocKyMultiDTO multiDto)
        {
            await _service.SoftDeleteAsync(multiDto.MaHocKys);
            return NoContent();
        }

        [HttpPost("restore/{maHocKy}")]
        public async Task<IActionResult> Restore(string maHocKy)
        {
            await _service.RestoreAsync(new[] { maHocKy });
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> RestoreMultiple(HocKyMultiDTO multiDto)
        {
            await _service.RestoreAsync(multiDto.MaHocKys);
            return NoContent();
        }
    }
}
