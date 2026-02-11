
using LibrarySystem.Loans;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Members
{
    public abstract class LibraryMember
    {
        public int Id { get; }
        public string Name { get; }

        protected List<Loan> Loans { get; } = new();

        public abstract int MaxItemsAllowed { get; }
        public abstract int LoanExtensionDays { get; }

        protected LibraryMember(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public bool HasOverdueLoans()
            => Loans.Any(l => l.IsOverdue());

        public int ActiveLoans => Loans.Count(l => l.ReturnDate == null);

        public void AddLoan(Loan loan) => Loans.Add(loan);
        public void RemoveLoan(Loan loan) => Loans.Remove(loan);

        public override string ToString()
        {
            return $"{Name} ({GetType().Name})";
        }
    }
}

