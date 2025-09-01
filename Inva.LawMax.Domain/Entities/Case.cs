using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inva.LawMax.Domain.Entities;

public class Case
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
    
    // Foreign Key
    public int LawyerId { get; set; }
    
    // Navigation Properties
    [ForeignKey(nameof(LawyerId))]
    public virtual Lawyer Lawyer { get; set; } = null!;
    public virtual ICollection<Hearing> Hearings { get; set; } = new List<Hearing>();
}
