using FluentResults;
using MediatR;
using Matrix.BLL.DTOs.Tasks;
namespace Matrix.BLL.Commands.TaskRecords.Create;

public record CreateTaskRecordCommand(CreateTaskRequestDto Request)
    : IRequest<Result<TaskResponseDto>>;