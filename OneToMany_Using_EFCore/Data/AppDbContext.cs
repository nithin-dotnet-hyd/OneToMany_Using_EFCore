using Microsoft.EntityFrameworkCore;
using OneToMany_Using_EFCore.Models;
using System.Collections.Generic;

namespace OneToMany_Using_EFCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}
