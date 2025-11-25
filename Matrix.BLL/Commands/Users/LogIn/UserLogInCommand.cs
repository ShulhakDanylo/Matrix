using MediatR;
using FluentResults;

using Matrix.BLL.DTOs.Users.LogIn;
using Matrix.BLL.DTOs.Users.Register;
namespace Matrix.BLL.Commands.Users.LogIn;

public record UserLogInCommand(LoginUserRequestDto UserLogInDto)
    : IRequest<Result<AuthResponseDto>>;