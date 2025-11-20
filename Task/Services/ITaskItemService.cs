using System.Linq.Expressions;
using Task.Dtos;
using Task.Models;
using Task.Repositories;
using t=System.Threading.Tasks;
namespace Task.Services
{
    public interface ITaskItemService
    {
        t.Task<TaskItemReadDto?> GetByIdAsync(int id);
        IQueryable<TaskItemReadDto> GetAllPaged(int pageNumber = 1, int pageSize = 10);
        t.Task AddAsync(TaskItemCreateDto dto);
        void Update(int id, TaskItemCreateDto dto);
        t.Task DeleteAsync(int id);
    }
}
