using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Request
{

    public class StudentAdvancedRequest
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? Keyword { get; set; }

        public int? ClassesId { get; set; }

        public int? SubjectId { get; set; }

        public double? MinDiem { get; set; }

        public double? MaxDiem { get; set; }
    }
}
