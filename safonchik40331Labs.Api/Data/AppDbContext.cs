using safonchik40331Labs.Domain.Entites;
using Microsoft.EntityFrameworkCore;

namespace safonchik40331Labs.Api.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books {get; set;}

        public DbSet<Author> Authors { get; set; }
    }
}
