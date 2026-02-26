namespace MS.Application.Contracts.Schedule;

public class ScheduleCreateModel
{
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int DoctorId { get; set; }
}
