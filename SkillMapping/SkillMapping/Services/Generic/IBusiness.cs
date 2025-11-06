using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Services.Generic
{
    public interface IBusiness<TEntity, TDTO> where TEntity : class where TDTO : class
    {
        Task<BaseResponse> GetAllAsync();
        Task<BaseResponse> GetByIdAsync(Guid id);
        Task<BaseResponse> CreateAsync(TDTO dto);
        Task<BaseResponse> UpdateAsync(TDTO dto);
        Task<BaseResponse> DeleteAsync(Guid id);
        Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters);
        // for Soft Delete 
        Task<BaseResponse> RestoreAsync(Guid id);
        Task<BaseResponse> GetAllExceptIsDeletedAsync();
        Task<BaseResponse> GetByIdExceptIsDeletedAsync(Guid id);
        Task<BaseResponse> DeleteExceptIsDeletedAsync(Guid id);
        Task<BaseResponse> GetAllPagingExceptIsDeletedAsync(PageParameters pageParameters);
    }
}
