namespace StudentAPIw6.API.DTOs.Request
{
    public class DashBoardChiTietRequest
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Keyword { get; set; }
        public int? ClassesId { get; set; }
        public int? SubjectId { get; set; }
    }
}