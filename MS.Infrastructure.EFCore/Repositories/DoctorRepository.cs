using MS.Domain.Entities.Doctors;

namespace MS.Infrastructure.EFCore.Repositories;

public class DoctorRepository:GenericRepository<int,Doctor> , IDoctorRepository
{
    private readonly ApplicationDbContext _context;

    public DoctorRepository(ApplicationDbContext context):base(context)
    {
        _context = context;
    }
}
