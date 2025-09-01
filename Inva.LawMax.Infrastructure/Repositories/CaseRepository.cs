using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;
using Inva.LawMax.Infrastructure.Data;

namespace Inva.LawMax.Infrastructure.Repositories;

public class CaseRepository : GenericRepository<Case>, IGenericRepository<Case>
{
    public CaseRepository(LawMaxDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Retrieves all cases with their associated lawyer information loaded.
    /// </summary>
    /// <returns>A collection of cases with lawyer information included.</returns>
    public async Task<IEnumerable<Case>> GetCasesWithLawyerAsync()
    {
        return await _context.Cases
            .Include(c => c.Lawyer)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all cases associated with a specific lawyer.
    /// </summary>
    /// <param name="lawyerId">The unique identifier of the lawyer.</param>
    /// <returns>A collection of cases for the specified lawyer.</returns>
    public async Task<IEnumerable<Case>> GetCasesByLawyerIdAsync(int lawyerId)
    {
        return await _context.Cases
            .Include(c => c.Lawyer)
            .Where(c => c.LawyerId == lawyerId)
            .ToListAsync();
    }
}
