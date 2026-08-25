using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Request
{
    public class ClassesRequestDTO
    {
        public class ClassesCreateDTO
        {
            public required string ClassName { get; set; }
            public required string ChuyenNganh { get; set; }
            public required int SubjectId { get; set; }
        }
        public class ClassesUpdateDTO
        {
            public required string ClassName { get; set; }
            public required string ChuyenNganh { get; set; }
            public required int SubjectId { get; set; }
        }
        public class ClassesDeleteDTO
        {
            public required string ClassCode { get; set; }

        }
    }
}