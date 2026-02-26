using Microsoft.EntityFrameworkCore;
using MS.Domain.Entities.Patients;

namespace MS.Infrastructure.EFCore.Repositories;

public class PatientRepository : GenericRepository<int, Patient>, IPatientRepository
{
    private readonly ApplicationDbContext _dbContext;

    public PatientRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Patient>> SearchAsync(string searchTerm)
    {
        return await _dbContext.Patients
               .Where(p => p.FullName.Contains(searchTerm) || p.PhoneNumber.Contains(searchTerm))
               .ToListAsync();
    }
}
