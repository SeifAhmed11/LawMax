using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Application.DTOs;

public class LawyerDto
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Position { get; set; } = string.Empty;
    
    [Required]
    [StringLength(20)]
    public string Mobile { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;
}

public class CreateLawyerDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Position { get; set; } = string.Empty;
    
    [Required]
    [StringLength(20)]
    public string Mobile { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;
}

public class UpdateLawyerDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Position { get; set; } = string.Empty;
    
    [Required]
    [StringLength(20)]
    public string Mobile { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;
}
