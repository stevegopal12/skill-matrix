
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;
using System.Linq.Expressions;
namespace SkillMapping.Client.Services.Generic
{
    public interface IService<T> where T : class
    {
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<PagedResult<T>> GetAllPagingAsync(int pageNumber, int pageSize, string? search = null, bool? isDeleted = null);
        public Task<T> GetByIdAsync(Guid id);
        public Task<T> GetByIdIntAsync(int id);
        public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        public Task<BaseResponse> AddAsync(T entity);
        public Task<BaseResponse> UpdateAsync(T entity, Guid id);
        public Task<BaseResponse> UpdateAsync(T entity, int id);
        public Task<BaseResponse> DeleteAsync(Guid id);
        public Task<BaseResponse> DeleteAsync(int id);

        // ==== methods for "Except IsDeleted" ====
        public Task<BaseResponse> RestoreAsync(Guid id);
        Task<IEnumerable<T>> GetAllExceptIsDeletedAsync();
        Task<T> GetByIdExceptIsDeletedAsync(Guid id);
        Task<BaseResponse> DeleteExceptIsDeletedAsync(Guid id);
        Task<PagedResult<T>> GetAllPagingExceptIsDeletedAsync(int pageNumber, int pageSize, string? search = null);
    }

}
