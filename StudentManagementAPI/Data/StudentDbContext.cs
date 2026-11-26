using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Models.Entity;

namespace StudentManagementAPI.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Students");
                entity.HasKey(s => s.StudentId);
                entity.Property(s => s.StudentId).HasColumnType("uniqueidentifier");
                entity.Property(s => s.Name).HasColumnType("nvarchar(100)").IsRequired();
                entity.Property(s => s.Email).HasColumnType("nvarchar(100)").IsRequired();
                entity.Property(s => s.Phone).HasColumnType("nvarchar(15)").IsRequired();
                entity.Property(s => s.Age).HasColumnType("int").IsRequired();
                entity.Property(s => s.Course).HasColumnType("nvarchar(100)").IsRequired();
                entity.Property(s => s.Address).HasColumnType("nvarchar(250)").IsRequired(false);
            });
        }
    }
}
