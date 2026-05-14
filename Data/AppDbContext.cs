using Microsoft.EntityFrameworkCore;
using StudentEFCoreDemo.Models;

namespace StudentEFCoreDemo.Data
{
    // Bridge between application and database
    public class AppDbContext : DbContext
    {
        // Constructor
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        // Students table
        public DbSet<Student> Students { get; set; }
    }
}