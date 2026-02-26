namespace MS.Application.Contracts.Schedule
{
    public class TimeSlot
    {
        public TimeOnly StartDate { get; set; }
        public bool IsReserved { get; set; }
    }
}
