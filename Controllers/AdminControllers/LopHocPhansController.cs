using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using APIQLSinhVien.Models.DTOs.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIQLSinhVien.Controllers.AdminControllers
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class LopHocPhansController : ControllerBase
    {
        private readonly ILopHocPhanService _service;
        public LopHocPhansController(ILopHocPhanService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<LopHocPhanDetailDTO>>> GetAll([FromQuery] LopHocPhanFilterDTO filter)
        {
            var result = await _service.GetAllAsync(filter);
            return Ok(result);
        }

        [HttpGet("{maLopHocPhan}/{maHocKy}")]
        public async Task<ActionResult<LopHocPhanDetailDTO>> Get(string maLopHocPhan, string maHocKy)
            => Ok(await _service.GetByIdAsync(maLopHocPhan, maHocKy));

        [HttpPost]
        public async Task<ActionResult<LopHocPhanDTO>> Post(LopHocPhanCreateDTO dto)
            => CreatedAtAction(nameof(Get), new { dto.MaLopHocPhan, dto.MaHocKy },
                               await _service.CreateAsync(dto));

        [HttpPatch("{maLopHocPhan}/{maHocKy}")]
        public async Task<IActionResult> PatchLopHocPhan(string maLopHocPhan, string maHocKy, [FromBody] LopHocPhanUpdateDTO dto)
        {
            await _service.UpdateLopHocPhanAsync(maLopHocPhan, maHocKy, dto);
            return NoContent();
        }

        [HttpDelete("{maLopHocPhan}/{maHocKy}")]
        public async Task<IActionResult> Delete(string maLopHocPhan, string maHocKy)
        {
            await _service.SoftDeleteAsync(maLopHocPhan, maHocKy);
            return NoContent();
        }

        [HttpPost("restore/{maLopHocPhan}/{maHocKy}")]
        public async Task<IActionResult> Restore(string maLopHocPhan, string maHocKy)
        {
            await _service.RestoreAsync(maLopHocPhan, maHocKy);
            return NoContent();
        }
    }
}
