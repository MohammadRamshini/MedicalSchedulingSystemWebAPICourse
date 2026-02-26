using MS.Domain.Common;
using MS.Domain.Constants;
using MS.Domain.Entities.Doctors;
using MS.Domain.Exceptions;

namespace MS.Domain.Entities.Schedules;
public class Schedule : BaseEntity<int>
{
    //private static readonly TimeSpan StartTime = new TimeSpan(8, 0, 0);  // 08:00:00
    //private static readonly TimeSpan EndTime = new TimeSpan(18, 0, 0);
    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public int DoctorId { get; private set; }
    public Doctor Doctor { get; set; }

    public Schedule(DateOnly date, TimeOnly startTime, TimeOnly endTime, int doctorId)
    {
        CheckDateAndTime(date, startTime, endTime);

        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        DoctorId = doctorId;
    }

    public void Update(DateOnly date, TimeOnly startTime, TimeOnly endTime, int doctorId)
    {
        CheckDateAndTime(date,startTime,endTime);

        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        DoctorId = doctorId;
    }

    private void CheckDateAndTime(DateOnly date , TimeOnly startTime, TimeOnly endTime)
    {
        //if (startTime.ToTimeSpan() < ScheduleConstants.WorkStart && endTime.ToTimeSpan() > ScheduleConstants.WorkEnd)
        //    throw new InvalidScheduleTimeException();

        if (date < DateOnly.FromDateTime(DateTime.Today))
            throw new ScheduleHasPassedException(date);
    }
}
