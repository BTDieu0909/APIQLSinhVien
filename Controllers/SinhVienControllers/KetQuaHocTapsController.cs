using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.SinhViens;

namespace APIQLSinhVien.Controllers.SinhVienControllers
{
    [ApiController]
    [Route("api/sinhvien/[controller]")]
    [Authorize(Roles = "Admin,SinhVien")]
    public class KetQuaHocTapController : ControllerBase
    {
        private readonly IKetQuaHocTapService _ketQuaService;

        public KetQuaHocTapController(IKetQuaHocTapService ketQuaService)
            => _ketQuaService = ketQuaService;

        [HttpPost("dang-ki")]
        public async Task<ActionResult<KetQuaHocTapInformationDTO>> Register([FromBody] KetQuaHocTapCreateDTO dto)
        {
            var result = await _ketQuaService.SaveOrTransferAsync(dto);
            return CreatedAtAction(nameof(GetMyResults), new { tenSV = result.TenDangNhapSV }, result);
        }

        [HttpDelete]
        public async Task<IActionResult> Cancel([FromBody] KetQuaHocTapKeyDTO keyDto)
        {
            var result = await _ketQuaService.CancelRegistrationAsync(keyDto);
            if (!result)
                return NotFound("Không tìm thấy đăng ký học phần để hủy.");

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KetQuaHocTapDTO>>> GetMyResults()
        {
            var tenSV = User.Identity?.Name;
            return Ok(await _ketQuaService.GetByStudentAsync(tenSV));
        }
    }
}