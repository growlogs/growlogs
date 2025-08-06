using System;

namespace GrowlogsApp.Models.DTOs
{
    public class GrowSessionCreateDto
{
    public required string Name { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Aktiv";
    public required Guid UserId { get; set; }

    public List<Guid>? PlantIds { get; set; }

    public string? Notes { get; set; }
}

}