using MS.Application.Contracts.Doctor;
using MS.Application.Contracts.Helper;
using MS.Domain.Entities.Doctors;

namespace MS.Application;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;

    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }

    public async Task<OperationResult> CreateAsync(DoctorCreateModel command)
    {
        OperationResult operation = new();
        try
        {
            if (command is null) return operation.Failed(ApplicationMessages.NullValue);

            if (await _doctorRepository.ExistsAscync(x => x.MedicalSystemNumber == command.MedicalSystemNumber))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            var doctor = new Doctor(command.FullName, command.Specialty, command.MedicalSystemNumber);
            await _doctorRepository.CreateAsync(doctor);
            await _doctorRepository.SaveChangesAsync();
            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<OperationResult> UpdateAsync(DoctorUpdateModel command)
    {
        OperationResult operation = new();
        try
        {
            var doctor = await _doctorRepository.GetByIdAsync(command.Id);
            if (doctor is null) return operation.Failed(ApplicationMessages.NullValue);

            if (await _doctorRepository.ExistsAscync(x => x.MedicalSystemNumber == command.MedicalSystemNumber && x.Id != command.Id))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            doctor.Update(command.FullName, command.Specialty, command.MedicalSystemNumber);

            _doctorRepository.Update(doctor);
            await _doctorRepository.SaveChangesAsync();
            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<List<DoctorViewModel>> GetAllDoctorsAsync()
    {
        var doctors = await _doctorRepository.GetAllAsync();
        if (doctors == null || !doctors.Any())
            return new List<DoctorViewModel>();
        return doctors.Select(x => new DoctorViewModel
        {
            Id = x.Id,
            FullName = x.FullName,
            Specialty = x.Specialty,
            MedicalSystemNumber = x.MedicalSystemNumber
        }).ToList();
    }

    public async Task<DoctorViewModel?> GetDoctorByIdAsync(int id)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id);
        if (doctor == null) return null;
        return new DoctorViewModel
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Specialty = doctor.Specialty,
            MedicalSystemNumber = doctor.MedicalSystemNumber
        };
    }
}

