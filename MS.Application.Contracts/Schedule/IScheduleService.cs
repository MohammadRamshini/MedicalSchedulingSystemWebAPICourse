using MS.Application.Contracts.Helper;

namespace MS.Application.Contracts.Schedule;

public interface IScheduleService
{
    Task<OperationResult> CreateAsync(ScheduleCreateModel command);
    Task<OperationResult> UpdateAsync(ScheduleUpdateModel command);
    Task<List<ScheduleViewModel>> GetSchedulesByDoctorIdAsync(int Id);
    Task<List<TimeSlot>> GetDoctorWorkingHoursForSpecificDateAsync(int doctorId, DateOnly date);
}
