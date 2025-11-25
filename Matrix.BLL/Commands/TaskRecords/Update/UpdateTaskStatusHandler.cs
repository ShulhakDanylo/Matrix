using AutoMapper;
using MediatR;
using FluentResults;
using Matrix.BLL.DTOs.Tasks;
using Matrix.BLL.Constants;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Options;

namespace Matrix.BLL.Commands.TaskRecords.Update;

public class UpdateTaskStatusHandler: IRequestHandler<UpdateTaskStatusCommand, Result<TaskResponseDto>>
{
    private readonly IRepositoryWrapper _repositoryWrapper;
    private  readonly IMapper _mapper;

    public UpdateTaskStatusHandler(IRepositoryWrapper repositoryWrapper,  IMapper mapper)
    {
        _repositoryWrapper = repositoryWrapper;
        _mapper = mapper;
    }

    public async Task<Result<TaskResponseDto>> Handle(UpdateTaskStatusCommand request,
        CancellationToken cancellationToken)
    {
        var options = new QueryOptions<TaskRecord>
        {
            Filter = task => task.Id == request.Request.Id
        };

        TaskRecord? record = await _repositoryWrapper.TaskRecordsRepository.GetFirstOrDefaultAsync(options);

        if (record == null)
        {
            return Result.Fail<TaskResponseDto>(TasksConstants.TaskNotFound);
        }
        record.Status = request.Request.Status;
        
        _repositoryWrapper.TaskRecordsRepository.Update(record);

        if (await _repositoryWrapper.SaveChangesAsync() < 1)
        {
            return Result.Fail<TaskResponseDto>(TasksConstants.FailedToUpdateTask);
        }

        var response = _mapper.Map<TaskResponseDto>(record);
        
        return Result.Ok(response);
    }
}