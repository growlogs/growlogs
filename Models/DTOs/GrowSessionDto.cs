using System;

namespace GrowlogsApp.Models.DTOs
{
    public class GrowSessionDto
{
    public required string Name { get; set; }
    public DateTime StartDate { get; set; }
    public Guid UserId { get; set; }

    //public Guid StrainId { get; set; } // 💡 Verweis auf Strain
    public string? Notes { get; set; }
}

}