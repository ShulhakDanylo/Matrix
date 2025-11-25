using AutoMapper;
using Matrix.BLL.DTOs.Tasks;
using Matrix.DAL.Entities;
namespace Matrix.BLL.Mappers;

public class TaskRecordsProfile : Profile
{
    public TaskRecordsProfile()
    {
        CreateMap<CreateTaskRequestDto, TaskRecord>();
        CreateMap<TaskRecord, TaskResponseDto>();
    }
}