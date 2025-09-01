using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Application.DTOs;

public class HearingDto
{
    public int Id { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Decision { get; set; } = string.Empty;
    
    public int CaseId { get; set; }
    public string CaseNumber { get; set; } = string.Empty;
}

public class CreateHearingDto
{
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Decision { get; set; } = string.Empty;
    
    [Required]
    public int CaseId { get; set; }
}

public class UpdateHearingDto
{
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Decision { get; set; } = string.Empty;
    
    [Required]
    public int CaseId { get; set; }
}
