using MS.Application.Contracts.Appoinment;
using MS.Application.Contracts.Helper;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Patients;
using MS.Domain.Entities.Schedules;

// منطق در مدل‌ها قرار دارد و سرویس‌ها فقط مسئول هماهنگی هستند.
namespace MS.Application;
public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IScheduleRepository _scheduleRepository;

    public AppointmentService(IAppointmentRepository appointmentRepository, IPatientRepository patientRepository, IScheduleRepository scheduleRepository)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _scheduleRepository = scheduleRepository;
    }

    public async Task<OperationResult> BookAppointmentAsync(AppointmentCreateModel command)
    {
        OperationResult result = new();

        // بررسی وجود بیمار 
        var patient = await _patientRepository.GetByIdAsync(command.PatientId);
        if (patient is null)
            return result.Failed();

        // بررسی وجود برنامه کاری برای روز خاص
        var schedule = await _scheduleRepository.AreWorkingHoursDefined(command.DoctorId, command.AppointmentDate, command.AppointmentTime);
        if(schedule is false)
            return result.Failed(ApplicationMessages.AppointmentRegistrationNotPossibleThisTime);

        //var schedules = await _scheduleRepository.GetByDoctorIdAsync(command.DoctorId);
        //var scheduleForDay = schedules.FirstOrDefault(x =>
        //    x.Date == command.AppointmentDate &&
        //    x.StartTime <= command.AppointmentTime &&
        //    x.EndTime > command.AppointmentTime);

        //if (scheduleForDay == null)
        //    return result.Failed(ApplicationMessages.AppointmentRegistrationNotPossibleThisTime);

        // بررسی تداخل نوبت
        bool isOverlapping = await _appointmentRepository.IsOverlappingAsync(command.DoctorId, command.AppointmentDate, command.AppointmentTime);
        if (isOverlapping)
            return result.Failed(ApplicationMessages.AppointmentRegistrationNotPossibleThisTime);

        // ایجاد نوبت جدید
        var appointment = new Appointment(command.DoctorId, command.PatientId, command.AppointmentDate, command.AppointmentTime);
        await _appointmentRepository.CreateAsync(appointment);
        await _appointmentRepository.SaveChangesAsync();
        // ارسال پیام
        return result.Succeded();
    }



    public async Task<OperationResult> ChangeAppointmentDateAsync(AppointmentChangeModel command)
    {
        OperationResult result = new();
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(command.AppointmentId);
            if (appointment is null)
                return result.Failed(ApplicationMessages.RecordNotFound);

            // بررسی وجود برنامه کاری برای روز خاص
            var schedules = await _scheduleRepository.GetByDoctorIdAsync(appointment.DoctorId);
            var scheduleForDay = schedules.FirstOrDefault(x =>
                x.Date == command.AppointmentDate &&
                x.StartTime <= command.AppointmentTime &&
                x.EndTime > command.AppointmentTime);

            if (scheduleForDay is null)
                return result.Failed(ApplicationMessages.AppointmentRegistrationNotPossibleThisTime);

            // بررسی تداخل نوبت
            bool isOverlapping = await _appointmentRepository.IsOverlappingAsync(appointment.DoctorId, command.AppointmentDate, command.AppointmentTime);
            if (isOverlapping)
                return result.Failed(ApplicationMessages.AppointmentRegistrationNotPossibleThisTime);

            appointment.Reschedule(command.AppointmentDate, command.AppointmentTime);
            _appointmentRepository.Update(appointment);
            await _appointmentRepository.SaveChangesAsync();
            // ارسال پیام
            return result.Succeded();
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }

    }
    public async Task<OperationResult> CancelAppointmentAsync(int appointmentId)
    {
        OperationResult result = new();
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment is null)
            return result.Failed(ApplicationMessages.RecordNotFound);

        appointment.Cancel();
        _appointmentRepository.Update(appointment);
        await _appointmentRepository.SaveChangesAsync();
        // ارسال پیام
        return result.Succeded();
    }

    public async Task<OperationResult> UsedAppointmentAsync(int appointmentId)
    {
        OperationResult result = new();
        try
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (appointment is null)
                return result.Failed(ApplicationMessages.RecordNotFound);

            appointment.Used();
            _appointmentRepository.Update(appointment);
            await _appointmentRepository.SaveChangesAsync();
            // ارسال پیام
            return result.Succeded();
        }
        catch (Exception ex)
        {
            return result.Failed(ex.Message);
        }
    }

    public async Task<List<AppointmentViewModel>> GetAppointmentsByPatientAsync(int patientId)
    {
        var appointments = await _appointmentRepository.GetAppointmentsByPatientAsync(patientId);
        return appointments.Select(static x => new AppointmentViewModel
        {
            Id = x.Id,
            AppointmentDate = x.AppointmentDate,
            AppointmentTime = x.AppointmentTime,
            Status = x.Status.ToString(),
            Doctor = x.Doctor.FullName,
            Patient = x.Patient.FullName
        }).ToList();
    }
}