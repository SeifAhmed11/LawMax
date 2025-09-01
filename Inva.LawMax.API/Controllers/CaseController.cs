using Microsoft.AspNetCore.Mvc;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;

namespace Inva.LawMax.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CaseController : ControllerBase
{
    private readonly ICaseService _caseService;

    public CaseController(ICaseService caseService)
    {
        _caseService = caseService;
    }

    /// <summary>
    /// Retrieves all cases from the system with associated lawyer information.
    /// </summary>
    /// <returns>A collection of all cases with lawyer names.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CaseDto>>> GetAll()
    {
        var cases = await _caseService.GetAllAsync();
        return Ok(cases);
    }

    /// <summary>
    /// Retrieves a specific case by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the case.</param>
    /// <returns>The case if found; otherwise, returns NotFound.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<CaseDto>> GetById(int id)
    {
        var caseEntity = await _caseService.GetByIdAsync(id);
        if (caseEntity == null)
            return NotFound();

        return Ok(caseEntity);
    }

    /// <summary>
    /// Retrieves all cases associated with a specific lawyer.
    /// </summary>
    /// <param name="lawyerId">The unique identifier of the lawyer.</param>
    /// <returns>A collection of cases for the specified lawyer.</returns>
    [HttpGet("lawyer/{lawyerId}")]
    public async Task<ActionResult<IEnumerable<CaseDto>>> GetByLawyerId(int lawyerId)
    {
        var cases = await _caseService.GetByLawyerIdAsync(lawyerId);
        return Ok(cases);
    }

    /// <summary>
    /// Creates a new case in the system.
    /// </summary>
    /// <param name="createCaseDto">The case information to create.</param>
    /// <returns>The created case with generated ID and CreatedAtAction response.</returns>
    [HttpPost]
    public async Task<ActionResult<CaseDto>> Create(CreateCaseDto createCaseDto)
    {
        var createdCase = await _caseService.CreateAsync(createCaseDto);
        return CreatedAtAction(nameof(GetById), new { id = createdCase.Id }, createdCase);
    }

    /// <summary>
    /// Updates an existing case's information.
    /// </summary>
    /// <param name="id">The unique identifier of the case to update.</param>
    /// <param name="updateCaseDto">The updated case information.</param>
    /// <returns>The updated case if successful; otherwise, returns NotFound.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<CaseDto>> Update(int id, UpdateCaseDto updateCaseDto)
    {
        try
        {
            var updatedCase = await _caseService.UpdateAsync(id, updateCaseDto);
            return Ok(updatedCase);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a case from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the case to delete.</param>
    /// <returns>NoContent response if successful.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _caseService.DeleteAsync(id);
        return NoContent();
    }
}
