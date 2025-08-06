using System;

namespace GrowlogsApp.Models.DTOs
{
    public class GrowSessionReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Aktiv";
    public Guid UserId { get; set; }

    public List<PlantSummaryDto>? Plants { get; set; }

    public string? Notes { get; set; }
}


}