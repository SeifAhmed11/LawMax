using Inva.LawMax.Application.DTOs;

namespace Inva.LawMax.Application.Interfaces;

public interface ILawyerService
{
    Task<IEnumerable<LawyerDto>> GetAllAsync();
    Task<LawyerDto?> GetByIdAsync(int id);
    Task<LawyerDto> CreateAsync(CreateLawyerDto createLawyerDto);
    Task<LawyerDto> UpdateAsync(int id, UpdateLawyerDto updateLawyerDto);
    Task DeleteAsync(int id);
}
