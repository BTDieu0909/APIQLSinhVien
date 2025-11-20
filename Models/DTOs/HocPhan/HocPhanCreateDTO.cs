using System.ComponentModel.DataAnnotations;

namespace APIQLSinhVien.Models.DTOs.HocPhan
{
    public class HocPhanCreateDTO
    {
        public string MaHP { get; set; }
        public string TenHP { get; set; }
        public int SoTinChi { get; set; }
        public bool BatBuoc { get; set; }
        public string MaKhoa { get; set; }
        [DataType(DataType.Date)]
        public DateTime NgayBatDauHocPhan { get; set; } = DateTime.UtcNow;

        [DataType(DataType.Date)]
        public DateTime? NgayKetThucHocPhan { get; set; }
    }
}
