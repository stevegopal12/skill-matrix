using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Enums;
using MudBlazor;

namespace SkillMapping.Client.Services.UserSkill
{
    public interface IUserSkillService : IService<UserSkillDTO>
    {
        // Create new user skill request
        Task<BaseResponse> CreateRequestAsync(CreateUserSkillRequestDTO request);
        
        // Get pending requests
        Task<IEnumerable<UserSkillDTO>> GetPendingRequestsAsync();
        
        // Get requests by status
        Task<IEnumerable<UserSkillDTO>> GetByStatusAsync(RequestStatus? status = null);
        
        // Get pending requests with paging
        Task<PagedResult<UserSkillDTO>> GetPendingRequestsPagedAsync(int pageNumber = 1, int pageSize = 10);
        
        // Get requests by status with paging
        Task<PagedResult<UserSkillDTO>> GetByStatusPagedAsync(RequestStatus? status = null, int pageNumber = 1, int pageSize = 10);
        
        // Approve or reject request
        Task<BaseResponse> ApproveRejectAsync(ApproveRejectUserSkillDTO request);

        // Delete user skill request
        Task<BaseResponse> DeleteRequestAsync(Guid id);
        
        // Get counts by status
        Task<List<string>> GetCountByStatusAsync();
        
        // Get approved skills by user
        Task<IEnumerable<UserSkillDTO>> GetApprovedSkillsByUserAsync(Guid userProfileId);
        
        // Get most common skills for chart
        Task<MostCommonSkillsChartDTO> GetMostCommonSkillsAsync(int count = 10);

        // Management methods
        Task<List<UserSkillDTO>> LoadUserSkillsAsync(Guid userProfileId);
    }
}
