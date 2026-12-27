using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EnglishLiveTutor.Application.Features.Identity;
using EnglishLiveTutor.Application.Features.Identity.Abstractions;
using EnglishLiveTutor.Application.Features.Identity.Dtos;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EnglishLiveTutor.Infrastructure.Identity.Security;

public sealed class JwtTokenIssuer : IJwtTokenIssuer
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _clock;

    public JwtTokenIssuer(IOptions<JwtOptions> options, TimeProvider clock)
    {
        _options = options.Value;
        _clock = clock;
    }

    public (string Token, DateTimeOffset ExpiresAt) IssueToken(IdentityPrincipal principal)
    {
        if (string.IsNullOrWhiteSpace(_options.Key) || Encoding.UTF8.GetByteCount(_options.Key) < 32)
            throw new InvalidOperationException("Jwt:Key must be configured with at least 32 UTF-8 bytes.");

        var now = _clock.GetUtcNow();
        var expiryMinutes = _options.ExpiryMinutes > 0 ? _options.ExpiryMinutes : 60;
        var expires = now.AddMinutes(expiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, principal.Id.ToString()),
            new(ClaimTypes.NameIdentifier, principal.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, principal.Email),
            new(ClaimTypes.Name, principal.DisplayName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        claims.AddRange(principal.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(principal.Permissions.Select(permission => new Claim("permission", permission)));

        var jwt = new JwtSecurityToken(
            issuer: string.IsNullOrWhiteSpace(_options.Issuer) ? "EnglishLiveTutor" : _options.Issuer,
            audience: string.IsNullOrWhiteSpace(_options.Audience) ? "EnglishLiveTutor.Client" : _options.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expires.UtcDateTime,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key)),
                SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}
