using Microsoft.EntityFrameworkCore;
using MS.Domain.Entities.Appointments;

namespace MS.Infrastructure.EFCore.Repositories;

public class AppointmentRepository : GenericRepository<int, Appointment>, IAppointmentRepository
{
    private readonly ApplicationDbContext _context;

    public AppointmentRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAppointmentsByPatientAsync(int patientId)
    {
        return await _context.Appointments
                .Where(a => a.PatientId == patientId).Include(x=>x.Doctor).Include(x=>x.Patient).OrderByDescending(x=>x.AppointmentDate)
                .ToListAsync();
    }

    public async Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateOnly date)
    {
        return await _context.Appointments
        .Where(a => a.DoctorId == doctorId && a.AppointmentDate == date && a.Status == AppointmentStatus.Scheduled)
        .ToListAsync();
    }

    public async Task<bool> IsOverlappingAsync(int doctorId, DateOnly appointmentDate, TimeOnly appointmentTime)
    {
        return await _context.Appointments.AnyAsync(a =>
        a.DoctorId == doctorId &&
        a.AppointmentDate == appointmentDate &&
        a.AppointmentTime == appointmentTime &&
        a.Status == AppointmentStatus.Scheduled);
    }
}
