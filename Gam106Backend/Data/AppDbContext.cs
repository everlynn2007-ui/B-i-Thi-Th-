using Gam106Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Gam106Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Teacher> Teacher => Set<Teacher>();
    public DbSet<Classroom> Class => Set<Classroom>();
    public DbSet<Student> Student => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>().HasKey(t => t.TeacherId);
        modelBuilder.Entity<Classroom>().HasKey(c => c.ClassId);
        modelBuilder.Entity<Student>().HasKey(s => s.StudentId);

        modelBuilder.Entity<Teacher>().HasIndex(t => t.MSGV).IsUnique();
        modelBuilder.Entity<Classroom>().HasIndex(c => c.ClassCode).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(s => s.MSSV).IsUnique();

        modelBuilder.Entity<Classroom>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.Classes)
            .HasForeignKey(c => c.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Classroom)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
