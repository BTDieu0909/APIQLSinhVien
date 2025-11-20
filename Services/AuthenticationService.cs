using APIQLSinhVien.Data;
using APIQLSinhVien.Interfaces;
using APIQLSinhVien.Models.DTOs.TaiKhoans;
using APIQLSinhVien.Models.Entities;
using AutoMapper;
using FirebaseAdmin.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Google.Cloud.Firestore;

namespace APIQLSinhVien.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly QLSVDBContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IMapper _mapper;
        private object console;

        public AuthenticationService(
            QLSVDBContext context,
            IConfiguration configuration,
            ILogger<AuthenticationService> logger,
            IMapper mapper)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<(bool Success, TokenResponseDTO Token, string ErrorMessage)> AuthenticateAsync(TaiKhoanLoginRegisterDTO loginDto)
        {
            try
            {
                var user = await _context.TaiKhoans
                    .Include(t => t.PhanQuyen)
                    .FirstOrDefaultAsync(u => u.TenDangNhap == loginDto.TenDangNhap && u.TrangThai);

                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.MatKhau, user.MatKhau))
                {
                    _logger.LogWarning("Đăng nhập thất bại cho {TenDangNhap}.", loginDto.TenDangNhap);
                    return (false, null, "Thông tin đăng nhập không hợp lệ.");
                }

                if (user.PhanQuyen == null)
                {
                    _logger.LogError("Tài khoản {TenDangNhap} không có phân quyền.", loginDto.TenDangNhap);
                    return (false, null, "Tài khoản không có phân quyền hợp lệ.");
                }

                if (!user.TrangThai)
                {
                    _logger.LogWarning("Tài khoản {TenDangNhap} đã bị khóa.", loginDto.TenDangNhap);
                    return (false, null, "Tài khoản đã bị khóa.");
                }

                if (!user.DangHoatDong)
                {
                    _logger.LogWarning("Tài khoản {TenDangNhap} không đang hoạt động.", loginDto.TenDangNhap);
                    return (false, null, "Tài khoản không đang hoạt động.");
                }

                var userDto = _mapper.Map<TaiKhoanDetailDTO>(user);
                var token = GenerateJwtToken(user.TenDangNhap, userDto.PhanQuyen.TenQuyen);

                _logger.LogInformation("Đăng nhập thành công cho {TenDangNhap}.", loginDto.TenDangNhap);

                return (true, new TokenResponseDTO
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Expiration = token.ValidTo
                }, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xác thực người dùng {TenDangNhap}.", loginDto.TenDangNhap);
                return (false, null, "Đã xảy ra lỗi trong quá trình đăng nhập.");
            }
        }

        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(TaiKhoanLoginRegisterDTO registerDto)
        {
            try
            {
                if (await _context.TaiKhoans.AnyAsync(u => u.TenDangNhap == registerDto.TenDangNhap))
                {
                    _logger.LogWarning("Tên đăng nhập {TenDangNhap} đã tồn tại.", registerDto.TenDangNhap);
                    return (false, "Tên đăng nhập đã tồn tại.");
                }

                var defaultRole = await _context.PhanQuyens
                    .FirstOrDefaultAsync(p => p.TenQuyen == "SinhVien" && p.TrangThai);

                if (defaultRole == null)
                {
                    _logger.LogError("Không tìm thấy phân quyền mặc định 'SinhVien'.");
                    return (false, "Hệ thống không được cấu hình đúng.");
                }

                var newUser = new TaiKhoan
                {
                    TenDangNhap = registerDto.TenDangNhap,
                    MatKhau = BCrypt.Net.BCrypt.HashPassword(registerDto.MatKhau),
                    IdPhanQuyen = defaultRole.Id,
                    TrangThai = true,
                    NgayTao = DateTime.UtcNow
                };

                _context.TaiKhoans.Add(newUser);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Đăng ký thành công cho {TenDangNhap}.", registerDto.TenDangNhap);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi đăng ký người dùng {TenDangNhap}.", registerDto.TenDangNhap);
                return (false, "Đã xảy ra lỗi trong quá trình đăng ký.");
            }
        }

        public async Task<(bool Success, string ErrorMessage)> ChangePasswordAsync(string username, TaiKhoanChangePasswordDTO changePasswordDto)
        {
            try
            {
                var user = await _context.TaiKhoans
                    .FirstOrDefaultAsync(u => u.TenDangNhap == username && u.TrangThai);

                if (user == null)
                {
                    _logger.LogWarning("Không tìm thấy người dùng {TenDangNhap}.", username);
                    return (false, "Người dùng không tồn tại.");
                }

                if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.OldPassword, user.MatKhau))
                {
                    _logger.LogWarning("Mật khẩu cũ không đúng cho {TenDangNhap}.", username);
                    return (false, "Mật khẩu cũ không chính xác.");
                }

                user.MatKhau = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Đổi mật khẩu thành công cho {TenDangNhap}.", username);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi đổi mật khẩu cho {TenDangNhap}.", username);
                return (false, "Đã xảy ra lỗi trong quá trình đổi mật khẩu.");
            }
        }

        public async Task<(bool Success, TokenResponseDTO Token, string ErrorMessage)> AuthenticateWithFirebaseAsync(string firebaseIdToken)
        {
            try
            {
                var decoded = await FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(firebaseIdToken);

                var email = decoded.Claims.TryGetValue("email", out var e)
                    ? e.ToString()
                    : null;

                if (email == null)
                    return (false, null, "Token không chứa email.");

                // 1. Truy vấn Firestore để lấy tenDangNhap theo email
                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", "filebase-service-account.json");
                FirestoreDb db = FirestoreDb.Create("project-web-and-dotnet");
                CollectionReference usersRef = db.Collection("loginUsers");
                Google.Cloud.Firestore.Query query = usersRef.WhereEqualTo("gmail", email);
                QuerySnapshot snapshot = await query.GetSnapshotAsync();

                Console.WriteLine($"So ban ghi tu Firestore: {snapshot.Count}");


                if (snapshot.Count == 0)
                    return (false, null, "Không tìm thấy tài khoản trong Firestore.");

                string tenDangNhap = snapshot.Documents[0].GetValue<string>("tenDangNhap");

                // 2. Truy vấn hệ thống
                var user = await _context.TaiKhoans
                    .Include(t => t.PhanQuyen)
                    .FirstOrDefaultAsync(u =>
                        u.TenDangNhap == tenDangNhap && u.TrangThai);

                if (user == null)
                    return (false, null, "Tài khoản không tồn tại hoặc đã khóa.");

                if (user.PhanQuyen == null) return (false, null, "Không có phân quyền.");
                if (!user.DangHoatDong) return (false, null, "Tài khoản không hoạt động.");

                var jwt = GenerateJwtToken(user.TenDangNhap, user.PhanQuyen.TenQuyen);

                return (true, new TokenResponseDTO
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(jwt),
                    Expiration = jwt.ValidTo,
                }, null);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Lỗi xác thực Firebase.");
                return (false, null, "Xác thực Firebase thất bại.");
            }
        }


        private JwtSecurityToken GenerateJwtToken(string username, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );
        }
    }
}
