using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Services.MasterData
{
    public class RankBusiness : Business<Rank, RankDTO>, IRankBusiness
    {

        private readonly IRankRepository _rankRepository;


        public RankBusiness(IRankRepository rankRepository, ICurrentUserBusiness currentUserBusiness, ILogger<RankBusiness> logger)
            : base(rankRepository, currentUserBusiness, logger)
        {
            _rankRepository = rankRepository;
        }

        /// <summary>
        /// Maps Rank entity to RankDTO with UserProfile information and CurrentRank
        /// </summary>
        private RankDTO MapRankToDTO(Rank entity)
        {
            var dto = Helper.CopyProperties(entity, new RankDTO());

            if (entity.UserProfile != null)
            {
                dto.UserProfile = new EmployeeDTO
                {
                    Id = entity.UserProfile.Id,
                    UserName = entity.UserProfile.User?.UserName,
                    Email = entity.UserProfile.User?.Email,
                    JobTitle = entity.UserProfile.Job?.Name,
                    DepartmentName = entity.UserProfile.Department?.Title
                };
            }

            dto.CurrentRank = entity.CurrentRank;
            return dto;
        }

        /// <summary>
        /// Maps collection of Rank entities to PagedResult of RankDTO
        /// </summary>
        private PagedResult<RankDTO> MapToPagedResult(PagedResult<Rank> pagedResult)
        {
            var dtos = pagedResult.Items.Select(MapRankToDTO).ToList();
            
            return new PagedResult<RankDTO>
            {
                Items = dtos,
                TotalItems = pagedResult.TotalItems,
                CurrentPage = pagedResult.CurrentPage,
                PageSize = pagedResult.PageSize
            };
        }

        public async Task<BaseResponse> GetRanksWithFiltersAsync(RankPageParameters pageParameters)
        {
            try
            {
                var pagedResult = await _rankRepository.GetRanksWithFiltersAsync(pageParameters);
                var result = MapToPagedResult(pagedResult);

                return new BaseResponse
                {
                    StatusCode = 200,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting ranks with filters.");
                return new BaseResponse { StatusCode = 500, Message = "Error getting ranks with filters." };
            }
        }
       
        public virtual async Task<BaseResponse> GetAllUserRankPagingAsync(PageParameters pageParameters)
        {
            try
            {
                var result = await _rankRepository.GetPagedRankedAsync(
                    GetFilterExpression(pageParameters),
                    GetOrderByExpression(),
                    pageParameters.PageNumber,
                    pageParameters.PageSize
                );

                var pagedResult = MapToPagedResult(result);
                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public async Task<BaseResponse> GetUserRankAsync(Guid profileId)
        {
            try
            {
                var ranks = (await _rankRepository.FindAsync(e => e.UserProfileId == profileId))
                        .OrderByDescending(e => e.TotalPoint)
                        .ToList();

                var rank = ranks.FirstOrDefault();
                int position = ranks.FindIndex(r => r.Id == rank.Id) + 1;
                RankDTO rankDTO = new RankDTO();
                Helper.CopyProperties(rank, rankDTO);
                rankDTO.CurrentRank = position;
                return SuccessResponse(rankDTO);
            }
            catch (Exception ex) {
                return CatchErrorResponse(ex);
            }
        }
    }
}
