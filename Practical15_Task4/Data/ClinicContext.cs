using Microsoft.EntityFrameworkCore;
using Practical15_Task4.Models;

namespace Practical15_Task4.Data;

// Деректер қорымен байланыс (Entity Framework Core + SQLite)
public class ClinicContext : DbContext
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }

    // Деректер қоры файлы бағдарламамен бір қалтада сақталады
    public static string DbPath => Path.Combine(AppContext.BaseDirectory, "clinic.db");

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Doctor>(e =>
        {
            e.ToTable("Doctors");
            e.Property(d => d.FullName).IsRequired().HasMaxLength(100);
            e.Property(d => d.Specialization).IsRequired().HasMaxLength(100);
            e.Property(d => d.MaxPatientsPerDay).HasDefaultValue(5);
        });

        model.Entity<Patient>(e =>
        {
            e.ToTable("Patients");
            e.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            e.Property(p => p.Gender).IsRequired().HasMaxLength(10);
            e.Property(p => p.Diagnosis).IsRequired().HasMaxLength(100);
            e.Property(p => p.Department).IsRequired().HasMaxLength(100);

            // Patients.DoctorId -> Doctors.Id
            e.HasOne(p => p.Doctor)
             .WithMany(d => d.Patients)
             .HasForeignKey(p => p.DoctorId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
