using MediatR;
using FluentResults;
using Matrix.BLL.DTOs.Tasks;

namespace Matrix.BLL.Queries.Tasks.GetTaskById;

public record GetTaskByIdQuery(long Id)
    : IRequest<Result<TaskResponseDto>>;