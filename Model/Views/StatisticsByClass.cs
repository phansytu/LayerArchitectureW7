
using Microsoft.EntityFrameworkCore;

namespace StudentAPIw6.Model.Views
{
    [Keyless]
    public class StatisticsByClass
    {

        public int ClassesId { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string ChuyenNganh { get; set; } = string.Empty;
        public string TenSubject { get; set; } = string.Empty;
        public int TongSoStudent { get; set; }
        public int SoNam { get; set; }
        public int SoNu { get; set; }
        public double DiemTrungBinhLop { get; set; }
        public double DiemCaoNhat { get; set; }
        public double DiemThapNhat { get; set; }

    }
}