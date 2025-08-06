using System;

namespace GrowlogsApp.Models.DTOs
{
    public class PlantReadDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StrainName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
}

}