using Matrix.DAL.Enums;
namespace Matrix.BLL.DTOs.Tasks;

public class UpdateTaskStatusDto
{
    public long Id { get; set; }
    public Status Status { get; set; }
}