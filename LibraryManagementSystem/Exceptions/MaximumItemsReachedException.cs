using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace LibrarySystem.Exceptions
{
    public class MaximumItemsReachedException : Exception
    {
        public MaximumItemsReachedException(string message) : base(message) { }
    }
}

