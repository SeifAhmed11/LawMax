using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;
using Inva.LawMax.Infrastructure.Data;

namespace Inva.LawMax.Infrastructure.Repositories;

public class LawyerRepository : GenericRepository<Lawyer>, IGenericRepository<Lawyer>
{
    public LawyerRepository(LawMaxDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Retrieves all lawyers with their associated cases loaded.
    /// </summary>
    /// <returns>A collection of lawyers with cases included.</returns>
    public async Task<IEnumerable<Lawyer>> GetLawyersWithCasesAsync()
    {
        return await _context.Lawyers
            .Include(l => l.Cases)
            .ToListAsync();
    }
}
