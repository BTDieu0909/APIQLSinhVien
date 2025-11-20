using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.KetQuaHocTaps;
using APIQLSinhVien.Models.DTOs.Pagination;

namespace APIQLSinhVien.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [Authorize(Roles = "Admin")]
    public class KetQuaHocTapController : ControllerBase
    {
        private readonly IKetQuaHocTapService _ketQuaService;
        private readonly ILopHocPhanService _lopService;

        public KetQuaHocTapController(
            IKetQuaHocTapService ketQuaService,
            ILopHocPhanService lopService)
        {
            _ketQuaService = ketQuaService;
            _lopService = lopService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginationDTO<KetQuaHocTapDetailDTO>>> GetAll([FromQuery] KetQuaHocTapFilterDTO filter)
            => Ok(await _ketQuaService.GetAllAsync(filter));

        [HttpGet("{tenSV}/{maLop}/{maHK}")]
        public async Task<ActionResult<KetQuaHocTapDetailDTO>> GetOne(string tenSV, string maLop, string maHK)
            => await _ketQuaService.GetByKeyAsync(tenSV, maLop, maHK) is var dto && dto != null
                ? Ok(dto)
                : NotFound();

        [HttpPut("nhap-diem/{tenSV}/{maLop}/{maHK}")]
        public async Task<IActionResult> InputScore(
            string tenSV, string maLop, string maHK,
            [FromBody] KetQuaHocTapUpdateDTO dto)
        {
            await _ketQuaService.UpdateAsync(tenSV, maLop, maHK, dto);
            return NoContent();
        }

        [HttpDelete("{tenSV}/{maLop}/{maHK}")]
        public async Task<IActionResult> SoftDelete(string tenSV, string maLop, string maHK)
        {
            await _ketQuaService.SoftDeleteAsync(tenSV, maLop, maHK);
            await _lopService.CapNhatSiSoAsync(tenSV, maLop);
            return NoContent();
        }

        [HttpPost("restore/{tenSV}/{maLop}/{maHK}")]
        public async Task<IActionResult> Restore(string tenSV, string maLop, string maHK)
        {
            await _ketQuaService.RestoreAsync(tenSV, maLop, maHK);
            await _lopService.CapNhatSiSoAsync(tenSV, maLop);
            return NoContent();
        }

        [HttpPost("multi-delete")]
        public async Task<IActionResult> MultiSoftDelete([FromBody] KetQuaHocTapMultiDTO multiDTO)
        {
            await _ketQuaService.MultiSoftDeleteAsync(multiDTO);
            await _ketQuaService.UpdateSiSoForKeysAsync(multiDTO);
            return NoContent();
        }

        [HttpPost("restore-multi")]
        public async Task<IActionResult> MultiRestore([FromBody] KetQuaHocTapMultiDTO multiDTO)
        {
            await _ketQuaService.MultiRestoreAsync(multiDTO);
            await _ketQuaService.UpdateSiSoForKeysAsync(multiDTO);
            return NoContent();
        }
    }
}