using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Items
{
    public class Audiobook : LibraryItem
    {
        public string Narrator { get; }
        public int DurationMinutes { get; }

        public override int MaxBorrowDays => 21;

        public Audiobook(int id, string title, string narrator, int duration, int year)
            : base(id, title, year)
        {
            if (duration <= 0)
                throw new ArgumentException("Duration must be positive.");

            Narrator = narrator;
            DurationMinutes = duration;
        }

        public override string ToString()
        {
            return $"Audiobook: {Title}, Narrator: {Narrator}, {DurationMinutes} min";
        }
    }
}

