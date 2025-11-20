using System.Linq.Expressions;
using Task.Dtos;
using Task.Models;
using Task.Repositories;
using t=System.Threading.Tasks;
namespace Task.Services
{
    public class TaskItemService:ITaskItemService
    {
        private readonly ITaskItemRepository _repository;

        public TaskItemService(ITaskItemRepository repository)
        {
            _repository = repository;
        }

        public async t.Task<TaskItemReadDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            // Projection to DTO
            return new TaskItemReadDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                IsCompleted = entity.IsCompleted,
                CreatedAt = entity.CreatedAt
            };
        }

        public IQueryable<TaskItemReadDto> GetAllPaged(int pageNumber = 1, int pageSize = 10)
        {
            return _repository.GetAllPagedAsIQuerable(pageNumber, pageSize)
                .Select(e => new TaskItemReadDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    Description = e.Description,
                    IsCompleted = e.IsCompleted,
                    CreatedAt = e.CreatedAt
                });
        }

        public async t.Task AddAsync(TaskItemCreateDto dto)
        {
            var entity = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted
            };
            await _repository.AddAsync(entity);
        }

        public void Update(int id, TaskItemCreateDto dto)
        {
            var entity = _repository.GetByIdAsync(id).Result;
            if (entity == null)
                throw new InvalidOperationException("Entity not found.");

            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.IsCompleted = dto.IsCompleted;

            _repository.Update(entity);
        }

        public async t.Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(t => t.Id == id);
        }
    }
}
