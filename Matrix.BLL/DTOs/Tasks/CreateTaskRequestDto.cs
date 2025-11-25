namespace Matrix.BLL.DTOs.Tasks;

public class CreateTaskRequestDto
{
    public long UserId { get; set; }
    
    public string Description { get; set; } = string.Empty;

    public required string CoefficientsJson { get; set; }
    
    public required string ConstantsJson { get; set; }
}