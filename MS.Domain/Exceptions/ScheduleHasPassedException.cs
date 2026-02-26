namespace MS.Domain.Exceptions
{
    public class ScheduleHasPassedException:Exception
    {
        public ScheduleHasPassedException(DateOnly date):base($"تاریخ انتخابی {date} گذشته می باشد!")
        {
            
        }
    }
}
