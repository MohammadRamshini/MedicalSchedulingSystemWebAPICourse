using MS.Application.Contracts.Helper;

namespace MS.Application.Contracts.Appoinment;

public interface IAppointmentService
{
    Task<OperationResult> BookAppointmentAsync(AppointmentCreateModel command);
    Task<List<AppointmentViewModel>> GetAppointmentsByPatientAsync(int patientId);
    Task<OperationResult> ChangeAppointmentDateAsync(AppointmentChangeModel command);
    Task<OperationResult> CancelAppointmentAsync(int appointmentId);
    Task<OperationResult> UsedAppointmentAsync(int appointmentId);
}
