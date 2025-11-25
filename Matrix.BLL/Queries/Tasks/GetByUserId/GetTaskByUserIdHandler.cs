using AutoMapper;
using FluentResults;
using MediatR;
using Matrix.BLL.DTOs.Tasks;
using Matrix.BLL.Constants;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Repositories.Options;namespace Matrix.BLL.Queries.Tasks.GetByUserId;
public class GetTaskByUserIdHandler : IRequestHandler<GetTaskByUserIdQuery, Result<IEnumerable<TaskResponseDto>>>
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public GetTaskByUserIdHandler(IMapper mapper, IRepositoryWrapper repositoryWrapper)
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }

    public async Task<Result<IEnumerable<TaskResponseDto>>> Handle(GetTaskByUserIdQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _repositoryWrapper.TaskRecordsRepository.GetAllAsync(
            new QueryOptions<TaskRecord>
            {
                Filter = task => task.UserId == request.UserId
            });
        
        if (!tasks.Any())
        {
            return Result.Fail<IEnumerable<TaskResponseDto>>(TasksConstants.TaskNotFound);
        }

        var response = _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        
        return Result.Ok(response);
    }
}
