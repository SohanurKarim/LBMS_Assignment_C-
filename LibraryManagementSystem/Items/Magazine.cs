using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Items
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; }
        public string PublicationMonth { get; }

        public override int MaxBorrowDays => 7;

        public Magazine(int id, string title, int issue, string month, int year)
            : base(id, title, year)
        {
            IssueNumber = issue;
            PublicationMonth = month;
        }

        public override string ToString()
        {
            return $"Magazine: {Title} (Issue {IssueNumber}, {PublicationMonth})";
        }
    }
}
