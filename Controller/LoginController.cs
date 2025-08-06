using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Security.Claims;
using GrowlogsApp.Models; // Namespace deiner LoginRequest.cs

namespace Growlogs.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] LoginRequest request)
        {
            // Dummy-Benutzerprüfung
            if (request.Username == "admin" && request.Password == "219eJ1811!")
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, request.Username),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("gR0wL0gS_2025_PasswOrdToken_SECURE_X!x@"));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: "Growlogs",
                    audience: "GrowlogsClient",
                    claims: claims,
                    expires: DateTime.Now.AddHours(1),
                    signingCredentials: creds);

                var jwt = new JwtSecurityTokenHandler().WriteToken(token);
                return Ok(new { token = jwt });
            }

            return Unauthorized(new { error = "Benutzername oder Passwort falsch." });
        }
    }
}
