using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Response
{
    public class ClassesResponseDTO
    {
        public int Id { get; set; }

        public string ClassCode { get; set; } = null!;
        public required string ClassName { get; set; }
        public required string ChuyenNganh { get; set; }
        public required int SubjectId { get; set; }

    }
}