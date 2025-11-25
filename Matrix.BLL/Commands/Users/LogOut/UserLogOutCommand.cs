using MediatR;
using FluentResults;
using Matrix.BLL.DTOs.Users.LogOut;

namespace Matrix.BLL.Commands.Users.LogOut;

public record UserLogOutCommand(UserLogOutDto UserLogOutDto) : IRequest<Result>;