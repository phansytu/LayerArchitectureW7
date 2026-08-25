using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Request
{
    public class StudentRequestDTO
    {
        public class StudentCreateDTO
        {
            public required string Name { get; set; }
            public bool Gender { get; set; }
            public DateOnly DateOfBirth { get; set; }
            public required string Email { get; set; }
            public decimal DiemTB { get; set; }
            public required int ClassesId { get; set; }

        }
        public class StudentUpdateDTO
        {
            public required string Name { get; set; }
            public bool Gender { get; set; }
            public DateOnly DateOfBirth { get; set; }
            public required string Email { get; set; }
            public decimal DiemTB { get; set; }
            public required int ClassesId { get; set; }

        }
        public class StudentPatchDTO
        {
            public string? Name { get; set; }
            public bool? Gender { get; set; }
            public DateOnly? DateOfBirth { get; set; }
            public string? Email { get; set; }
            public decimal? DiemTB { get; set; }
        }

    }
}