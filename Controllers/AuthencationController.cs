using System.Threading.Tasks;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIQLSinhVien.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authService;

        public AuthenticationController(IAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("firebase-login")]
        public async Task<IActionResult> FirebaseLogin([FromBody] FirebaseLoginDTO dto)
        {
            var (success, token, err) =
                await _authService.AuthenticateWithFirebaseAsync(dto.IdToken);
            if (!success) return Unauthorized(new { message = err });
            return Ok(token);
        }

        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] TaiKhoanLoginRegisterDTO login)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, token, errorMessage) = await _authService.AuthenticateAsync(login);
            if (!success)
                return Unauthorized(new { message = errorMessage });

            return Ok(token);
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromBody] TaiKhoanLoginRegisterDTO register)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, errorMessage) = await _authService.RegisterAsync(register);
            if (!success)
                return BadRequest(new { message = errorMessage });

            return CreatedAtAction(nameof(Login), new { UserName = register.TenDangNhap }, new { message = "Đăng ký thành công." });
        }

        [HttpPost("change-password")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangePassword([FromBody] TaiKhoanChangePasswordDTO changePasswordDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var username = User.Identity.Name;
            var (success, errorMessage) = await _authService.ChangePasswordAsync(username, changePasswordDto);

            if (!success)
            {
                if (errorMessage == "Người dùng không tồn tại.")
                    return NotFound(new { message = errorMessage });
                return Unauthorized(new { message = errorMessage });
            }

            return Ok(new { message = "Mật khẩu đã được đổi thành công." });
        }
    }
}