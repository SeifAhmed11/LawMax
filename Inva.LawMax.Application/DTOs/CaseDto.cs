using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Application.DTOs;

public class CaseDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string Number { get; set; } = string.Empty;
    
    [Required]
    public int Year { get; set; }
    
    [Required]
    [StringLength(100)]
    public string LitigationDegree { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? FinalVerdict { get; set; }
    
    public int LawyerId { get; set; }
    public string LawyerName { get; set; } = string.Empty;
}

public class CreateCaseDto
{
    [Required]
    [StringLength(50)]
    public string Number { get; set; } = string.Empty;
    
    [Required]
    public int Year { get; set; }
    
    [Required]
    [StringLength(100)]
    public string LitigationDegree { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? FinalVerdict { get; set; }
    
    [Required]
    public int LawyerId { get; set; }
}

public class UpdateCaseDto
{
    [Required]
    [StringLength(50)]
    public string Number { get; set; } = string.Empty;
    
    [Required]
    public int Year { get; set; }
    
    [Required]
    [StringLength(100)]
    public string LitigationDegree { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? FinalVerdict { get; set; }
    
    [Required]
    public int LawyerId { get; set; }
}
