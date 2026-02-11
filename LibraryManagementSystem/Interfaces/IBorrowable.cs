using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LibrarySystem.Enums;

namespace LibrarySystem.Interfaces
{
    public interface IBorrowable
    {
        int Id { get; }
        string Title { get; }
        int PublicationYear { get; }
        ItemStatus Status { get; set; }
        int MaxBorrowDays { get; }
    }
}

