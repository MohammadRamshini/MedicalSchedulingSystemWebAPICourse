using MS.Domain.Common;

namespace MS.Domain.Entities.Schedules;

public interface IScheduleRepository:IGenericRepository<int,Schedule>
{
    Task<List<Schedule>> GetByDoctorIdAsync(int doctorId);
    Task<(TimeOnly startDate, TimeOnly endDate)?> GetDoctorWorkingHoursForSpecificDateAsync(int doctorId, DateOnly date);
    Task<bool> AreWorkingHoursDefined(int doctorId, DateOnly date, TimeOnly time);
}
