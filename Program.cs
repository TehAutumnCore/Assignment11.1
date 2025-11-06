using System;
using System.Linq;
using System.Windows.Forms;

namespace Assignment11._1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
                if (!db.Books.Any())
                {
                    db.Books.AddRange(
                        new Book { ISBN = "9780132350884", Name = "Clean Code", Author = "Robert C. Martin", Description = "Craftsmanship" },
                        new Book { ISBN = "9780131103627", Name = "The C Programming Language", Author = "K&R", Description = "Classic C" }
                    );
                    db.SaveChanges();
                }
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
