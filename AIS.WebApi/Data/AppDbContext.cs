using AIS.WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AIS.WebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<StudentGroup> StudentGroups => Set<StudentGroup>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<AcademicLoad> AcademicLoads => Set<AcademicLoad>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<JournalEntry> Journal => Set<JournalEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        MapTable<Status>(modelBuilder, "statuses");
        MapTable<Specialty>(modelBuilder, "specialties");
        MapTable<Role>(modelBuilder, "roles");
        MapTable<Employee>(modelBuilder, "employees");
        MapTable<Discipline>(modelBuilder, "disciplines");
        MapTable<StudentGroup>(modelBuilder, "studentgroups");
        MapTable<Student>(modelBuilder, "students");
        MapTable<AcademicLoad>(modelBuilder, "academicloads");
        MapTable<Schedule>(modelBuilder, "schedules");
        MapTable<JournalEntry>(modelBuilder, "journal");

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusID);
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Specialty).WithMany().HasForeignKey(e => e.SpecialtyID);
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Role).WithMany().HasForeignKey(e => e.RoleID);

        modelBuilder.Entity<StudentGroup>()
            .HasOne(g => g.Specialty).WithMany().HasForeignKey(g => g.SpecialtyID);
        modelBuilder.Entity<StudentGroup>()
            .HasOne(g => g.DepartmentHead).WithMany().HasForeignKey(g => g.DepartmentHeadID);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Group).WithMany().HasForeignKey(s => s.GroupID);

        modelBuilder.Entity<AcademicLoad>()
            .HasOne(l => l.Employee).WithMany().HasForeignKey(l => l.EmployeeID);
        modelBuilder.Entity<AcademicLoad>()
            .HasOne(l => l.Discipline).WithMany().HasForeignKey(l => l.DisciplineID);
        modelBuilder.Entity<AcademicLoad>()
            .HasOne(l => l.Group).WithMany().HasForeignKey(l => l.GroupID);

        modelBuilder.Entity<Schedule>()
            .HasOne(s => s.Load).WithMany().HasForeignKey(s => s.LoadID);

        modelBuilder.Entity<JournalEntry>()
            .HasOne(j => j.Student).WithMany().HasForeignKey(j => j.StudentID);
        modelBuilder.Entity<JournalEntry>()
            .HasOne(j => j.Schedule).WithMany().HasForeignKey(j => j.ScheduleID);
    }

    private static void MapTable<T>(ModelBuilder modelBuilder, string table) where T : class
    {
        var entity = modelBuilder.Entity<T>();
        entity.ToTable(table);
        foreach (var property in entity.Metadata.GetProperties())
            property.SetColumnName(property.Name.ToLowerInvariant());

        var keyProp = entity.Metadata.GetProperties()
            .FirstOrDefault(p => p.Name.EndsWith("ID", StringComparison.Ordinal) && p.ClrType == typeof(int));
        if (keyProp != null)
            entity.HasKey(keyProp.Name);
    }
}
