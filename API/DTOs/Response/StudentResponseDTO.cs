using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.Response
{
    public class StudentResponseDTO
    {

        public int Id { get; set; }
        public string? StudentCode { get; set; }
        public string? Name { get; set; }
        public string? Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? Email { get; set; }
        public decimal DiemTB { get; set; }
        public int ClassesId { get; set; }


    }
}