using System;

namespace GrowlogsApp.Models.DTOs 
{
    public class PlantSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StrainName { get; set; } = string.Empty;
}


}