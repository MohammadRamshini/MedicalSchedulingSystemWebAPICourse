using MS.Application.Contracts.Helper;

namespace MS.Application.Contracts.Doctor;

public interface IDoctorService
{
    Task<OperationResult> CreateAsync(DoctorCreateModel command);
    Task<OperationResult> UpdateAsync(DoctorUpdateModel command);
    Task<DoctorViewModel?> GetDoctorByIdAsync(int id);
    Task<List<DoctorViewModel>> GetAllDoctorsAsync();
}
