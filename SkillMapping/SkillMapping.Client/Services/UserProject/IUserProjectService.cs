using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserProject;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Client.Services.UserProject
{
    public interface IUserProjectService : IService<UserProjectDTO>
    {
        Task<BaseResponse> AddUsersToProjectAsync(AddUsersToProjectDTO dto);
        Task<BaseResponse> RemoveUserFromProjectAsync(Guid userProfileId, Guid projectId);
        Task<PagedResult<ProjectUserDetailDTO>> GetProjectUsersAsync(Guid projectId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<UserProjectDTO>> GetUserProjectsAsync(Guid userProfileId, int pageNumber = 1, int pageSize = 10);

    }
}
