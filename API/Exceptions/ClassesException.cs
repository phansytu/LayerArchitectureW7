using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace StudentAPIw6.API.Exceptions
{
    public class ClassesException : Exception
    {
        public class ClassesBadRequestException : NotFoundException
        {
            public ClassesBadRequestException(string message) : base(message) { }
        }
        public class ClassesNotFoundException : BadRequestException
        {
            public ClassesNotFoundException(string mess) : base(mess) { }

        }
    }
}