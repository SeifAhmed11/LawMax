using System.ComponentModel.DataAnnotations;

namespace Inva.LawMax.Domain.Entities;

public class Lawyer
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
    
    // Navigation Properties
    public virtual ICollection<Case> Cases { get; set; } = new List<Case>();
}
