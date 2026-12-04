using Gam106Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Gam106Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>().HasIndex(t => t.Code).IsUnique();
        modelBuilder.Entity<Classroom>().HasIndex(c => c.Code).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(s => s.Code).IsUnique();

        modelBuilder.Entity<Classroom>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.Classes)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Classroom)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
