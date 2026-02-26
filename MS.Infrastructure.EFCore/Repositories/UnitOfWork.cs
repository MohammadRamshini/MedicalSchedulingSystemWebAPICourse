using Microsoft.EntityFrameworkCore.Storage;
using MS.Domain.Common;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Doctors;
using MS.Domain.Entities.Patients;
using MS.Domain.Entities.Schedules;

namespace MS.Infrastructure.EFCore.Repositories;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction _transaction;
    public IPatientRepository PatientRepository { get; }
    public IDoctorRepository DoctorRepository { get; }
    public IScheduleRepository ScheduleRepository { get; }
    public IAppointmentRepository AppointmentRepository { get; }
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        PatientRepository = new PatientRepository(context);
        DoctorRepository = new DoctorRepository(context);
        ScheduleRepository = new ScheduleRepository(context);
        AppointmentRepository = new AppointmentRepository(context);
    }
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        await _transaction.CommitAsync();
    }

    public async Task RollbackTransactionAsync()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
