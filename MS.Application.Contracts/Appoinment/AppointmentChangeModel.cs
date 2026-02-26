namespace MS.Application.Contracts.Appoinment;

public class AppointmentChangeModel
{
    public int AppointmentId { get; set; }
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
}
