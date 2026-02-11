using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LibrarySystem.Enums;
using LibrarySystem.Exceptions;
using LibrarySystem.Interfaces;
using LibrarySystem.Loans;
using LibrarySystem.Members;

namespace LibrarySystem
{
    public class Library
    {
        private readonly List<IBorrowable> _items = new();
        private readonly List<LibraryMember> _members = new();
        private readonly List<Loan> _loans = new();

        public void AddItem(IBorrowable item) => _items.Add(item);
        public void RegisterMember(LibraryMember member) => _members.Add(member);

        public void BorrowItem(LibraryMember member, IBorrowable item)
        {
            if (member.ActiveLoans >= member.MaxItemsAllowed)
                throw new MaximumItemsReachedException("Maximum borrow limit reached.");

            if (item.Status != ItemStatus.Available)
                throw new CannotBorrowException("Item is not available.");

            if (member.HasOverdueLoans())
                throw new CannotBorrowException("Member has overdue items.");

            var loan = new Loan(item, member);
            item.Status = ItemStatus.Borrowed;

            member.AddLoan(loan);
            _loans.Add(loan);
        }

        public void ReturnItem(Loan loan)
        {
            loan.ReturnItem();
            loan.Item.Status = ItemStatus.Available;
            loan.Member.RemoveLoan(loan);
        }

        public void RenewLoan(Loan loan)
        {
            loan.Renew();
        }

        public IEnumerable<OverdueLoanInfo> GetOverdueLoans()
        {
            return _loans
                .Where(l => l.IsOverdue())
                .Select(l =>
                    new OverdueLoanInfo(
                        l.Member.Name,
                        l.Item.Title,
                        (DateTime.Now - l.DueDate).Days));
        }

        public IEnumerable<IBorrowable> FindItemsByTitle(string title)
        {
            return _items
                .Where(i => i.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }
    }
}

