using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.DTOs.response
{
    public class ThongKeClasses
    {
        public int ClassesId { get; set; }

        public string ClassName { get; set; } = string.Empty;

        public string ChuyenNganh { get; set; } = string.Empty;

        public int SoLuongStudent { get; set; }

        public decimal DiemTrungBinh { get; set; }

        public decimal DiemCaoNhat { get; set; }

        public decimal DiemThapNhat { get; set; }
    }
}