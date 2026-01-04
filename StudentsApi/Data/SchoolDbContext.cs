using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentsApi.Entity;

namespace StudentsApi.Data
{
    public class SchoolDbContext : IdentityDbContext<AppUser>
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options ): base(options)
        {
            
        }

        public DbSet<Student> students { get; set; }
    }
}
