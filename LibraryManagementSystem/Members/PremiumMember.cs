using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Members
{
    public class PremiumMember : LibraryMember
    {
        public override int MaxItemsAllowed => 12;
        public override int LoanExtensionDays => 7;

        public PremiumMember(int id, string name) : base(id, name) { }
    }
}

