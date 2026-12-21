using api1.modles;
using Microsoft.EntityFrameworkCore;

namespace api1.Data
{
    public class Context:DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) //connect to database receives what we send from program.cs
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Book 1", Author = "Author 1", YearOfPublish = 2020},
                new Book { Id = 2, Title = "Book 2", Author = "Author 2", YearOfPublish = 2021 }
            );
        }
        public DbSet<Book> Books { get; set; } //table name
    }
}
