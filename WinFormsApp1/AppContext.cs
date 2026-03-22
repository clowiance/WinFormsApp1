using Microsoft.EntityFrameworkCore;

class AppContext : DbContext
{
    public DbSet<Student> students { get; set; }
    public DbSet<Course> courses { get; set; }
    public DbSet<Teacher> teachers { get; set; }
    public DbSet<Enrollment> enrollments { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=chotkadb;Trusted_Connection=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Enrollment>()
            .HasKey(e => new { e.StudentId, e.CourseId });

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Student)
            .WithMany(s => s.enrollments)
            .HasForeignKey(e => e.StudentId);

        modelBuilder.Entity<Enrollment>()
            .HasOne(e => e.Course)
            .WithMany(c => c.enrollments)
            .HasForeignKey(e => e.CourseId);

        modelBuilder.Entity<Course>()
            .Property(c => c.Title)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Course>()
            .Property(c => c.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Course>()
            .HasOne(c => c.Teacher)
            .WithMany(t => t.courses)
            .HasForeignKey(c => c.TeacherId);

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.Email)
            .IsUnique();
    }
}