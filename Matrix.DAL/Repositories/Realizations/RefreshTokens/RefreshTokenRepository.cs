using Matrix.DAL.Data;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Realizations.Base;
using Matrix.DAL.Repositories.Interfaces.RefreshTokens;

namespace Matrix.DAL.Repositories.Realizations.RefreshTokens;

public class RefreshTokenRepository : RepositoryBase<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(MatrixDbContext context)
        : base(context)
    {
    }
}