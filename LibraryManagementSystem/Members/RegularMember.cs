using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Members
{
    public class RegularMember : LibraryMember
    {
        public override int MaxItemsAllowed => 5;
        public override int LoanExtensionDays => 0;

        public RegularMember(int id, string name) : base(id, name) { }
    }
}

