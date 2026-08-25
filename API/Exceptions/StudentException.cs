using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.Exceptions
{
    public class StudentException
    {
        public class StudentBadRequestException : NotFoundException
        {
            public StudentBadRequestException(string message) : base(message) { }
        }
        public class StudentNotFoundException : BadRequestException
        {
            public StudentNotFoundException(string mess) : base(mess) { }

        }
    }
}