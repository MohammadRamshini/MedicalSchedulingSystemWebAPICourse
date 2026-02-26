using MS.Application.Contracts.Helper;

namespace MS.Application.Contracts.Patient;
public interface IPatientService
{
    Task<OperationResult> CreateAsync(PatientCreateModel command);
    Task<OperationResult> UpdateAsync(PatientUpdateModel command);
    Task<PatientViewModel> GetPatientByIdAsync(int id);
    Task<List<PatientViewModel>> SearchPatientsAsync(string searchTerm);
}
