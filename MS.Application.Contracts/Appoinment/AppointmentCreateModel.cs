namespace MS.Application.Contracts.Appoinment;

public class AppointmentCreateModel
{
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
}
