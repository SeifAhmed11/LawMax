using Inva.LawMax.Application.DTOs;

namespace Inva.LawMax.Application.Interfaces;

public interface IHearingService
{
    Task<IEnumerable<HearingDto>> GetAllAsync();
    Task<HearingDto?> GetByIdAsync(int id);
    Task<IEnumerable<HearingDto>> GetByCaseIdAsync(int caseId);
    Task<HearingDto> CreateAsync(CreateHearingDto createHearingDto);
    Task<HearingDto> UpdateAsync(int id, UpdateHearingDto updateHearingDto);
    Task DeleteAsync(int id);
}
