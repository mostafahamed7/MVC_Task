using DMS.DAL.Entities;
using DMS.DAL.Presistance.Data;
using Microsoft.EntityFrameworkCore;
using TaskType = System.Threading.Tasks.Task;



namespace DMS.DAL.Presistance.Repositories._Generic
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : ModelBase<TKey>
    {
        private readonly ApplicationDbContext _dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withNoTracking = false)
        {
            if(withNoTracking)
                return await _dbContext.Set<TEntity>().ToListAsync();
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public Task<TEntity?> GetByIdAsync(TKey id) => _dbContext.Set<TEntity>().FindAsync(id).AsTask();

        public async TaskType AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);

        public void Delete(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);
    }
}
