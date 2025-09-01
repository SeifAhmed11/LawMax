using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;
using Inva.LawMax.Infrastructure.Data;

namespace Inva.LawMax.Infrastructure.Repositories;

public class HearingRepository : GenericRepository<Hearing>, IHearingRepository
{
    public HearingRepository(LawMaxDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Retrieves all hearings with their associated case information loaded.
    /// </summary>
    /// <returns>A collection of hearings with case information included.</returns>
    public async Task<IEnumerable<Hearing>> GetHearingsWithCaseAsync()
    {
        return await _dbSet.Include(h => h.Case).ToListAsync();
    }

    /// <summary>
    /// Retrieves all hearings associated with a specific case.
    /// </summary>
    /// <param name="caseId">The unique identifier of the case.</param>
    /// <returns>A collection of hearings for the specified case.</returns>
    public async Task<IEnumerable<Hearing>> GetHearingsByCaseIdAsync(int caseId)
    {
        return await _dbSet.Where(h => h.CaseId == caseId).ToListAsync();
    }
}
