using Microsoft.EntityFrameworkCore;

namespace Assignment11._1
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=books.db");
    }
}
