using AutoMapper;
using MediatR;
using FluentResults;
using Matrix.BLL.Constants;
using Matrix.BLL.DTOs.Tasks;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Repositories.Options;

namespace Matrix.BLL.Queries.Tasks.GetTaskById;

public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, Result<TaskResponseDto>>
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;

    public GetTaskByIdHandler(IMapper mapper, IRepositoryWrapper repositoryWrapper)
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
    }

    public async Task<Result<TaskResponseDto>> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        TaskRecord? entity = await _repositoryWrapper.TaskRecordsRepository.GetFirstOrDefaultAsync(
            new QueryOptions<TaskRecord>
            {
                Filter = task => task.Id == request.Id
            });

        if (entity is null)
        {
            return Result.Fail<TaskResponseDto>(TasksConstants.TaskNotFound);
        }
        
        TaskResponseDto response =  _mapper.Map<TaskResponseDto>(entity);
        
        return Result.Ok(response);
    }
}