using System;

namespace GrowlogsApp.Models.DTOs
{
    public record CreatePlantDto(
    string Name,
    string Strain,
    DateTime GerminationDate,
    Guid? GrowSessionId
);

}