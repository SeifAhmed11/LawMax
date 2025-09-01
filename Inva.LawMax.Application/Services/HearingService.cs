using AutoMapper;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;

namespace Inva.LawMax.Application.Services;

public class HearingService : IHearingService
{
    private readonly IGenericRepository<Hearing> _hearingRepository;
    private readonly IGenericRepository<Case> _caseRepository;
    private readonly IMapper _mapper;

    public HearingService(IGenericRepository<Hearing> hearingRepository, IGenericRepository<Case> caseRepository, IMapper mapper)
    {
        _hearingRepository = hearingRepository;
        _caseRepository = caseRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all hearings from the database with associated case information.
    /// </summary>
    /// <returns>A collection of hearing DTOs with case numbers populated.</returns>
    public async Task<IEnumerable<HearingDto>> GetAllAsync()
    {
        var hearings = await _hearingRepository.GetAllAsync();
        var hearingDtos = new List<HearingDto>();
        
        foreach (var hearing in hearings)
        {
            var hearingDto = _mapper.Map<HearingDto>(hearing);
            var caseEntity = await _caseRepository.GetByIdAsync(hearing.CaseId);
            hearingDto.CaseNumber = caseEntity?.Number ?? "Unknown";
            hearingDtos.Add(hearingDto);
        }
        
        return hearingDtos;
    }

    /// <summary>
    /// Retrieves a specific hearing by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing.</param>
    /// <returns>The hearing DTO with case number if found; otherwise, null.</returns>
    public async Task<HearingDto?> GetByIdAsync(int id)
    {
        var hearing = await _hearingRepository.GetByIdAsync(id);
        if (hearing == null) return null;
        
        var hearingDto = _mapper.Map<HearingDto>(hearing);
        var caseEntity = await _caseRepository.GetByIdAsync(hearing.CaseId);
        hearingDto.CaseNumber = caseEntity?.Number ?? "Unknown";
        return hearingDto;
    }

    /// <summary>
    /// Retrieves all hearings associated with a specific case.
    /// </summary>
    /// <param name="caseId">The unique identifier of the case.</param>
    /// <returns>A collection of hearing DTOs for the specified case.</returns>
    public async Task<IEnumerable<HearingDto>> GetByCaseIdAsync(int caseId)
    {
        var hearings = await _hearingRepository.GetAllAsync();
        var caseHearings = hearings.Where(h => h.CaseId == caseId);
        var hearingDtos = new List<HearingDto>();
        
        foreach (var hearing in caseHearings)
        {
            var hearingDto = _mapper.Map<HearingDto>(hearing);
            var caseEntity = await _caseRepository.GetByIdAsync(hearing.CaseId);
            hearingDto.CaseNumber = caseEntity?.Number ?? "Unknown";
            hearingDtos.Add(hearingDto);
        }
        
        return hearingDtos;
    }

    /// <summary>
    /// Creates a new hearing in the database.
    /// </summary>
    /// <param name="createHearingDto">The data transfer object containing hearing information.</param>
    /// <returns>The created hearing DTO with generated ID.</returns>
    public async Task<HearingDto> CreateAsync(CreateHearingDto createHearingDto)
    {
        var hearing = _mapper.Map<Hearing>(createHearingDto);
        var createdHearing = await _hearingRepository.AddAsync(hearing);
        return _mapper.Map<HearingDto>(createdHearing);
    }

    /// <summary>
    /// Updates an existing hearing's information.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing to update.</param>
    /// <param name="updateHearingDto">The updated hearing information.</param>
    /// <returns>The updated hearing DTO.</returns>
    /// <exception cref="ArgumentException">Thrown when the hearing with the specified ID is not found.</exception>
    public async Task<HearingDto> UpdateAsync(int id, UpdateHearingDto updateHearingDto)
    {
        var existingHearing = await _hearingRepository.GetByIdAsync(id);
        if (existingHearing == null)
            throw new ArgumentException($"Hearing with ID {id} not found.");

        _mapper.Map(updateHearingDto, existingHearing);
        await _hearingRepository.UpdateAsync(existingHearing);
        return _mapper.Map<HearingDto>(existingHearing);
    }

    /// <summary>
    /// Deletes a hearing from the database.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing to delete.</param>
    public async Task DeleteAsync(int id)
    {
        await _hearingRepository.DeleteAsync(id);
    }
}
