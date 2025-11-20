using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.Entities
{
    public class PhanQuyen
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string TenQuyen { get; set; }
        public bool TrangThai { get; set; } = true;

        public ICollection<TaiKhoan>? TaiKhoans { get; set; } = new List<TaiKhoan>();
    }
}
