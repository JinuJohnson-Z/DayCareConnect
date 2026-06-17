using DayCareConnect.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DayCareConnect.API.Helpers
{
    public static class JwtHelper
    {
        public static string GenerateToken(
            User user,
            IConfiguration configuration)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier,
                user.UserId.ToString()),
            new Claim(ClaimTypes.Email,
                user.Email),
            new Claim(ClaimTypes.Role,
                user.Role)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    configuration["Jwt:Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(12),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}

