using AutoMapper;
using MediatR;
using FluentResults;
using Matrix.BLL.Constants;
using Matrix.BLL.Interfaces;
using Matrix.BLL.DTOs.Users;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Options;
using Matrix.DAL.Repositories.Interfaces.Base;
using Microsoft.AspNetCore.Identity;
using Matrix.BLL.DTOs.Users.Register;

namespace Matrix.BLL.Commands.Users.LogIn;

public class UserLogInHandler : IRequestHandler<UserLogInCommand, Result<AuthResponseDto>>
{
    private readonly IMapper _mapper;
    private readonly ITokenService _tokenService;
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserLogInHandler(
        IMapper mapperObj,
        ITokenService tokenServiceObj,
        IRepositoryWrapper repositoryWrapperObj,
        IPasswordHasher<User> passwordHasherObj)
    {
        _mapper = mapperObj;
        _tokenService = tokenServiceObj;
        _repositoryWrapper = repositoryWrapperObj;
        _passwordHasher = passwordHasherObj;
    }

    public async Task<Result<AuthResponseDto>> Handle(UserLogInCommand request, CancellationToken cancellationToken)
    {
        try
        {
            User? user = await _repositoryWrapper.UsersRepository.GetFirstOrDefaultAsync(new QueryOptions<User>()
            {
                Filter = user => user.Email == request.UserLogInDto.Email,
            });

            if (user == null)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.UserLogInError);
            }

            var verificationResult =
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.UserLogInDto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.UserLogInError);
            }
            
            RefreshToken refreshToken = _tokenService.GenerateRefreshToken(user);
            await _repositoryWrapper.RefreshTokenRepository.CreateAsync(refreshToken);

            if (await _repositoryWrapper.SaveChangesAsync() <= 0)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.UserCreationError);
            }

            var accessToken = _tokenService.GenerateJwtToken(user);
            UserResponseDto userResponseDto = _mapper.Map<UserResponseDto>(user);

            var responseDto = new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                ExpiresAt = refreshToken.ExpiresAt,
                UserResponseDto = userResponseDto,
            };

            return Result.Ok(responseDto);
        }
        catch
        {
            return Result.Fail<AuthResponseDto>(UserConstants.UserLogInError);
        }
    }
}