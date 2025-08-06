using GrowlogsApp.Models;
using GrowlogsApp.Helpers;
using GrowlogsApp.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Dienste hinzufügen
builder.Services.AddControllers();
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.WriteIndented = true; // Optional: für schönere Ausgabe
});

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"] ?? "gR0wL0gS_2025_PasswOrdToken_SECURE_X!x@";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "GrowlogsApp",
            ValidAudience = "GrowlogsUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminOnly", policy =>
            policy.RequireRole("Admin"));
    });


builder.Services.AddDbContext<GrowlogsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5042") // 🧭 Frontend-URL
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// 🚀 Middleware konfigurieren
app.UseStaticFiles();
app.UseStatusCodePagesWithRedirects("/404.html");
app.UseAuthentication();
app.UseAuthorization();
app.UseCors("AllowFrontend");

// 🌿 Controller-Endpunkte registrieren
app.MapControllers();

// 📦 Login-API direkt via Minimal-API
app.MapPost("/login", async (LoginRequest req, GrowlogsDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
    if (user == null) return Results.Unauthorized();

    bool isValid = PasswordHelper.VerifyPassword(req.Password, user.PasswordHash);
    if (!isValid) return Results.Unauthorized();

    var token = JwtHelper.GenerateToken(user);

    return Results.Ok(new
    {
        token,
        user.Username,
        user.Role,
    });
});

app.MapPost("/register", async (HttpContext ctx, GrowlogsDbContext db) =>
{
  var request = await ctx.Request.ReadFromJsonAsync<RegisterRequest>();
  if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    return Results.BadRequest("Ungültige Eingabe");

  var exists = await db.Users.AnyAsync(u => u.Username == request.Username);
  if (exists)
    return Results.Conflict("Benutzername bereits vergeben");

    var passwordHash = PasswordHelper.HashPassword(request.Password);
  var user = new User
  {
    Username = request.Username,
    Email = request.Email,
    PasswordHash = passwordHash,
    Role = request.Role ?? "User"
  };

  db.Users.Add(user);
  await db.SaveChangesAsync();

  return Results.Ok(new { Message = "Registrierung erfolgreich" });
});


// 👥 Benutzer abrufen (Admin-only)
app.MapGet("/users", [Authorize] async (HttpContext http, GrowlogsDbContext db) =>
{
    if (!http.User.IsInRole("Admin")) return Results.Forbid();
    var users = await db.Users.ToListAsync();
    return Results.Ok(users);
});

// 🔁 Benutzer sperren / entsperren
app.MapPut("/users/{id}/ban", [Authorize] async (HttpContext http, Guid id, GrowlogsDbContext db) =>
{
    if (!http.User.IsInRole("Admin")) return Results.Forbid();
    var user = await db.Users.FindAsync(id);
    if (user == null) return Results.NotFound();

    user.IsBanned = !user.IsBanned;
    await db.SaveChangesAsync();
    return Results.Ok(user);
});


// Rolle umschalten (Admin : User)
app.MapPatch("/users/{id}/role", async (Guid id, GrowlogsDbContext db, HttpContext ctx) =>
{
    var req = await ctx.Request.ReadFromJsonAsync<RoleChangeRequest>();
    if (req is null || string.IsNullOrWhiteSpace(req.Role))
        return Results.BadRequest("Ungültige Rolle");

    var user = await db.Users.FindAsync(id);
    if (user is null) return Results.NotFound();

    user.Role = req.Role;
    await db.SaveChangesAsync();

    return Results.Ok(new { Message = "Rolle geändert", Role = user.Role });
})
.RequireAuthorization("AdminOnly");


app.MapPost("/strains", [Authorize] async (HttpContext http, Strain strain, GrowlogsDbContext db) =>
{
    if (!http.User.IsInRole("Admin")) return Results.Forbid();

    bool exists = await db.Strains.AnyAsync(s =>
        s.Name.ToLower() == strain.Name.ToLower());

    if (exists)
    {
        return Results.Conflict(new { Message = $"Sorte '{strain.Name}' existiert bereits." });
    }

    var userId = http.User.FindFirst("user_id")?.Value;

    Console.WriteLine("🔐 Claims:");
foreach (var claim in http.User.Claims)
{
    Console.WriteLine($" - {claim.Type}: {claim.Value}");
}

    if (!Guid.TryParse(userId, out var parsedUserId))
        return Results.BadRequest("Ungültige UserId im Token");

    strain.CreatedByUserId = parsedUserId;
    strain.Id = Guid.NewGuid();

    db.Strains.Add(strain);
    await db.SaveChangesAsync();

    return Results.Created($"/strains/{strain.Id}", strain);
});



// 📖 Alle Sorten anzeigen
app.MapGet("/strains", async (GrowlogsDbContext db) =>
{
    var strains = await db.Strains.ToListAsync();
    return Results.Ok(strains);
});

app.MapGet("/strains/mine", [Authorize] async (HttpContext http, GrowlogsDbContext db) =>
{
    var userId = http.User.FindFirst("user_id")?.Value;

    if (userId is null) return Results.BadRequest();

    var strains = await db.Strains
        .Where(s => s.CreatedByUserId == Guid.Parse(userId))
        .ToListAsync();

    return Results.Ok(strains);
});

app.MapPost("/strains/filter", [Authorize] async (
    HttpContext http,
    FilterPayload filters,
    GrowlogsDbContext db) =>
{
    var query = db.Strains.AsQueryable();

    foreach (var flavor in filters.Flavors)
    Console.WriteLine($"→ Flavor: {flavor}");


    if (filters.MinTHC is not null)
        query = query.Where(s => s.THC >= filters.MinTHC);

    if (filters.Flavors is not null && filters.Flavors.Any()) {
    foreach (var flavor in filters.Flavors)
    {
        var pattern = $"%{flavor}%";
        query = query.Where(s =>
            !string.IsNullOrEmpty(s.FlavorsRaw) &&
            EF.Functions.ILike(s.FlavorsRaw!, pattern)
        );
    }
}

    if (filters.OnlyMine == true)
    {
        var userId = http.User.FindFirst("user_id")?.Value;
        if (Guid.TryParse(userId, out var parsedUserId))
            query = query.Where(s => s.CreatedByUserId == parsedUserId);
    }

    // Weitere Filterbedingungen...

    Console.WriteLine($"📦 Finaler Query-Typ: {query.GetType()}");

    var results = await query.ToListAsync();
return Results.Ok(results);

});



// ✏️ Sorte bearbeiten
app.MapPut("/strains/{id}", [Authorize] async (HttpContext http, Guid id, JsonElement data, GrowlogsDbContext db) =>
{
    if (!http.User.IsInRole("Admin")) return Results.Forbid();
    var strain = await db.Strains.FindAsync(id);
    if (strain == null) return Results.NotFound();

    if (data.TryGetProperty("name", out var nameProp)) {
        var name = nameProp.GetString();
        if (!string.IsNullOrWhiteSpace(name)) strain.Name = name;
    }

    if (data.TryGetProperty("floweringTimeDays", out var flowProp) && flowProp.ValueKind == JsonValueKind.Number) {
        var value = flowProp.GetInt32();
        if (value >= 20 && value <= 120) strain.FloweringTimeDays = value;
    }

    if (data.TryGetProperty("notes", out var noteProp)) {
        var note = noteProp.GetString();
        if (!string.IsNullOrWhiteSpace(note)) strain.Notes = note;
    }

    await db.SaveChangesAsync();
    return Results.Ok(strain);
});

// 🗑️ Sorte löschen
app.MapDelete("/strains/{id}", [Authorize] async (HttpContext http, Guid id, GrowlogsDbContext db) =>
{
    if (!http.User.IsInRole("Admin")) return Results.Forbid();
    var strain = await db.Strains.FindAsync(id);
    if (strain == null) return Results.NotFound();

    db.Strains.Remove(strain);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// 🔍 Strain-Suche mit Autocomplete
app.MapGet("/strains/search", async (string q, GrowlogsDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(q)) return Results.BadRequest("Query parameter 'q' is required.");

    var matches = await db.Strains
        .Where(s => EF.Functions.ILike(s.Name, $"%{q}%"))
        .OrderBy(s => s.Name)
        .Select(s => new { s.Id, s.Name })
        .Take(10)
        .ToListAsync();

    return Results.Ok(matches);
});


// Grow Section

app.MapGet("/grows/userid/{id}", async (Guid id, GrowlogsDbContext db) =>
{
    var allGrows = await db.GrowSessions.ToListAsync();

    var grows = allGrows.Where(g => g.UserId == id).ToList();

    return Results.Ok(grows);
});

app.MapPost("/api/grows", async (GrowSessionDto dto, GrowlogsDbContext db) =>
{
    // Hole den Benutzer aus der Datenbank
    var user = await db.Users.FindAsync(dto.UserId);
    if (user == null)
        return Results.NotFound("Benutzer nicht gefunden.");

    // Erstelle neuen Grow
    var grow = new GrowSession
    {
    Id = Guid.NewGuid(),
    UserId = dto.UserId,
    User = user, // ✅ required-Feld gesetzt
    Name = dto.Name,
    StartDate = dto.StartDate.ToUniversalTime(),
    Status = "Aktiv",
    Notes = dto.Notes
};

    db.GrowSessions.Add(grow);
    await db.SaveChangesAsync();

    return Results.Created($"/grows/{grow.Id}", grow);
});

app.MapDelete("/api/growSessions/{id}", async (Guid id, GrowlogsDbContext db) =>
{
    var grow = await db.GrowSessions.FindAsync(id);
    if (grow is null)
        return Results.NotFound();

    db.GrowSessions.Remove(grow);
    await db.SaveChangesAsync();

    return Results.NoContent(); // Oder: Results.Ok(grow)
});


// 🔚 Starten!
app.Run();