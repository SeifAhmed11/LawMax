using Inva.LawMax.Domain.Entities;

namespace Inva.LawMax.Domain.Interfaces;

/// <summary>
/// Repository interface for managing Hearing entities with specialized query methods.
/// </summary>
public interface IHearingRepository : IGenericRepository<Hearing>
{
    /// <summary>
    /// Retrieves all hearings with their associated case information loaded.
    /// </summary>
    /// <returns>A collection of hearings with case information included.</returns>
    Task<IEnumerable<Hearing>> GetHearingsWithCaseAsync();

    /// <summary>
    /// Retrieves all hearings associated with a specific case.
    /// </summary>
    /// <param name="caseId">The unique identifier of the case.</param>
    /// <returns>A collection of hearings for the specified case.</returns>
    Task<IEnumerable<Hearing>> GetHearingsByCaseIdAsync(int caseId);
}
