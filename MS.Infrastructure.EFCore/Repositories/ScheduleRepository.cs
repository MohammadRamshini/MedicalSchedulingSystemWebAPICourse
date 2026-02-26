using Microsoft.EntityFrameworkCore;
using MS.Domain.Entities.Schedules;

namespace MS.Infrastructure.EFCore.Repositories;

public class ScheduleRepository : GenericRepository<int, Schedule>, IScheduleRepository
{
    private readonly ApplicationDbContext _context;

    public ScheduleRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> AreWorkingHoursDefined(int doctorId, DateOnly date, TimeOnly time)
    {
        return await _context.Schedules.AnyAsync(x => x.DoctorId == doctorId &&
        x.Date == date && x.StartTime <= time && x.EndTime > time);
    }

    public async Task<List<Schedule>> GetByDoctorIdAsync(int doctorId)
    {
        return await _context.Schedules.Where(x => x.DoctorId == doctorId &&
        x.Date >= DateOnly.FromDateTime(DateTime.Today)).ToListAsync();
    }

    public async Task<(TimeOnly startDate, TimeOnly endDate)?> GetDoctorWorkingHoursForSpecificDateAsync(int doctorId, DateOnly date)
    {
        var schedule = await _context.Schedules.FirstOrDefaultAsync(x => x.DoctorId == doctorId && x.Date == date);
        if (schedule == null)
            return null;
        return (schedule.StartTime, schedule.EndTime);
    }
}
