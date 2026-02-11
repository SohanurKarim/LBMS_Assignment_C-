using LibrarySystem.Enums;
using LibrarySystem.Interfaces;


namespace LibrarySystem.Items
{
    public abstract class LibraryItem : IBorrowable
    {
        public int Id { get; }
        public string Title { get; }
        public int PublicationYear { get; }
        public ItemStatus Status { get; set; }
        public ItemCondition Condition { get; private set; }

        public abstract int MaxBorrowDays { get; }

        protected LibraryItem(int id, string title, int year)
        {
            if (year > DateTime.Now.Year)
                throw new ArgumentException("Publication year cannot be in the future.");

            Id = id;
            Title = title;
            PublicationYear = year;
            Status = ItemStatus.Available;
            Condition = ItemCondition.Good;
        }

        public void ReportDamage()
        {
            Condition = ItemCondition.Damaged;
            Status = ItemStatus.Damaged;
        }

        public override string ToString()
        {
            return $"{Title} ({PublicationYear}) - {Status} - {Condition}";
        }
    }
}

