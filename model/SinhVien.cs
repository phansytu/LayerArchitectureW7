
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAPIw6.Model
{
    [Table("SinhVien")]
    public class SinhVien
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("msv")]
        public string MaSV { get; set; } = string.Empty;
        [Column("hoTen")]
        public required string HoTen { get; set; }
        [Column("gioiTinh")]
        public bool GioiTinh { get; set; }
        [Column("ngaySinh")]
        public DateOnly NgaySinh { get; set; }
        [Column("email")]
        public required string Email { get; set; }
        [Column("diemTb")]
        public decimal DiemTB { get; set; }
        [Column("lopHocId")]
        public required int LopHocId { get; set; }
        [ForeignKey("LopHocId")]
        public LopHoc? lopHoc { get; set; }

    }
}