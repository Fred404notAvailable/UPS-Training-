using Microsoft.EntityFrameworkCore;
using USP_Demo_Web_API.Models.Entity;

namespace USP_Demo_Web_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}