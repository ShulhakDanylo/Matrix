using Matrix.DAL.Entities;
namespace Matrix.BLL.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user);

    RefreshToken GenerateRefreshToken(User user);

    Task RevokeRefreshToken(RefreshToken token);
}