using AutoMapper;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;

namespace Inva.LawMax.Application.Services;

public class LawyerService : ILawyerService
{
    private readonly IGenericRepository<Lawyer> _lawyerRepository;
    private readonly IMapper _mapper;

    public LawyerService(IGenericRepository<Lawyer> lawyerRepository, IMapper mapper)
    {
        _lawyerRepository = lawyerRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all lawyers from the database.
    /// </summary>
    /// <returns>A collection of lawyer DTOs.</returns>
    public async Task<IEnumerable<LawyerDto>> GetAllAsync()
    {
        var lawyers = await _lawyerRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<LawyerDto>>(lawyers);
    }

    /// <summary>
    /// Retrieves a specific lawyer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer.</param>
    /// <returns>The lawyer DTO if found; otherwise, null.</returns>
    public async Task<LawyerDto?> GetByIdAsync(int id)
    {
        var lawyer = await _lawyerRepository.GetByIdAsync(id);
        return _mapper.Map<LawyerDto>(lawyer);
    }

    /// <summary>
    /// Creates a new lawyer in the database.
    /// </summary>
    /// <param name="createLawyerDto">The data transfer object containing lawyer information.</param>
    /// <returns>The created lawyer DTO with generated ID.</returns>
    public async Task<LawyerDto> CreateAsync(CreateLawyerDto createLawyerDto)
    {
        var lawyer = _mapper.Map<Lawyer>(createLawyerDto);
        var createdLawyer = await _lawyerRepository.AddAsync(lawyer);
        return _mapper.Map<LawyerDto>(createdLawyer);
    }

    /// <summary>
    /// Updates an existing lawyer's information.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer to update.</param>
    /// <param name="updateLawyerDto">The updated lawyer information.</param>
    /// <returns>The updated lawyer DTO.</returns>
    /// <exception cref="ArgumentException">Thrown when the lawyer with the specified ID is not found.</exception>
    public async Task<LawyerDto> UpdateAsync(int id, UpdateLawyerDto updateLawyerDto)
    {
        var existingLawyer = await _lawyerRepository.GetByIdAsync(id);
        if (existingLawyer == null)
            throw new ArgumentException($"Lawyer with ID {id} not found.");

        _mapper.Map(updateLawyerDto, existingLawyer);
        await _lawyerRepository.UpdateAsync(existingLawyer);
        return _mapper.Map<LawyerDto>(existingLawyer);
    }

    /// <summary>
    /// Deletes a lawyer from the database.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer to delete.</param>
    public async Task DeleteAsync(int id)
    {
        await _lawyerRepository.DeleteAsync(id);
    }
}
