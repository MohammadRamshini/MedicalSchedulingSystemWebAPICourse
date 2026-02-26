using MS.Application.Contracts.Helper;
using MS.Application.Contracts.Schedule;
using MS.Domain.Entities.Appointments;
using MS.Domain.Entities.Schedules;

namespace MS.Application;

public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository _scheduleRepository;
    private readonly IAppointmentRepository _appointmentsRepository;

    public ScheduleService(IScheduleRepository scheduleRepository, IAppointmentRepository appointmentsRepository)
    {
        _scheduleRepository = scheduleRepository;
        _appointmentsRepository = appointmentsRepository;
    }

    public async Task<OperationResult> CreateAsync(ScheduleCreateModel command)
    {
        OperationResult operation = new();
        try
        {
            if (command is null) return operation.Failed(ApplicationMessages.NullValue);

            if (await _scheduleRepository.ExistsAscync(x => x.DoctorId == command.DoctorId && x.Date == command.Date))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            var schedule = new Schedule(command.Date, command.StartTime, command.EndTime, command.DoctorId);

            await _scheduleRepository.CreateAsync(schedule);
            await _scheduleRepository.SaveChangesAsync();

            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<OperationResult> UpdateAsync(ScheduleUpdateModel command)
    {
        OperationResult operation = new();
        try
        {
            var schedule = await _scheduleRepository.GetByIdAsync(command.Id);
            if (schedule is null) return operation.Failed(ApplicationMessages.RecordNotFound);

            if (await _scheduleRepository.ExistsAscync(x => x.DoctorId == command.DoctorId &&
                x.Date == command.Date && x.Id != command.Id))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            schedule.Update(command.Date, command.StartTime, command.EndTime, command.DoctorId);

            _scheduleRepository.Update(schedule);
            await _scheduleRepository.SaveChangesAsync();

            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<List<ScheduleViewModel>> GetSchedulesByDoctorIdAsync(int Id)
    {
        var schedules = await _scheduleRepository.GetByDoctorIdAsync(Id);
        return schedules.Select(s => new ScheduleViewModel
        {
            Id = s.Id,
            Date = s.Date,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            DoctorId = s.DoctorId,
        }).ToList();
    }

    public async Task<List<TimeSlot>> GetDoctorWorkingHoursForSpecificDateAsync(int doctorId, DateOnly date)
    {
        var times = await _scheduleRepository.GetDoctorWorkingHoursForSpecificDateAsync(doctorId, date);
        if (times is null) return new List<TimeSlot>();

        var reservedTimes = await _appointmentsRepository.GetAppointmentsByDoctorAndDateAsync(doctorId, date);

        var slots = new List<TimeSlot>();
        TimeOnly current = times.Value.startDate;
        while (current < times.Value.endDate)
        {
            var slot = new TimeSlot
            {
                StartDate = current,
                IsReserved = reservedTimes.Any(x => x.AppointmentTime == current),
            };
            slots.Add(slot);
            current = current.AddMinutes(20);
        }
        return slots;
    }
}
