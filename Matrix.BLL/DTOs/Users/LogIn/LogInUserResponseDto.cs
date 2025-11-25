namespace Matrix.BLL.DTOs.Users.LogIn;

public class LoginUserResponseDto
{
    public long Id { get; set; }
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}