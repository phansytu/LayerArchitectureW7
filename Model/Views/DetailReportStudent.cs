
using Microsoft.EntityFrameworkCore;

namespace StudentAPIw6.Model.Views
{
    [Keyless]
    public class DetailReportStudent
    {
        public int StudentId { get; set; }
        public string MaStudent { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool Gender { get; set; }
        public string GenderText { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public double DiemTB { get; set; }
        public string XepLoai { get; set; } = string.Empty;
        public int? ClassesId { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string ChuyenNganh { get; set; } = string.Empty;
        public int? SubjectId { get; set; }
        public string TenSubject { get; set; } = string.Empty;
    }
}