using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inva.LawMax.Domain.Entities;

public class Hearing
{
    public int Id { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Decision { get; set; } = string.Empty;
    
    // Foreign Key
    public int CaseId { get; set; }
    
    // Navigation Properties
    [ForeignKey(nameof(CaseId))]
    public virtual Case Case { get; set; } = null!;
}
