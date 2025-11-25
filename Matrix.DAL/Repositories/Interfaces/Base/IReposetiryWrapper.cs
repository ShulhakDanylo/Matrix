using Matrix.DAL.Repositories.Interfaces.RefreshTokens;
using Matrix.DAL.Repositories.Interfaces.Users;
using Matrix.DAL.Repositories.Interfaces.TaskRecords;

namespace Matrix.DAL.Repositories.Interfaces.Base;

public interface IRepositoryWrapper
{
    ITaskRecordsRepository TaskRecordsRepository { get; }
    IUsersRepository UsersRepository { get; }
    IRefreshTokenRepository RefreshTokenRepository { get; }
    int SaveChanges();
    Task<int> SaveChangesAsync();
}
