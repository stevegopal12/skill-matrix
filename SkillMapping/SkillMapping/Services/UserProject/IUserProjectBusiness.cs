using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserProject;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Services.UserProject
{
    public interface IUserProjectBusiness : IBusiness<SkillMapping.Dal.Entities.UserProject, UserProjectDTO>
    {
        Task<BaseResponse> AddUsersToProjectAsync(AddUsersToProjectDTO dto);
        Task<BaseResponse> RemoveUserFromProjectAsync(Guid userProfileId, Guid projectId);
        Task<BaseResponse> GetProjectUsersAsync(Guid projectId, PageParameters pageParameters);
        Task<BaseResponse> GetUserProjectsAsync(Guid userProfileId, PageParameters pageParameters);
    }
}
