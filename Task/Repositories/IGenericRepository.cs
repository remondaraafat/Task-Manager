using System.Linq.Expressions;
using Task.Models;
using t = System.Threading.Tasks;
namespace Task.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id);
        IQueryable<T> GetAllPagedAsIQuerable(int pageNumber = 1, int pageSize = 10);
        IQueryable<T> GetWithFilterPagedAsIQuerable(Expression<Func<T, bool>> predicate, int pageNumber = 1, int pageSize = 10);
        t.Task AddAsync(T entity);
        void Update(T entity);
        IQueryable<T> GetAllAsQueryable();
        t.Task DeleteAsync(Expression<Func<T, bool>> predicate);
    }
}
