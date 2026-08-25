using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentAPIw6.API.Exceptions
{
    public class SubjectException : Exception
    {
        public class SubjectBadRequestException : NotFoundException
        {
            public SubjectBadRequestException(string message) : base(message) { }
        }
        public class SubjectNotFoundException : BadRequestException
        {
            public SubjectNotFoundException(string mess) : base(mess) { }

        }
    }
}