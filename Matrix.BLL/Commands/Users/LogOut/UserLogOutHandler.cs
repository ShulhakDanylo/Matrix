using FluentResults;
using MediatR;
using Matrix.BLL.Constants;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Options;
using Matrix.DAL.Repositories.Interfaces.Base;

namespace Matrix.BLL.Commands.Users.LogOut;

public class UserLogOutHandler : IRequestHandler<UserLogOutCommand, Result>
{
    private readonly IRepositoryWrapper _repositoryWrapper;

    public UserLogOutHandler(IRepositoryWrapper repositoryWrapperObj)
    {
        _repositoryWrapper = repositoryWrapperObj;
    }

    public async Task<Result> Handle(UserLogOutCommand request, CancellationToken cancellationToken)
    {
        RefreshToken? token = await _repositoryWrapper.RefreshTokenRepository.GetFirstOrDefaultAsync(
            new QueryOptions<RefreshToken>()
            {
                Filter = token => token.Token == request.UserLogOutDto.RefreshToken,
            });

        if (token == null)
        {
            return Result.Fail(UserConstants.UserLogOutError);
        }

        _repositoryWrapper.RefreshTokenRepository.Delete(token);

        if (await _repositoryWrapper.SaveChangesAsync() <= 0)
        {
            return Result.Fail(UserConstants.UserLogOutError);
        }

        return Result.Ok();
    }
}