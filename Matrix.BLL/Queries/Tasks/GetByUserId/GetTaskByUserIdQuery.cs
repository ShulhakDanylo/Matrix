using MediatR;
using FluentResults;
using Matrix.BLL.DTOs.Tasks;

namespace Matrix.BLL.Queries.Tasks.GetByUserId;

public record GetTaskByUserIdQuery(long UserId) 
    : IRequest<Result<IEnumerable<TaskResponseDto>>>;