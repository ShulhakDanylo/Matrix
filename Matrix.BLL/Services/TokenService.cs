using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Matrix.DAL.Entities;
using Matrix.BLL.Interfaces;
using Matrix.DAL.Repositories.Interfaces.Base;

namespace Matrix.BLL.Services;

public class TokenService : ITokenService
{
    private IRepositoryWrapper _repositoryWrapper;
    private IConfiguration _configuration;

    public TokenService(IRepositoryWrapper repositoryWrapper, IConfiguration configuration)
    {
        this._repositoryWrapper = repositoryWrapper;
        this._configuration = configuration;
    }

    public string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
        };

        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"],
            _configuration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public RefreshToken GenerateRefreshToken(User user)
    {
        return new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            UserId = user.Id,
        };
    }

    public async Task RevokeRefreshToken(RefreshToken token)
    {
        token.Revoked = DateTime.UtcNow;
        _repositoryWrapper.RefreshTokenRepository.Update(token);
        await _repositoryWrapper.SaveChangesAsync();
    }
}