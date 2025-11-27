using DMS.DAL.Entities;
using DMS.DAL.Presistance.Data;
using DMS.DAL.Presistance.Repositories._Generic;
using System.Collections.Concurrent;

namespace Task.DAL.Presistance.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ConcurrentDictionary<string, object> _repository;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : ModelBase<TKey>
            => (IGenericRepository<TEntity, TKey>)_repository.GetOrAdd(typeof(TEntity).Name, _ => new GenericRepository<TEntity, TKey>(_dbContext));

        public async Task<int> SaveChangesAsync() => await _dbContext.SaveChangesAsync();
    }
}
