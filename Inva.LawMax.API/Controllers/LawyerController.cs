using Microsoft.AspNetCore.Mvc;
using Inva.LawMax.Application.DTOs;
using Inva.LawMax.Application.Interfaces;

namespace Inva.LawMax.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LawyerController : ControllerBase
{
    private readonly ILawyerService _lawyerService;

    public LawyerController(ILawyerService lawyerService)
    {
        _lawyerService = lawyerService;
    }

    /// <summary>
    /// Retrieves all lawyers from the system.
    /// </summary>
    /// <returns>A collection of all lawyers.</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LawyerDto>>> GetAll()
    {
        var lawyers = await _lawyerService.GetAllAsync();
        return Ok(lawyers);
    }

    /// <summary>
    /// Retrieves a specific lawyer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer.</param>
    /// <returns>The lawyer if found; otherwise, returns NotFound.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<LawyerDto>> GetById(int id)
    {
        var lawyer = await _lawyerService.GetByIdAsync(id);
        if (lawyer == null)
            return NotFound();

        return Ok(lawyer);
    }

    /// <summary>
    /// Creates a new lawyer in the system.
    /// </summary>
    /// <param name="createLawyerDto">The lawyer information to create.</param>
    /// <returns>The created lawyer with generated ID and CreatedAtAction response.</returns>
    [HttpPost]
    public async Task<ActionResult<LawyerDto>> Create(CreateLawyerDto createLawyerDto)
    {
        var createdLawyer = await _lawyerService.CreateAsync(createLawyerDto);
        return CreatedAtAction(nameof(GetById), new { id = createdLawyer.Id }, createdLawyer);
    }

    /// <summary>
    /// Updates an existing lawyer's information.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer to update.</param>
    /// <param name="updateLawyerDto">The updated lawyer information.</param>
    /// <returns>The updated lawyer if successful; otherwise, returns NotFound.</returns>
    [HttpPut("{id}")]
    public async Task<ActionResult<LawyerDto>> Update(int id, UpdateLawyerDto updateLawyerDto)
    {
        try
        {
            var updatedLawyer = await _lawyerService.UpdateAsync(id, updateLawyerDto);
            return Ok(updatedLawyer);
        }
        catch (ArgumentException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a lawyer from the system.
    /// </summary>
    /// <param name="id">The unique identifier of the lawyer to delete.</param>
    /// <returns>NoContent response if successful.</returns>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await _lawyerService.DeleteAsync(id);
        return NoContent();
    }
}
