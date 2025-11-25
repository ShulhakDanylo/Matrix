using MediatR;
using AutoMapper;
using FluentResults;
using FluentValidation;
using Matrix.BLL.Interfaces;
using Matrix.BLL.Constants;
using Matrix.BLL.DTOs.Users;
using Matrix.BLL.DTOs.Users.Register;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Options;
using Matrix.DAL.Repositories.Interfaces.Base;
using Microsoft.AspNetCore.Identity;

namespace Matrix.BLL.Commands.Users.Register;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<AuthResponseDto>>
{
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly ITokenService _tokenService;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateUserHandler(
        IMapper mapperObj,
        IRepositoryWrapper repositoryWrapperObj,
        ITokenService tokenServiceObj,
        IValidator<CreateUserCommand> validatorObj,
        IPasswordHasher<User> passwordHasherObj)
    {
        _mapper = mapperObj;
        _repositoryWrapper = repositoryWrapperObj;
        _tokenService = tokenServiceObj;
        _validator = validatorObj;
        _passwordHasher = passwordHasherObj;
    }

    public async Task<Result<AuthResponseDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            User? existingUser = await _repositoryWrapper.UsersRepository.GetFirstOrDefaultAsync(new QueryOptions<User>
            {
                Filter = user => user.Email == request.RegisterDto.Email,
            });

            if (existingUser != null)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.UserCreationError);
            }

            User user = _mapper.Map<User>(request.RegisterDto);
            user.PasswordHash = _passwordHasher.HashPassword(user, request.RegisterDto.Password);
            await _repositoryWrapper.UsersRepository.CreateAsync(user);

            if (await _repositoryWrapper.SaveChangesAsync() <= 0)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.SaveDatabaseError);
            }

            RefreshToken refreshToken = _tokenService.GenerateRefreshToken(user);
            await _repositoryWrapper.RefreshTokenRepository.CreateAsync(refreshToken);

            if (await _repositoryWrapper.SaveChangesAsync() <= 0)
            {
                return Result.Fail<AuthResponseDto>(UserConstants.UserCreationError);
            }

            UserResponseDto userResponseDto = _mapper.Map<UserResponseDto>(user);

            AuthResponseDto authResponseDto = new AuthResponseDto()
            {
                AccessToken = _tokenService.GenerateJwtToken(user),
                RefreshToken = refreshToken.Token,
                ExpiresAt = refreshToken.ExpiresAt,
                UserResponseDto = userResponseDto,
            };

            return Result.Ok(authResponseDto);
        }
        catch
        {
            return Result.Fail<AuthResponseDto>("huyna");
        }
    }
}