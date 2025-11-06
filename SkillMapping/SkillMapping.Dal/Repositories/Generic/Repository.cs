using SkillMapping.Dal;
using SkillMapping.Dal.Entities.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace SkillMapping.Repository.Generic
{
    public class Repository<T> : IDisposable, IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context)
        {
            _dbContext = context;
            _dbSet = _dbContext.Set<T>();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    _dbContext.Dispose();
                }
            }
            disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        ~Repository()
        {
            Dispose();
        }

        public IQueryable<T> DbSetNoTracking
        {
            get
            {
                return _dbSet.AsNoTracking();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await DbSetNoTracking.ToListAsync();
        }
        public Task<IQueryable<T>> GetAllQueryAsync()
        {
            return Task.FromResult(_dbSet.AsQueryable()); 
        }
        public async Task<T> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }
        public async Task<T> GetByIdIntAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).AsNoTracking().ToListAsync();
        }

        public async Task AddAsync(T entity, bool forceSave = true)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await SaveChangeAsync(entity, forceSave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task UpdateAsync(T entity, bool forceSave = true)
        {
            try
            {
                _dbSet.Update(entity);
                await SaveChangeAsync(entity, forceSave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task UpdateRangeAsync(IEnumerable<T> entities, bool forceSave = true)
        {
            try
            {
                _dbSet.UpdateRange(entities);
                if (forceSave)
                {
                    await _dbContext.SaveChangesAsync();

                    foreach (var entity in entities)
                    {
                        _dbContext.Entry(entity).State = EntityState.Detached;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task DeleteRangeAsync(IEnumerable<T> entities, bool forceSave = true)
        {
            _dbContext.Set<T>().RemoveRange(entities);

            if (forceSave)
            {
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(T entity, bool forceSave = true)
        {
            try
            {
                _dbSet.Remove(entity);
                await SaveChangeAsync(entity, forceSave);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected async Task SaveChangeAsync(T entity, bool forceSave)
        {
            if (forceSave)
            {
                await _dbContext.SaveChangesAsync();
                _dbContext.Entry(entity).State = EntityState.Detached;
            }
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        {
            var result = await _dbSet.Where(predicate).CountAsync();
            return result;
        }

        public async Task<IEnumerable<T>> GetWithIncludeAsync(
        Expression<Func<T, bool>> predicate,
        params string[] includeProperties)
        {
            IQueryable<T> query = _dbSet;

            foreach (var includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.ToListAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task InsertManyAsync(List<T> entities)
        {
            try
            {
                await _dbContext.AddRangeAsync(entities);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<PagedResult<T>> GetPagedAsync(
                                                        Expression<Func<T, bool>> filter,
                                                        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
                                                        int pageNumber,
                                                        int pageSize)
        {
            try
            {
                IQueryable<T> query = _dbSet;
                var navigationProperties = _dbContext.Model.FindEntityType(typeof(T))
                    .GetNavigations()
                    .Select(e => e.Name);

                // Include all navigation properties
                foreach (var navigation in navigationProperties)
                {
                    query = query.Include(navigation);
                }

                if (filter != null)
                {
                    query = query.Where(filter);
                }

                int totalItems = await query.CountAsync();

                query = orderBy(query)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize);

                var items = await query.ToListAsync();

                return new PagedResult<T>
                {
                    TotalItems = totalItems,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    Items = items
                };
            }
            catch (Exception ex) {
                throw;
            }
        }

    }
}
