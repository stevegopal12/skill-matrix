using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.UserProject;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserProject;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Services.UserProject
{
    public class UserProjectBusiness : Business<SkillMapping.Dal.Entities.UserProject, UserProjectDTO>, IUserProjectBusiness
    {
        private readonly IUserProjectRepository _userProjectRepository;

        public UserProjectBusiness(IUserProjectRepository userProjectRepository, ICurrentUserBusiness currentUserBusiness, ILogger<UserProjectBusiness> logger) 
            : base(userProjectRepository, currentUserBusiness, logger)
        {
            _userProjectRepository = userProjectRepository;
        }

        public async Task<BaseResponse> AddUsersToProjectAsync(AddUsersToProjectDTO dto)
        {
            try
            {
                var addedUsers = new List<UserProjectDTO>();
                var skippedUsers = new List<string>();

                    foreach (var userProfileId in dto.UserProfileIds)
                    {
                        // Check if user is already in project
                        var exists = await _userProjectRepository.ExistsUserInProjectAsync(userProfileId, dto.ProjectId);
                        if (exists)
                        {
                            // Get user name for skipped message
                            var existingUserProject = await _userProjectRepository.GetUserProjectAsync(userProfileId, dto.ProjectId);
                            if (existingUserProject?.UserProfile?.User != null)
                            {
                                skippedUsers.Add(existingUserProject.UserProfile.User.UserName ?? "Unknown User");
                            }
                            continue;
                        }

                        // Create new UserProject
                        var currentUserId = _currentUser.GetCurrentUserId();
                        var userProject = new SkillMapping.Dal.Entities.UserProject
                        {
                            UserProfileId = userProfileId,
                            ProjectId = dto.ProjectId,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = !string.IsNullOrEmpty(currentUserId) ? Guid.Parse(currentUserId) : Guid.Empty,
                            IsDeleted = false
                        };

                        await _userProjectRepository.AddAsync(userProject);
                        addedUsers.Add(new UserProjectDTO
                        {
                            Id = userProject.Id,
                            UserProfileId = userProject.UserProfileId,
                            ProjectId = userProject.ProjectId
                        });
                    }


                    var message = Constants.SUCCESS_CREATE;
                    if (skippedUsers.Count > 0)
                    {
                        message += $" Skipped {skippedUsers.Count} user(s) already in project: {string.Join(", ", skippedUsers)}.";
                    }

                    return SuccessResponse(addedUsers, message);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> RemoveUserFromProjectAsync(Guid userProfileId, Guid projectId)
        {
            try
            {
                var userProject = await _userProjectRepository.GetUserProjectAsync(userProfileId, projectId);
                if (userProject == null)
                {
                    return NotFoundResponse("User" + Constants.NOT_FOUND_DATA);
                }

                // Soft delete
                userProject = _softDeleteHelper.SoftDelete(userProject);
                await _userProjectRepository.UpdateAsync(userProject);

                return SuccessResponse(Constants.SUCCESS_DELETE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetProjectUsersAsync(Guid projectId, PageParameters pageParameters)
        {
            try
            {
                // Get total count for pagination
                var totalCount = await _userProjectRepository.CountAsync(up => up.ProjectId == projectId && up.IsDeleted != true);
                
                var userProjects = await _userProjectRepository.GetProjectUsersWithDetailsAsync(projectId, pageParameters);
                var projectUserDetails = userProjects.Select(up => new ProjectUserDetailDTO
                {
                    UserProjectId = up.Id,
                    UserProfileId = up.UserProfileId,
                    UserId = up.UserProfile.UserId,
                    UserName = up.UserProfile.User.UserName ?? "Unknown",
                    Email = up.UserProfile.User.Email ?? "",
                    PhoneNumber = up.UserProfile.User.PhoneNumber,
                    IsActive = up.UserProfile.User.IsActive,
                    JobId = up.UserProfile.JobId,
                    JobName = up.UserProfile.Job?.Name,
                    DepartmentId = up.UserProfile.DepartmentId,
                    DepartmentName = up.UserProfile.Department?.DisplayValue,
                    Skills = up.UserProfile.UserSkills
                        .Where(us => us.IsDeleted != true && us.Status == SkillMapping.Shared.Enums.RequestStatus.Approved)
                        .Select(us => new UserSkillDTO
                        {
                            Id = us.Id,
                            UserProfileId = us.UserProfileId,
                            UserName = up.UserProfile.User.UserName ?? "Unknown",
                            SkillId = us.SkillId,
                            SkillName = us.Skill.SkillName,
                            SkillLevelId = us.SkillLevelId,
                            SkillLevelName = us.SkillLevel.DisplayValue,
                            DisplayOrder = us.SkillLevel.DisplayOrder,
                            Status = us.Status,
                            StatusName = us.Status.ToString(),
                            Certification = us.Certification,
                            ApprovedById = us.ApprovedById,
                            ApprovedByUserName = us.ApprovedBy?.UserName,
                            ApprovedDate = us.ApprovedDate
                        }).ToList(),
                    AssignedDate = up.CreatedDate,
                    AssignedBy = up.CreatedBy,
                    AssignedByName = "System" // You might want to get the actual user name
                }).ToList();

                // Create PagedResult
                var pagedResult = new PagedResult<ProjectUserDetailDTO>
                {
                    Items = projectUserDetails,
                    TotalItems = totalCount,
                    CurrentPage = pageParameters.PageNumber,
                    PageSize = pageParameters.PageSize
                };

                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetUserProjectsAsync(Guid userProfileId, PageParameters pageParameters)
        {
            try
            {
                // Get total count for pagination
                var totalCount = await _userProjectRepository.CountAsync(up => up.UserProfileId == userProfileId && up.IsDeleted != true);
                
                var userProjects = await _userProjectRepository.GetUserProjectsAsync(userProfileId, pageParameters);
                var userProjectDTOs = userProjects.Select(up => new UserProjectDTO
                {
                    Id = up.Id,
                    UserProfileId = up.UserProfileId,
                    ProjectId = up.ProjectId,
                    ProjectName = up.Project?.Name
                }).ToList();

                // Create PagedResult
                var pagedResult = new PagedResult<UserProjectDTO>
                {
                    Items = userProjectDTOs,
                    TotalItems = totalCount,
                    CurrentPage = pageParameters.PageNumber,
                    PageSize = pageParameters.PageSize
                };

                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

    }
}
