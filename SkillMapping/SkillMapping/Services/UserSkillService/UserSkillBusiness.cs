using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Dal.Repositories.UserSkillRepo;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.Enums;
using System.Reflection.Metadata;
using System.Transactions;

namespace SkillMapping.Services.UserSkillService
{
    public class UserSkillBusiness : BaseBusiness, IUserSkillBusiness
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly IBadgeQuestRepository _badgeQuestRepository;
        private readonly IBadgeRepository _badgeRepository;
        private readonly IRankRepository _rankRepository;
        private readonly IMasterDataRepository _masterDataRepository;
        private readonly IEntityConverter<UserSkillDTO, UserSkill> _entityConverter;
        private readonly IDTOConverter<UserSkill, UserSkillDTO> _dtoConverter;
        // Repo to get


        public UserSkillBusiness(IUserSkillRepository userSkillRepository,IMasterDataRepository aGMasterDataRepository, IRankRepository rankRepository, IBadgeRepository badgeRepository, IQuestRepository questRepository, IBadgeQuestRepository badgeQuestRepository, ICurrentUserBusiness currentUserBusiness, ILogger<UserSkillBusiness> logger)
            : base(currentUserBusiness, logger)
        {
            _userSkillRepository = userSkillRepository;
            _entityConverter = new GenericEntityConverter<UserSkillDTO, UserSkill>(_currentUser);
            _dtoConverter = new GenericDTOConverter<UserSkill, UserSkillDTO>();
            _badgeQuestRepository = badgeQuestRepository;
            _badgeRepository = badgeRepository;
            _rankRepository = rankRepository;
            _masterDataRepository = aGMasterDataRepository;
        }

        public async Task<BaseResponse> CreateRequestAsync(CreateUserSkillRequestDTO request)
        {
            try
            {
                // Check if user already has a pending request for this skill (regardless of skill level)
                var existsPendingForSkill = await _userSkillRepository.ExistsPendingRequestForSkillAsync(
                    request.UserProfileId, request.SkillId);
                
                if (existsPendingForSkill)
                {
                    return BadRequestResponse("User already has a pending request for this skill. Please wait for approval or rejection before creating a new request.");
                }

                // Check if user already has an approved request for this skill and skill level
                var existsApprovedForSkillLevel = await _userSkillRepository.ExistsApprovedRequestAsync(
                    request.UserProfileId, request.SkillId, request.SkillLevelId);
                
                if (existsApprovedForSkillLevel)
                {
                    return BadRequestResponse("User already has an approved request for this skill and skill level");
                }

                // Create new UserSkill request using GenericEntityConverter
                var userSkillDTO = new UserSkillDTO
                {
                    UserProfileId = request.UserProfileId,
                    SkillId = request.SkillId,
                    SkillLevelId = request.SkillLevelId,
                    Status = RequestStatus.Pending,
                    Certification = request.Certification
                };
                
                var userSkill = _entityConverter.ToEntity(userSkillDTO);

                await _userSkillRepository.AddAsync(userSkill);

                return SuccessResponse(userSkill.Id, "Skill request created successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetPendingRequestsAsync()
        {
            try
            {
                var pendingRequests = await _userSkillRepository.GetPendingRequestsAsync();
                var dtos = pendingRequests.Select(ConvertToDTO).ToList();
                return SuccessResponse(dtos, "Pending requests retrieved successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetByStatusAsync(RequestStatus? status)
        {
            try
            {
                var userSkills = await _userSkillRepository.GetByStatusAsync(status);
                var dtos = userSkills.Select(ConvertToDTO).ToList();
                
                if (status.HasValue)
                {
                    var statusName = status.Value.ToString();
                    return SuccessResponse(dtos, $"{statusName} requests retrieved successfully");
                }
                else
                {
                    return SuccessResponse(dtos, "All user skill requests retrieved successfully");
                }
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetAllAsync()
        {
            try
            {
                var userSkills = await _userSkillRepository.GetAllWithIncludesAsync();
                var dtos = userSkills.Select(ConvertToDTO).ToList();
                return SuccessResponse(dtos, "All user skill requests retrieved successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetPendingRequestsPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                var pagedResult = await _userSkillRepository.GetPendingRequestsPagedAsync(pageNumber, pageSize);
                var dtos = pagedResult.Items.Select(ConvertToDTO).ToList();
                
                var pagedResponse = new PagedResult<UserSkillDTO>
                {
                    TotalItems = pagedResult.TotalItems,
                    CurrentPage = pagedResult.CurrentPage,
                    PageSize = pagedResult.PageSize,
                    Items = dtos
                };
                
                return SuccessResponse(pagedResponse, "Pending requests retrieved successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetByStatusPagedAsync(RequestStatus? status, int pageNumber, int pageSize)
        {
            try
            {
                var pagedResult = await _userSkillRepository.GetPagedAsync(status, pageNumber, pageSize);
                var dtos = pagedResult.Items.Select(ConvertToDTO).ToList();
                
                var pagedResponse = new PagedResult<UserSkillDTO>
                {
                    TotalItems = pagedResult.TotalItems,
                    CurrentPage = pagedResult.CurrentPage,
                    PageSize = pagedResult.PageSize,
                    Items = dtos
                };
                
                if (status.HasValue)
                {
                    var statusName = status.Value.ToString();
                    return SuccessResponse(pagedResponse, $"{statusName} requests retrieved successfully");
                }
                else
                {
                    return SuccessResponse(pagedResponse, "All user skill requests retrieved successfully");
                }
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
     
        public async Task<BaseResponse> ApproveRejectAsync(ApproveRejectUserSkillDTO request)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                // Validate status
                if (request.Status != RequestStatus.Approved && request.Status != RequestStatus.Rejected)
                {
                    return BadRequestResponse("Status must be either Approved or Rejected");
                }

                // Validate rejection reason
                if (request.Status == RequestStatus.Rejected && string.IsNullOrWhiteSpace(request.RejectionReason))
                {
                    return BadRequestResponse("Rejection reason is required when rejecting a request");
                }

                // Get the user skill request
                var userSkill = await _userSkillRepository.GetByIdWithIncludesAsync(request.UserSkillId);
                if (userSkill == null)
                {
                    return NotFoundResponse("User skill request not found");
                }

                if (userSkill.Status != RequestStatus.Pending)
                {
                    return BadRequestResponse("Only pending requests can be approved or rejected");
                }

                // Create DTO for update using helper method
                var updateDTO = ConvertToDTOForUpdate(userSkill, request.Status, request.RejectionReason);

                // Update using GenericEntityConverter
                userSkill = _entityConverter.ToEntity(updateDTO, userSkill);

                await _userSkillRepository.UpdateAsync(userSkill);

                if (request.Status == RequestStatus.Approved)
                {
                    var enrolledBadgeQuests = await _badgeQuestRepository
                        .GetByUserProfileWithQuestAsync(userSkill.UserProfileId);
                    // === CHECK Quest passed when skill is approved ===
                    var updatedQuests = new List<BadgeQuest>();
                    IEnumerable<SkillMapping.Dal.Entities.MasterData> skillLevels = await _masterDataRepository.FindAsync(x=>x.Type == (int)MasterDataType.SkillLevel);

                    foreach (var bq in enrolledBadgeQuests)
                    {
                    
                        var quest = bq.Quest;
                        if (quest.SkillId == userSkill.SkillId)
                        {
                            bool matchSkillResult = CheckQuestPassedAsync(skillLevels, quest.SkillLevelId, userSkill.SkillLevelId);

                            if (matchSkillResult)
                            {
                                bq.Passed = true;
                                updatedQuests.Add(bq);
                            }
                        }
                    }
                    if (updatedQuests.Any())
                    {
                        await _badgeQuestRepository.UpdateRangeAsync(updatedQuests);
                    }
                    //Check if all Passed write into ranks      
                    // === CHECK BADGES COMPLETION ===
                    var groupedByBadge = enrolledBadgeQuests
                        .Where(bq => bq.Quest.SkillId == userSkill.SkillId)
                        .GroupBy(bq => bq.BadgeId)
                        .ToList();

                    foreach (var badgeGroup in groupedByBadge)
                    {

                        if (badgeGroup.All(bq => bq.Passed))
                        {

                            var badge = await _badgeRepository.GetByIdAsync(badgeGroup.Key);
                            if (badge == null) continue;


                            var rank = await _rankRepository.GetByUserProfileIdAsync(userSkill.UserProfileId);
                            if (rank == null)
                            {
                                rank = new Rank
                                {
                                    UserProfileId = userSkill.UserProfileId,
                                    TotalBadgePassed = 1,
                                    TotalPoint = badge.Point,
                                };
                                await _rankRepository.AddAsync(rank);
                            }
                            else
                            {
                                rank.TotalBadgePassed += 1;
                                rank.TotalPoint += badge.Point;

                                await _rankRepository.UpdateAsync(rank);
                            }
                        }
                    }
                }
              
                scope.Complete();
                var action = request.Status == RequestStatus.Approved ? "approved" : "rejected";
                return SuccessResponse(ConvertToDTO(userSkill), $"Skill request {action} successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public bool CheckQuestPassedAsync(IEnumerable<SkillMapping.Dal.Entities.MasterData> skillLevels, Guid questSkillLevelId, Guid userSkillLevelId)
        {
            var questLevel = skillLevels.FirstOrDefault(md => md.Id == questSkillLevelId && md.Type == (int)MasterDataType.SkillLevel);

            var userLevel = skillLevels.FirstOrDefault(md => md.Id == userSkillLevelId && md.Type == (int)MasterDataType.SkillLevel);

            if (questLevel == null || userLevel == null)
                return false;

            return userLevel.DisplayOrder >= questLevel.DisplayOrder;
        }
        private UserSkillDTO ConvertToDTO(UserSkill entity)
        {
            // Use GenericDTOConverter for basic property mapping
            var dto = _dtoConverter.ToDTO(entity);
            
            // Manually set navigation property values that can't be auto-mapped
            dto.UserName = entity.UserProfile?.User?.UserName ?? "";
            dto.SkillName = entity.Skill?.SkillName ?? "";
            dto.SkillLevelName = entity.SkillLevel?.DisplayValue ?? "";
            dto.DisplayOrder = entity.SkillLevel?.DisplayOrder;
            dto.StatusName = entity.Status.ToString();
            dto.ApprovedByUserName = entity.ApprovedBy?.UserName ?? "";
            dto.Certification = entity.Certification; // Ensure certification is mapped
            
            return dto;
        }

        private UserSkillDTO ConvertToDTOForUpdate(UserSkill entity, RequestStatus newStatus, string rejectionReason = null)
        {
            // Use GenericDTOConverter for basic property mapping
            var dto = _dtoConverter.ToDTO(entity);
            
            // Update specific fields for approval/rejection
            dto.Status = newStatus;
            dto.RejectionReason = rejectionReason;
            dto.ApprovedById = null; // Set to null for now, will be updated when login is implemented
            dto.ApprovedDate = DateTime.UtcNow;
            
            return dto;
        }

        public async Task<BaseResponse> DeleteRequestAsync(Guid id)
        {
            try
            {
                // Get the request to check if it exists and is deletable
                var userSkill = await _userSkillRepository.GetByIdWithIncludesAsync(id);
                if (userSkill == null)
                {
                    return BadRequestResponse("Skill request not found");
                }

                // Only allow deletion of pending requests
                if (userSkill.Status != RequestStatus.Pending)
                {
                    return BadRequestResponse("Only pending requests can be deleted");
                }

                // Soft delete the request
                await _userSkillRepository.DeleteAsync(userSkill);

                return SuccessResponse(null, "Skill request deleted successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetCountByStatusAsync()
        {
            try
            {
                var counts = await _userSkillRepository.GetCountByStatusAsync();
                
                // Convert to the format you requested: ["120", "20", "10"] for Approved, Pending, Rejected
                var result = new List<string>
                {
                    counts.GetValueOrDefault(RequestStatus.Approved, 0).ToString(),
                    counts.GetValueOrDefault(RequestStatus.Pending, 0).ToString(),
                    counts.GetValueOrDefault(RequestStatus.Rejected, 0).ToString()
                };
                
                return SuccessResponse(result, "User skill counts by status retrieved successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetApprovedSkillsByUserAsync(Guid userProfileId)
        {
            try
            {
                var approvedSkills = await _userSkillRepository.GetApprovedSkillsByUserAsync(userProfileId);
                var dtos = approvedSkills.Select(ConvertToDTO).ToList();
                return SuccessResponse(dtos, "Approved skills retrieved successfully");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetMostCommonSkillsAsync(int count = 10)
        {
            try
            {
                var results = await _userSkillRepository.GetMostCommonSkillsAsync(count);

                var skills = results.Select(x => new MostCommonSkillDTO
                {
                    SkillId = (Guid)x.GetType().GetProperty("SkillId").GetValue(x),
                    SkillName = (string)x.GetType().GetProperty("SkillName").GetValue(x),
                    UserCount = (int)x.GetType().GetProperty("UserCount").GetValue(x)
                }).ToList();
                MostCommonSkillsChartDTO dTO = new MostCommonSkillsChartDTO
                {
                    Labels = skills.Select(s => s.SkillName).ToList(),
                    Data = skills.Select(s => s.UserCount).ToList()
                };
                return SuccessResponse(dTO);
              
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
    }
}
