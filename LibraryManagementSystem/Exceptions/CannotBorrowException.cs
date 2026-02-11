using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LibrarySystem.Exceptions
{
    public class CannotBorrowException : Exception
    {
        public CannotBorrowException(string message) : base(message) { }
    }
}
