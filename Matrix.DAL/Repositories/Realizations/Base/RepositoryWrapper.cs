using Matrix.DAL.Data;
using Matrix.DAL.Repositories.Interfaces.Users;
using Matrix.DAL.Repositories.Interfaces.TaskRecords;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Repositories.Realizations.TaskRecords;
using Matrix.DAL.Repositories.Realizations.Users;
using Matrix.DAL.Repositories.Realizations.RefreshTokens;
using Matrix.DAL.Repositories.Interfaces.RefreshTokens;

namespace Matrix.DAL.Repositories.Realizations.Base;

public class RepositoryWrapper : IRepositoryWrapper
{
    private readonly MatrixDbContext _context;

    private ITaskRecordsRepository? _taskRecordsRepository;
    private IUsersRepository? _usersRepository;
    private IRefreshTokenRepository? _refreshTokenRepository;
    
    public IUsersRepository UsersRepository => _usersRepository
        ??= new UserRepository(_context);
    
    public ITaskRecordsRepository TaskRecordsRepository => _taskRecordsRepository
        ??= new TaskRepository(_context);
    
    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository
        ??= new RefreshTokenRepository(_context);
    
    public RepositoryWrapper(MatrixDbContext context)
    {
        _context = context;
    }
    
    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}