using Inva.LawMax.Application.DTOs;

namespace Inva.LawMax.Application.Interfaces;

public interface ICaseService
{
    Task<IEnumerable<CaseDto>> GetAllAsync();
    Task<CaseDto?> GetByIdAsync(int id);
    Task<IEnumerable<CaseDto>> GetByLawyerIdAsync(int lawyerId);
    Task<CaseDto> CreateAsync(CreateCaseDto createCaseDto);
    Task<CaseDto> UpdateAsync(int id, UpdateCaseDto updateCaseDto);
    Task DeleteAsync(int id);
}
