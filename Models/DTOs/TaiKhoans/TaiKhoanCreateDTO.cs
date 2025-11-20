using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.TaiKhoans
{
    public class TaiKhoanCreateDTO
    {
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải từ 3 đến 50 ký tự.")]
        [RegularExpression(@"^[a-zA-Z0-9._-]+$", ErrorMessage = "Tên đăng nhập chỉ chứa chữ cái, số, dấu chấm, gạch dưới hoặc gạch ngang.")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải từ 8 đến 100 ký tự.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\s]).{8,}$",
            ErrorMessage = "Mật khẩu phải chứa ít nhất một chữ hoa, một chữ thường, một số và một ký tự đặc biệt.")]
        public string MatKhau { get; set; }
        public int IdPhanQuyen { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        public DateTime? NgayHetHan { get; set; }
    }
}
