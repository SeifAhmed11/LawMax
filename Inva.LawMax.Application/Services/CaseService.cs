using AutoMapper;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;

namespace Inva.LawMax.Application.Services;

public class CaseService : ICaseService
{
    private readonly IGenericRepository<Case> _caseRepository;
    private readonly IGenericRepository<Lawyer> _lawyerRepository;
    private readonly IMapper _mapper;

    public CaseService(IGenericRepository<Case> caseRepository, IGenericRepository<Lawyer> lawyerRepository, IMapper mapper)
    {
        _caseRepository = caseRepository;
        _lawyerRepository = lawyerRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all cases from the database with associated lawyer information.
    /// </summary>
    /// <returns>A collection of case DTOs with lawyer names populated.</returns>
    public async Task<IEnumerable<CaseDto>> GetAllAsync()
    {
        var cases = await _caseRepository.GetAllAsync();
        var caseDtos = new List<CaseDto>();
        
        foreach (var caseEntity in cases)
        {
            var caseDto = _mapper.Map<CaseDto>(caseEntity);
            var lawyer = await _lawyerRepository.GetByIdAsync(caseEntity.LawyerId);
            caseDto.LawyerName = lawyer?.Name ?? "Unknown";
            caseDtos.Add(caseDto);
        }
        
        return caseDtos;
    }

    /// <summary>
    /// Retrieves a specific case by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the case.</param>
    /// <returns>The case DTO with lawyer name if found; otherwise, null.</returns>
    public async Task<CaseDto?> GetByIdAsync(int id)
    {
        var caseEntity = await _caseRepository.GetByIdAsync(id);
        if (caseEntity == null) return null;
        
        var caseDto = _mapper.Map<CaseDto>(caseEntity);
        var lawyer = await _lawyerRepository.GetByIdAsync(caseEntity.LawyerId);
        caseDto.LawyerName = lawyer?.Name ?? "Unknown";
        return caseDto;
    }

    /// <summary>
    /// Retrieves all cases associated with a specific lawyer.
    /// </summary>
    /// <param name="lawyerId">The unique identifier of the lawyer.</param>
    /// <returns>A collection of case DTOs for the specified lawyer.</returns>
    public async Task<IEnumerable<CaseDto>> GetByLawyerIdAsync(int lawyerId)
    {
        var cases = await _caseRepository.GetAllAsync();
        var lawyerCases = cases.Where(c => c.LawyerId == lawyerId);
        var caseDtos = new List<CaseDto>();
        
        foreach (var caseEntity in lawyerCases)
        {
            var caseDto = _mapper.Map<CaseDto>(caseEntity);
            var lawyer = await _lawyerRepository.GetByIdAsync(caseEntity.LawyerId);
            caseDto.LawyerName = lawyer?.Name ?? "Unknown";
            caseDtos.Add(caseDto);
        }
        
        return caseDtos;
    }

    /// <summary>
    /// Creates a new case in the database.
    /// </summary>
    /// <param name="createCaseDto">The data transfer object containing case information.</param>
    /// <returns>The created case DTO with generated ID.</returns>
    public async Task<CaseDto> CreateAsync(CreateCaseDto createCaseDto)
    {
        var caseEntity = _mapper.Map<Case>(createCaseDto);
        var createdCase = await _caseRepository.AddAsync(caseEntity);
        return _mapper.Map<CaseDto>(createdCase);
    }

    /// <summary>
    /// Updates an existing case's information.
    /// </summary>
    /// <param name="id">The unique identifier of the case to update.</param>
    /// <param name="updateCaseDto">The updated case information.</param>
    /// <returns>The updated case DTO.</returns>
    /// <exception cref="ArgumentException">Thrown when the case with the specified ID is not found.</exception>
    public async Task<CaseDto> UpdateAsync(int id, UpdateCaseDto updateCaseDto)
    {
        var existingCase = await _caseRepository.GetByIdAsync(id);
        if (existingCase == null)
            throw new ArgumentException($"Case with ID {id} not found.");

        _mapper.Map(updateCaseDto, existingCase);
        await _caseRepository.UpdateAsync(existingCase);
        return _mapper.Map<CaseDto>(existingCase);
    }

    /// <summary>
    /// Deletes a case from the database.
    /// </summary>
    /// <param name="id">The unique identifier of the case to delete.</param>
    public async Task DeleteAsync(int id)
    {
        await _caseRepository.DeleteAsync(id);
    }
}
