using Microsoft.AspNetCore.Mvc;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;

namespace Inva.LawMax.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HearingController : ControllerBase
{
    private readonly IHearingService _hearingService;

    public HearingController(IHearingService hearingService)
    {
        _hearingService = hearingService;
    }

    /// <summary>
    /// Retrieves all hearings from the system with associated case information.
    /// </summary>
    /// <returns>A collection of all hearings with case numbers.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HearingDto>>> GetAll()
    {
        var hearings = await _hearingService.GetAllAsync();
        return Ok(hearings);
    }

    /// <summary>
    /// Retrieves a specific hearing by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing.</param>
    /// <returns>The hearing if found; otherwise, returns NotFound.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<HearingDto>> GetById(int id)
    {
        var hearing = await _hearingService.GetByIdAsync(id);
        if (hearing == null)
            return NotFound();

        return Ok(hearing);
    }

    /// <summary>
    /// Retrieves all hearings associated with a specific case.
    /// </summary>
    /// <param name="caseId">The unique identifier of the case.</param>
    /// <returns>A collection of hearings for the specified case.</returns>
    [HttpGet("case/{caseId}")]
    public async Task<ActionResult<IEnumerable<HearingDto>>> GetByCaseId(int caseId)
    {
        var hearings = await _hearingService.GetByCaseIdAsync(caseId);
        return Ok(hearings);
    }

    /// <summary>
    /// Creates a new hearing in the system.
    /// </summary>
    /// <param name="createHearingDto">The hearing information to create.</param>
    /// <returns>The created hearing with generated ID and CreatedAtAction response.</returns>
    [HttpPost]
    public async Task<ActionResult<HearingDto>> Create(CreateHearingDto createHearingDto)
    {
        var createdHearing = await _hearingService.CreateAsync(createHearingDto);
        return CreatedAtAction(nameof(GetById), new { id = createdHearing.Id }, createdHearing);
    }

    /// <summary>
    /// Updates an existing hearing's information.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing to update.</param>
    /// <param name="updateHearingDto">The updated hearing information.</param>
    /// <returns>The updated hearing if successful; otherwise, returns NotFound.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<HearingDto>> Update(int id, UpdateHearingDto updateHearingDto)
    {
        try
        {
            var updatedHearing = await _hearingService.UpdateAsync(id, updateHearingDto);
            return Ok(updatedHearing);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a hearing from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the hearing to delete.</param>
    /// <returns>NoContent response if successful.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _hearingService.DeleteAsync(id);
        return NoContent();
    }
}
