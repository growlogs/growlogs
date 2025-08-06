using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GrowlogsApp.Models
{

public class Plant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;// z. B. „Diablo #1“
    public string Strain { get; set; } = string.Empty;// z. B. „Diablo’s Delight XL Auto“
    public DateTime GerminationDate { get; set; }

    public Guid? GrowSessionId { get; set; }
    public GrowSession? GrowSession { get; set; }
    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Notes { get; set; } = string.Empty;


    [ForeignKey("UserId")]
    public virtual User User { get; set; } = default!;

}

}