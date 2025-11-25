using MediatR;
using AutoMapper;
using FluentResults;
using FluentValidation;
using Matrix.BLL.Constants;
using Matrix.BLL.DTOs.Tasks;
using Matrix.DAL.Entities;
using Matrix.DAL.Enums;
using Matrix.DAL.Repositories.Interfaces.Base;
namespace Matrix.BLL.Commands.TaskRecords.Create;

public class CreateTaskRecordHandler : IRequestHandler<CreateTaskRecordCommand, Result<TaskResponseDto>>
{
    private readonly IMapper _mapper;
    private readonly IRepositoryWrapper _repositoryWrapper;
    private readonly IValidator<CreateTaskRecordCommand> _validator;

    public CreateTaskRecordHandler(
        IMapper mapper,
        IRepositoryWrapper repositoryWrapper,
        IValidator<CreateTaskRecordCommand> validator)
    {
        _mapper = mapper;
        _repositoryWrapper = repositoryWrapper;
        _validator = validator;
    }

    public async Task<Result<TaskResponseDto>> Handle(CreateTaskRecordCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _validator.ValidateAsync(request, cancellationToken);
        if (!result.IsValid)
        {
            return Result.Fail<TaskResponseDto>(result.Errors.First().ErrorMessage);
        }
        
        TaskRecord task = _mapper.Map<TaskRecord>(request.Request);
        task.Status = Status.Queued;
        task.Progress = 0.0;
        
        await _repositoryWrapper.TaskRecordsRepository.CreateAsync(task);

        if (await _repositoryWrapper.SaveChangesAsync() < 1)
        {
            return Result.Fail<TaskResponseDto>(TasksConstants.FailedToCreateTask);
        }
        
        TaskResponseDto taskResponseDto = _mapper.Map<TaskResponseDto>(task);
        
        return Result.Ok(taskResponseDto);
    }
}