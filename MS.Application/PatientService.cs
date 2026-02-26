using MS.Application.Contracts.Helper;
using MS.Application.Contracts.Patient;
using MS.Domain.Entities.Patients;

namespace MS.Application;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;

    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    public async Task<OperationResult> CreateAsync(PatientCreateModel command)
    {
        OperationResult operation = new();
        try
        {
            if (command is null)
                return operation.Failed(ApplicationMessages.NullValue);

            if (await _patientRepository.ExistsAscync(x => x.PhoneNumber == command.PhoneNumber))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            var patient = new Patient(command.FullName, command.PhoneNumber);
            await _patientRepository.CreateAsync(patient);
            await _patientRepository.SaveChangesAsync();
            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<OperationResult> UpdateAsync(PatientUpdateModel command)
    {
        OperationResult operation = new();
        try
        {
            var patient = await _patientRepository.GetByIdAsync(command.Id);
            if (patient is null) return operation.Failed(ApplicationMessages.RecordNotFound);

            if (await _patientRepository.ExistsAscync(x => x.PhoneNumber == command.PhoneNumber && x.Id != command.Id))
                return operation.Failed(ApplicationMessages.DuplicatedRecord);

            patient.Update(command.FullName, command.PhoneNumber);

            _patientRepository.Update(patient);
            await _patientRepository.SaveChangesAsync();
            return operation.Succeded();
        }
        catch (Exception ex)
        {
            return operation.Failed(ex.Message);
        }
    }

    public async Task<PatientViewModel> GetPatientByIdAsync(int id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);
        if (patient is null) return new PatientViewModel();
        return new PatientViewModel
        {
            Id = patient.Id,
            FullName = patient.FullName,
            PhoneNumber = patient.PhoneNumber,
        };
    }

    public async Task<List<PatientViewModel>> SearchPatientsAsync(string searchTerm)
    {
        var patients = await _patientRepository.SearchAsync(searchTerm);
        return patients.Select(x => new PatientViewModel
        {
            Id = x.Id,
            FullName = x.FullName,
            PhoneNumber = x.PhoneNumber,
        }).ToList();
    }
}
