namespace MS.Application.Contracts.Appoinment;

public class AppointmentViewModel
{
    public int Id { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public string Status { get; set; }
    public string Doctor { get; set; }
    public int PatientId { get; set; }
    public string Patient { get; set; }
}
