using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MS.Application;
using MS.Application.Contracts.Appoinment;
using MS.Application.Contracts.Doctor;
using MS.Application.Contracts.Patient;
using MS.Application.Contracts.Schedule;
using MS.Domain.Common;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Doctors;
using MS.Domain.Entities.Patients;
using MS.Domain.Entities.Schedules;
using MS.Infrastructure.EFCore;
using MS.Infrastructure.EFCore.Repositories;

namespace MS.Infrastructure.Configurations;

public static class Bootstrapper
{
    public static IServiceCollection WireUp(this IServiceCollection services, string connectionString)
    {
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IPatientRepository , PatientRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IAppointmentRepository,  AppointmentRepository>();
        services.AddScoped<IScheduleRepository, ScheduleRepository>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddDbContext<ApplicationDbContext>(x=>x.UseSqlServer(connectionString));
        return services;
    }
}
