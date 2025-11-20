using APIQLSinhVien.Models.DTOs.TaiKhoans;

namespace APIQLSinhVien.Interfaces
{
    public interface IAuthenticationService
    {
        Task<(bool Success, TokenResponseDTO Token, string ErrorMessage)> AuthenticateAsync(TaiKhoanLoginRegisterDTO loginDto);
        Task<(bool Success, string ErrorMessage)> RegisterAsync(TaiKhoanLoginRegisterDTO registerDto);
        Task<(bool Success, string ErrorMessage)> ChangePasswordAsync(string username, TaiKhoanChangePasswordDTO changePasswordDto);
        Task<(bool Success, TokenResponseDTO Token, string ErrorMessage)> AuthenticateWithFirebaseAsync(string firebaseIdToken);
    }
}
