using Assignment1CQRS.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment1CQRS.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options) { }
        public DbSet<Student> Students => Set<Student>();
    }
}
