using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Response
{
    public class StudentAdvancedDTO
    {
        public int Id { get; set; }

        public string Msv { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string? Email { get; set; }

        public decimal DiemTb { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public string TenMon { get; set; } = string.Empty;
    }
}