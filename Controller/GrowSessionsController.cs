using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GrowlogsApp.Models;
using GrowlogsApp.Models.DTOs;

namespace GrowlogsApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrowSessionsController : ControllerBase
    {
        private readonly GrowlogsDbContext _context;

        public GrowSessionsController(GrowlogsDbContext context)
        {
            _context = context;
        }

        private string GetUserIdFromToken()
        {
            return User.FindFirst("sub")?.Value ?? "anonymous";
        }

        [HttpPost]
public async Task<IActionResult> CreateGrowSession([FromBody] GrowSessionCreateDto dto)
{
    var userId = GetUserIdFromToken();

    if (!Guid.TryParse(userId, out var parsedUserId))
        return BadRequest("Ungültige UserId im Token.");

    var user = await _context.Users.FindAsync(parsedUserId);
    if (user == null)
        return NotFound("Benutzer nicht gefunden.");

    // Pflanzen laden und validieren
    var plants = new List<Plant>();
    if (dto.PlantIds != null && dto.PlantIds.Any())
    {
        plants = await _context.Plants
            .Where(p => dto.PlantIds.Contains(p.Id) && p.UserId == parsedUserId)
            .ToListAsync();

        if (plants.Count != dto.PlantIds.Count)
            return BadRequest("Einige PlantIds sind ungültig oder gehören nicht dem Benutzer.");
    }

    var session = new GrowSession
    {
        Id = Guid.NewGuid(),
        UserId = parsedUserId,
        User = user,
        Name = dto.Name,
        StartDate = dto.StartDate,
        Status = dto.Status,
        Notes = dto.Notes,
        Plants = plants
    };

    _context.GrowSessions.Add(session);
    await _context.SaveChangesAsync();

    return Ok(new { session.Id });
}


        // 🆕 GET: /api/growSessions/{id}
        [HttpGet("{id}")]
public async Task<IActionResult> GetGrowSessionDetails(Guid id)
{
    var session = await _context.GrowSessions
        .Include(gs => gs.Plants)
        .ThenInclude(p => p.Strain)
        .FirstOrDefaultAsync(gs => gs.Id == id);

    if (session == null)
        return NotFound();

    var dto = new GrowSessionReadDto
    {
        Id = session.Id,
        Name = session.Name,
        StartDate = session.StartDate,
        EndDate = session.EndDate,
        Status = session.Status,
        UserId = session.UserId,
        Notes = session.Notes,
        Plants = session.Plants.Select(p => new PlantSummaryDto
        {
            Id = p.Id,
            Name = p.Name,
            StrainName = p.Strain ?? "Unbekannt"
        }).ToList()
    };

    return Ok(dto);
}

}
}
