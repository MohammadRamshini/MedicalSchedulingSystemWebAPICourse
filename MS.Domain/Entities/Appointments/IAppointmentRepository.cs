using MS.Domain.Common;

namespace MS.Domain.Entities.Appointments;

public interface IAppointmentRepository:IGenericRepository<int,Appointment>
{
    //Task<Appointment> GetAppointmentByIdAsync(int id);
    Task<List<Appointment>> GetAppointmentsByDoctorAndDateAsync(int doctorId, DateOnly date);
    Task<bool> IsOverlappingAsync(int doctorId, DateOnly appointmentDate,TimeOnly appointmentTime);
    Task<List<Appointment>> GetAppointmentsByPatientAsync(int patientId);
}
