
using SkillMapping.Dal.Entities.Paging;
using System.Linq.Expressions;
namespace SkillMapping.Repository.Generic
{
    public interface IRepository<T> where T : class
    {
        public IQueryable<T> DbSetNoTracking { get; }
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<IQueryable<T>> GetAllQueryAsync();
        public Task<T> GetByIdAsync(Guid id);
        public Task<T> GetByIdIntAsync(int id);
        public Task<IEnumerable<T>> GetWithIncludeAsync(
                                  Expression<Func<T, bool>> predicate,
                                  params string[] includeProperties);
        public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        public Task AddAsync(T entity, bool forceSave = true);
        public Task UpdateAsync(T entity, bool forceSave = true);
        public Task DeleteAsync(T entity, bool forceSave = true);
        public Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        public Task InsertManyAsync(List<T> entity);
        public Task UpdateRangeAsync(IEnumerable<T> entities, bool forceSave = true);
        public Task DeleteRangeAsync(IEnumerable<T> entities, bool forceSave = true);
        Task<PagedResult<T>> GetPagedAsync(
                             Expression<Func<T, bool>> filter,
                             Func<IQueryable<T>, IOrderedQueryable<T>> orderBy,
                             int pageNumber,
                             int pageSize
                         );
    }
}
