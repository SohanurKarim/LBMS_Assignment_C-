using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Items
{
    public class Book : LibraryItem
    {
        public string Author { get; }

        public override int MaxBorrowDays => 14;

        public Book(int id, string title, string author, int year)
            : base(id, title, year)
        {
            Author = author;
        }

        public override string ToString()
        {
            return $"Book: {Title}, Author: {Author}";
        }
    }
}
