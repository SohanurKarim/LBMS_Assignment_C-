using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibrarySystem.Interfaces;
using LibrarySystem.Members;

namespace LibrarySystem.Loans
{
    public class Loan
    {
        public IBorrowable Item { get; }
        public LibraryMember Member { get; }
        public DateTime BorrowDate { get; }
        public DateTime DueDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public bool Renewed { get; private set; }

        public Loan(IBorrowable item, LibraryMember member)
        {
            Item = item;
            Member = member;
            BorrowDate = DateTime.Now;
            DueDate = BorrowDate.AddDays(item.MaxBorrowDays);
        }

        public void Renew()
        {
            if (Renewed)
                throw new InvalidOperationException("Loan already renewed.");

            DueDate = DueDate.AddDays(Member.LoanExtensionDays);
            Renewed = true;
        }

        public void ReturnItem()
        {
            ReturnDate = DateTime.Now;
        }

        public bool IsOverdue()
            => ReturnDate == null && DateTime.Now > DueDate;

        public decimal CalculateFine()
        {
            if (ReturnDate == null || ReturnDate <= DueDate)
                return 0;

            return (decimal)(ReturnDate.Value - DueDate).Days * 1.5m;
        }
    }
}

