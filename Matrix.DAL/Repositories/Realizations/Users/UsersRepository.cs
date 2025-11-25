using Matrix.DAL.Data;
using Matrix.DAL.Repositories.Interfaces.Users;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Realizations.Base;

namespace Matrix.DAL.Repositories.Realizations.Users;

public class UserRepository : RepositoryBase<User>, IUsersRepository
{
    public UserRepository(MatrixDbContext context)
        : base(context) {}
}