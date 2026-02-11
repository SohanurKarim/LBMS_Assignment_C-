using LibrarySystem;
using LibrarySystem.Interfaces;
using LibrarySystem.Items;
using LibrarySystem.Members;


class Program
{
    static void Main()
    {
        var library = new Library();


        // Here coding for Add 6 items
        List<IBorrowable> items = new()
            {
                new Book(1, "Math", "Mr. Rahim", 2008),
                new Book(2, "Bangla", "Mr. Karim", 2024),
                new Magazine(3, "Kisor Alo", 12, "March", 2024),
                new Magazine(4, "Kia", 8, "April", 2023),
                new Audiobook(5, "Lalon giti", "Lalon Pagla", 300, 2019),
                new Audiobook(6, "Folk Song", "Andru", 280, 2018)
            };

        foreach (var item in items)
            library.AddItem(item);

        //Here coding for Register members
        var m1 = new RegularMember(1, "Rahim");
        var m2 = new RegularMember(2, "Karim");
        var m3 = new PremiumMember(3, "Ayesha");

        library.RegisterMember(m1);
        library.RegisterMember(m2);
        library.RegisterMember(m3);

        try
        {
            library.BorrowItem(m1, items[0]);
            library.BorrowItem(m1, items[1]);
            library.BorrowItem(m3, items[2]);
            library.BorrowItem(m3, items[3]);
            library.BorrowItem(m3, items[4]);

            // here coding for exception
            library.BorrowItem(m1, items[0]);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\n--- Search Result: 'Code' ---");
        foreach (var item in library.FindItemsByTitle("Math"))
            Console.WriteLine(item);

        Console.WriteLine("\n--- Overdue Loans ---");
        foreach (var overdue in library.GetOverdueLoans())
            Console.WriteLine(overdue);
    }
}

