using Matrix.DAL.Enums;
namespace Matrix.BLL.DTOs.Tasks;

public class TaskResponseDto
{
    public long Id { get; set; }

    public Status Status { get; set; }

    public double Progress { get; set; }

    public string Description { get; set; } = string.Empty;
    
    public string CoefficientsJson { get; set; } = string.Empty; 
    
    public string ConstantsJson { get; set; } = string.Empty;
    
    public string? ResultJson { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public long UserId { get; set; }
    
    public string? PortName { get; set; }
}