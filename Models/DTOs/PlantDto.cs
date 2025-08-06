using System;

namespace GrowlogsApp.Models.DTOs
{
    public record PlantDto(
    Guid Id,
    string Name,
    string Strain,
    DateTime GerminationDate,
    Guid? GrowSessionId
);

}