using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.Enums;

namespace SkillMapping.Services.UserSkillService
{
    public interface IUserSkillBusiness
    {
        // Custom approval workflow methods
        Task<BaseResponse> CreateRequestAsync(CreateUserSkillRequestDTO request);
        Task<BaseResponse> GetPendingRequestsAsync();
        Task<BaseResponse> ApproveRejectAsync(ApproveRejectUserSkillDTO request);
        Task<BaseResponse> DeleteRequestAsync(Guid id);
        Task<BaseResponse> GetByStatusAsync(RequestStatus? status);
        Task<BaseResponse> GetAllAsync();
        // Paging methods
        Task<BaseResponse> GetPendingRequestsPagedAsync(int pageNumber, int pageSize);
        Task<BaseResponse> GetByStatusPagedAsync(RequestStatus? status, int pageNumber, int pageSize);
        
        // Statistics methods
        Task<BaseResponse> GetCountByStatusAsync();
        
        // User-specific methods
        Task<BaseResponse> GetApprovedSkillsByUserAsync(Guid userProfileId);
        
        // Statistics and analytics methods
        Task<BaseResponse> GetMostCommonSkillsAsync(int count = 10);
    }
}
