using System;
using System.Linq;

public class Assignment11_1
{
    public static void Main()
    {
        Console.WriteLine("Problem: Books Inventory (Code-First, SQLite)\n");

        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        if (!db.Books.Any())
        {
            db.Books.AddRange(
                new Book
                {
                    ISBN = "9780132350884",
                    Name = "Clean Code",
                    Author = "Robert C. Martin",
                    Description = "A handbook of agile software craftsmanship."
                },
                new Book
                {
                    ISBN = "9780131103627",
                    Name = "The C Programming Language",
                    Author = "Kernighan & Ritchie",
                    Description = "The classic C reference."
                },
                new Book
                {
                    ISBN = "9781492056812",
                    Name = "C# in a Nutshell",
                    Author = "Joseph Albahari",
                    Description = "Comprehensive C# reference."
                }
            );
            db.SaveChanges();
        }

        Console.WriteLine("Books in Inventory:");
        foreach (var b in db.Books.OrderBy(b => b.ISBN))
            Console.WriteLine($"{b.ISBN} | {b.Name} | {b.Author} | {b.Description}");
    }
}
