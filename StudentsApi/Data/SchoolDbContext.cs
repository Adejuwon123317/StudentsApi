using Microsoft.EntityFrameworkCore;
using StudentsApi.Entity;

namespace StudentsApi.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options ): base(options)
        {
            
        }

        public DbSet<Student> students { get; set; }
    }
}
