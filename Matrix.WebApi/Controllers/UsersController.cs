using Microsoft.AspNetCore.Mvc;
using Matrix.BLL.Commands.Users.Register;
using Matrix.BLL.Commands.Users.LogIn;
using Matrix.BLL.Commands.Users.LogOut;
using Matrix.BLL.DTOs.Users.LogIn;
using Matrix.BLL.DTOs.Users.LogOut;
using Matrix.BLL.DTOs.Users.Register;

namespace Matrix.WebApi.Controllers;

public class UsersController : BaseApiController
{
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponseDto))]
    public async Task<IActionResult> RegisterAsync(UserRegisterRequestDto requestDto)
    {
        return HandleResult(await Mediator.Send(new CreateUserCommand(requestDto)));
    }
    
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AuthResponseDto))]
    public async Task<IActionResult> LoginAsync(LoginUserRequestDto requestDto)
    {
        return HandleResult(await Mediator.Send(new UserLogInCommand(requestDto)));
    }
    
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> LogoutAsync(UserLogOutDto requestDto)
    {
        var result = await Mediator.Send(new UserLogOutCommand(requestDto));
        return Ok(result);
    }
}