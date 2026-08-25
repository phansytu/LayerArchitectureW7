using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Request
{
    public class SubjectRequestDTO
    {
        public class CreateSubjectDTO
        {
            public required string tenMon { get; set; }

        }
        public class UpdateSubjectDTO
        {
            public required string tenMon { get; set; }

        }
        public class DeleteSubjectDTO
        {
            public required string maBM { get; set; }
        }
    }
}