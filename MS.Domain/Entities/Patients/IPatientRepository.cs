using MS.Domain.Common;

namespace MS.Domain.Entities.Patients;

public interface IPatientRepository:IGenericRepository<int,Patient>
{
    Task<List<Patient>> SearchAsync(string searchTerm);
}
