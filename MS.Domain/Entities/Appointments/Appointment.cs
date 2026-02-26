using MS.Domain.Common;
using MS.Domain.Entities.Doctors;
using MS.Domain.Entities.Patients;

namespace MS.Domain.Entities.Appointments;

public class Appointment : BaseEntity<int>
{
    public int DoctorId { get; private set; }
    public Doctor Doctor { get; private set; }
    public int PatientId { get; private set; }
    public Patient Patient { get; private set; }
    public DateOnly AppointmentDate { get; private set; }
    public TimeOnly AppointmentTime { get; private set; }
    public AppointmentStatus Status { get; private set; }

    public Appointment()
    {
        
    }
    public Appointment(int doctorId, int patientId, DateOnly appointmentDate, TimeOnly appointmentTime)
    {
        if (appointmentDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("تاریخ نوبت نمی تواند در گذشته باشد!");

        if (appointmentDate == DateOnly.FromDateTime(DateTime.Today) && 
            appointmentTime < TimeOnly.FromDateTime(DateTime.Now))
            throw new ArgumentException("زمان نوبت نمی تواند در گذشته باشد!");

        DoctorId = doctorId;
        PatientId = patientId;
        AppointmentDate = appointmentDate;
        AppointmentTime = appointmentTime;
        Status = AppointmentStatus.Scheduled;
    }

    public void Cancel()
    {
        if (AppointmentDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("نوبت گذشته را نمی توان کنسل کرد!");

        Status = AppointmentStatus.Cancelled;
    }
    public void Used()
    {
        if (AppointmentDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("نوبت گذشته را نمی توان تغییر داد!");

        if (AppointmentDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("نوبت هنوز فرا نرسیده است!");

        if (AppointmentDate == DateOnly.FromDateTime(DateTime.Today) &&
            AppointmentTime > TimeOnly.FromDateTime(DateTime.Now))
            throw new ArgumentException("نوبت هنوز فرا نرسیده است!");

        Status = AppointmentStatus.Used;
    }

    public void Reschedule(DateOnly appointmentDate, TimeOnly appointmentTime)
    {
        if (appointmentDate < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("تاریخ نمی تواند در گذشته باشد!");

        if (appointmentTime < TimeOnly.FromDateTime(DateTime.Now))
            throw new ArgumentException("زمان وارد شده قبل از زمان فعلی است!");

        if (Status is not AppointmentStatus.Scheduled)
            throw new InvalidOperationException("نوبت لغو شده را نمی‌توان تغییر داد");


        AppointmentDate = appointmentDate;
        AppointmentTime = appointmentTime;
    }
}

