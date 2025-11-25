using Matrix.DAL.Data;
using Matrix.DAL.Repositories.Interfaces.TaskRecords;
using Matrix.DAL.Entities;
using Matrix.DAL.Repositories.Realizations.Base;
namespace Matrix.DAL.Repositories.Realizations.TaskRecords;

public class TaskRepository : RepositoryBase<TaskRecord>, ITaskRecordsRepository
{
    public TaskRepository(MatrixDbContext context)
        : base(context) {}
}