using System.Collections.Generic;
using System.Threading.Tasks;
using APIQLSinhVien.Data;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.LopHocPhans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIQLSinhVien.Controllers.StudentControllers
{
    [Route("api/sinhvien/[controller]")]
    [ApiController]
    [Authorize(Roles = "SinhVien")]
    public class SinhViensController : ControllerBase
    {
        private readonly ILopHocPhanService _service;

        public SinhViensController(ILopHocPhanService service)
        {
            _service = service;
        }

        [HttpGet("{maHP}")]
        public async Task<ActionResult<IEnumerable<LopHocPhanInformationDTO>>> GetByHocPhan(string maHP)
        {
            var tenDangNhap = User.Identity?.Name;
            if (string.IsNullOrEmpty(tenDangNhap))
                return Unauthorized("Không thể xác định sinh viên.");

            var result = await _service.GetLopHocPhanTheoHocPhanAsync(tenDangNhap, maHP);
            return Ok(result);
        }
    }


}
