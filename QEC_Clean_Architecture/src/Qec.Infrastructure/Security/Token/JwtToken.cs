using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using com.sun.tools.javac.main;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Qec.Application.Common.Interface.Token;
using Qec.Domain.Entities;
using Qec.Infrastructure.Configuration;

namespace Qec.Infrastructure.Security.Token;

public class JwtToken(IOptions<JwtSetting> options) : IJwtToken
{
    //    private readonly IOptions options; another way
    public string GenerateToken(User user)
    {

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("OrganizationId", user.OrganizationId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,user.Email),
            new Claim("role", user.Role.ToString()),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


        var token = new JwtSecurityToken
        (
            issuer: options.Value.Issuer,
            audience: options.Value.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(options.Value.ExpiryMinutes),
            signingCredentials: credentials

        );

        return new JwtSecurityTokenHandler().WriteToken(token);

    }
}