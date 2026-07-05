using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bla.TaskManager.Application.Auth;
using Bla.TaskManager.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Bla.TaskManager.Infrastructure.Security;

public sealed class JwtTokenProvider : ITokenProvider
{
    private readonly JwtOptions jwtOptions;

    public JwtTokenProvider(JwtOptions jwtOptions)
    {
        this.jwtOptions = jwtOptions;
    }

    public string CreateToken(UserAccount user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Name, user.Name),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtOptions.Issuer,
            audience: jwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtOptions.ExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}