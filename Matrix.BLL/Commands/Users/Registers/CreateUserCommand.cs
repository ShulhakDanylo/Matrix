using MediatR;
using FluentResults;

using Matrix.BLL.DTOs.Users.Register;

namespace Matrix.BLL.Commands.Users.Register;

public record CreateUserCommand(UserRegisterRequestDto RegisterDto)
    : IRequest<Result<AuthResponseDto>>;