using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Task.Data;
using Task.Models;
using t = System.Threading.Tasks;

namespace Task.Repositories
{
    public class GenericRepository<T>:IGenericRepository<T> where T : BaseEntity
    {
        protected readonly TaskContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(TaskContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
            
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }
        public IQueryable<T> GetAllPagedAsIQuerable(int pageNumber = 1, int pageSize = 10)
        {
            return _dbSet.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        }
        public IQueryable<T> GetWithFilterPagedAsIQuerable(Expression<Func<T, bool>> predicate, int pageNumber = 1, int pageSize = 10)
        {
            return _dbSet.Where(predicate).Skip((pageNumber - 1) * pageSize).Take(pageSize); 
        }
        public async t.Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            _context.SaveChanges(); 
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges(); 
        }
        public async t.Task DeleteAsync(Expression<Func<T, bool>> predicate)
        {
            var entity = await _dbSet.FirstOrDefaultAsync(predicate);

            if (entity == null)
                throw new InvalidOperationException("Entity not found.");

            entity.IsDeleted = true;

            _dbSet.Update(entity);
            _context.SaveChanges(); 
        }
        public IQueryable<T> GetAllAsQueryable()
        {
            return _dbSet.AsQueryable();
        }
    }
}
