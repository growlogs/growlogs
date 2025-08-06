using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using GrowlogsApp.Models;

namespace GrowlogsApp.Helpers
{
    public static class JwtHelper
    {
        private static readonly string SecretKey = "gR0wL0gS_2025_PasswOrdToken_SECURE_X!x@"; // Besser später in Konfig!

        public static string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("user_id", user.Id.ToString()) // 🔐 Datenbank-ID als Claim
            };

            var token = new JwtSecurityToken(
                issuer: "GrowlogsApp",
                audience: "GrowlogsUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(6),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
