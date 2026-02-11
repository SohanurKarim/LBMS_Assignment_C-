using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Loans
{
    public record OverdueLoanInfo(
       string MemberName,
       string ItemTitle,
       int DaysOverdue
   );
}
