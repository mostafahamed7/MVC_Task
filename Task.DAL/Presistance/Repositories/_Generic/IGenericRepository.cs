using DMS.DAL.Entities;
using TaskType = System.Threading.Tasks.Task;

namespace DMS.DAL.Presistance.Repositories._Generic
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : ModelBase<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool withNoTracking = false);
        Task<TEntity?> GetByIdAsync(TKey id);
        TaskType AddAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }
}
