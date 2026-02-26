using Microsoft.EntityFrameworkCore;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Doctors;
using MS.Domain.Entities.Patients;
using MS.Domain.Entities.Schedules;
namespace MS.Infrastructure.EFCore;

public class ApplicationDbContext:DbContext
{
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Schedule> Schedules { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("dbo");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        //modelBuilder.Entity<Appointment>()
        //        .HasOne(a => a.Doctor)
        //        .WithMany(d => d.Appointments)
        //        .HasForeignKey(a => a.DoctorId);

        //modelBuilder.Entity<Appointment>()
        //    .HasOne(a => a.Patient)
        //    .WithMany(p => p.Appointments)
        //    .HasForeignKey(a => a.PatientId);

        //modelBuilder.Entity<Schedule>()
        //    .HasOne(s => s.Doctor)
        //    .WithMany(d => d.Schedules)
        //    .HasForeignKey(s => s.DoctorId);
    }
}
