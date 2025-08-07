using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GrowlogsApp.Models;
using GrowlogsApp.Models.DTOs;

namespace GrowlogsApp.Controllers
{

[ApiController]
[Route("api/[controller]")]
public class PlantsController : ControllerBase
{
    private readonly GrowlogsDbContext _db;

    public PlantsController(GrowlogsDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlantDto>>> GetPlants()
    {
        var plants = await _db.Plants
            .Select(p => new PlantDto(p.Id, p.Name, p.Strain, p.GerminationDate, p.GrowSessionId))
            .ToListAsync();

        return Ok(plants);
    }

    [HttpPost]
    public async Task<ActionResult<PlantDto>> CreatePlant(CreatePlantDto dto)
    {
        var plant = new Plant
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Strain = dto.Strain,
            GerminationDate = dto.GerminationDate,
            GrowSessionId = dto.GrowSessionId
        };

        _db.Plants.Add(plant);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPlants), new { id = plant.Id }, new PlantDto(
            plant.Id, plant.Name, plant.Strain, plant.GerminationDate, plant.GrowSessionId));
    }

    [HttpGet("/api/user/{userId}/plants")]
public async Task<ActionResult<IEnumerable<PlantReadDto>>> GetPlantsForUser(Guid userId)
{
    var plants = await _db.Plants
        .Where(p => p.UserId == userId)
        .Select(p => new PlantReadDto
        {
            Id = p.Id,
            Name = p.Name,
            StrainName = p.Strain,
            CreatedAt = p.CreatedAt,
            Notes = p.Notes
        })
        .ToListAsync();

    return Ok(plants);
}

}
}