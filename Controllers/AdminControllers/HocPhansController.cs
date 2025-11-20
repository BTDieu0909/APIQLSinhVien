using APIQLSinhVien.Models.DTOs.HocPhan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
[Route("api/admin/[controller]")]
[ApiController]
public class HocPhansController : ControllerBase
{
    private readonly IHocPhanService _hocPhanService;

    public HocPhansController(IHocPhanService hocPhanService)
    {
        _hocPhanService = hocPhanService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] HocPhanFilterDTO filter)
        => Ok(await _hocPhanService.GetHocPhansAsync(filter));

    [HttpGet("{maHP}")]
    public async Task<IActionResult> Get(string maHP, [FromQuery] HocPhanFilterDTO filter)
        => Ok(await _hocPhanService.GetHocPhanByIdAsync(maHP, filter));

    [HttpPost]
    public async Task<IActionResult> Create(HocPhanCreateDTO dto)
    {
        var result = await _hocPhanService.CreateHocPhanAsync(dto);
        return CreatedAtAction(nameof(Get), new { maHP = result.MaHP }, result);
    }

    [HttpPut("{maHP}")]
    public async Task<IActionResult> Update(string maHP, HocPhanUpdateDTO dto)
    {
        await _hocPhanService.UpdateHocPhanAsync(maHP, dto);
        return NoContent();
    }

    [HttpDelete("{maHP}")]
    public async Task<IActionResult> SoftDelete(string maHP)
    {
        var err = await _hocPhanService.SoftDeleteAsync(maHP);
        return string.IsNullOrEmpty(err) ? NoContent() : BadRequest(err);
    }

    [HttpDelete("multi-delete")]
    public async Task<IActionResult> MultiDelete(HocPhanMultiDTO dto)
    {
        var errors = await _hocPhanService.MultiSoftDeleteAsync(dto.MaHPs);
        return errors.Any() ? BadRequest(string.Join("; ", errors)) : NoContent();
    }

    [HttpPost("restore/{maHP}")]
    public async Task<IActionResult> Restore(string maHP)
    {
        var err = await _hocPhanService.RestoreAsync(maHP);
        return string.IsNullOrEmpty(err) ? NoContent() : BadRequest(err);
    }

    [HttpPost("restore-multi")]
    public async Task<IActionResult> RestoreMulti(HocPhanMultiDTO dto)
    {
        var errors = await _hocPhanService.MultiRestoreAsync(dto.MaHPs);
        return errors.Any() ? BadRequest(string.Join("; ", errors)) : NoContent();
    }
}
