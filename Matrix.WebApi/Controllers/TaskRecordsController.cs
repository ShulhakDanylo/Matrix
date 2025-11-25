using Microsoft.AspNetCore.Mvc;
using Matrix.BLL.Commands.TaskRecords.Create;
using Matrix.BLL.Commands.TaskRecords.Update;
using Matrix.BLL.DTOs.Tasks;
using Matrix.BLL.Queries.Tasks.GetByUserId;
using Matrix.BLL.Queries.Tasks.GetTaskById;

namespace Matrix.WebApi.Controllers;

public class TaskRecordsController : BaseApiController
{
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskResponseDto))]
    public async Task<IActionResult> CreateAsync(CreateTaskRequestDto requestDto)
    {
        return HandleResult(await Mediator.Send(new CreateTaskRecordCommand(requestDto)));
    }
    
    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskResponseDto))]
    public async Task<IActionResult> GetByIdAsync([FromRoute] long id)
    {
        return HandleResult(await Mediator.Send(new GetTaskByIdQuery(id)));
    }
    
    [HttpGet("get-by-user-id/{id:long}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskResponseDto))]
    public async Task<IActionResult> GetByUserIdAsync([FromRoute] long id)
    {
        return HandleResult(await Mediator.Send(new GetTaskByUserIdQuery(id)));
    }
    
    [HttpPost("update-status")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskResponseDto))]
    public async Task<IActionResult> UpdateTaskStatusAsync(UpdateTaskStatusDto request)
    {
        return HandleResult(await Mediator.Send(new UpdateTaskStatusCommand(request)));
    }
    
}