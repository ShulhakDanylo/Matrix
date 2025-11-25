using MediatR;
using FluentResults;
using Matrix.BLL.DTOs.Tasks;
namespace Matrix.BLL.Commands.TaskRecords.Update;

public record UpdateTaskStatusCommand(UpdateTaskStatusDto Request)
    : IRequest<Result<TaskResponseDto>>;