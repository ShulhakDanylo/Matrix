namespace Matrix.BLL.DTOs.Users.LogIn;

public class LoginUserRequestDto
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}