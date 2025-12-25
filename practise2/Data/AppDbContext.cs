using Microsoft.EntityFrameworkCore;
using practise2.Models;

namespace practise2.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Student> Students => Set<Student>();

        public DbSet<User> Users  { get; set; }
    }
}
