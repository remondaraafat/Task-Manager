using Task.Data;
using Task.Models;

namespace Task.Repositories
{
    public class TaskItemRepository : GenericRepository<TaskItem>, ITaskItemRepository
    {
        public TaskItemRepository(TaskContext context) : base(context)
        {
        }
    }
}
