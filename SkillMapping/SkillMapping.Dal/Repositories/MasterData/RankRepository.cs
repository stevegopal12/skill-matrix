using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class RankRepository : Repository<Rank>, IRankRepository
    {
        public RankRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Rank?> GetByUserProfileIdAsync(Guid userProfileId)
        {
            return await _dbContext.Ranks
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserProfileId == userProfileId);
        }

        public async Task<PagedResult<Rank>> GetRanksWithFiltersAsync(RankPageParameters pageParameters)
        {
            var query = _dbContext.Ranks
                .Include(r => r.UserProfile)
                    .ThenInclude(up => up.Department)
                .Include(r => r.UserProfile)
                    .ThenInclude(up => up.Job)
                .Include(r => r.UserProfile)
                    .ThenInclude(up => up.User)
                .Where(r => r.DeletedDate == null)
                .AsNoTracking();

            // Apply filters
            if (pageParameters.DepartmentId.HasValue)
            {
                query = query.Where(r => r.UserProfile.DepartmentId == pageParameters.DepartmentId.Value);
            }

            if (pageParameters.JobId.HasValue)
            {
                query = query.Where(r => r.UserProfile.JobId == pageParameters.JobId.Value);
            }

            if (!string.IsNullOrWhiteSpace(pageParameters.Search))
            {
                string searchTerm = pageParameters.Search.ToLower();
                query = query.Where(r =>
                    r.UserProfile.User.UserName.ToLower().Contains(searchTerm) ||
                    r.UserProfile.User.Email.ToLower().Contains(searchTerm));
            }

            // Get total count
            var totalCount = await query.CountAsync();

            // Always calculate ranks based on TotalPoint (descending) - rank is independent of user sorting
            var rankCalculationQuery = query.OrderByDescending(r => r.TotalPoint)
                                           .ThenByDescending(r => r.TotalBadgePassed);
            
            // Calculate ranks for all items first
            var allRanks = await rankCalculationQuery
                .Select(r => new { r.Id, r.TotalPoint })
                .ToListAsync();

            var rankDict = allRanks
                .Select((r, index) => new { r.Id, Rank = index + 1 })
                .ToDictionary(x => x.Id, x => x.Rank);

            // Now apply user's requested sorting
            IOrderedQueryable<Rank> orderedQuery;
            switch (pageParameters.SortBy?.ToLower())
            {
                case "points":
                    orderedQuery = pageParameters.SortDirection?.ToLower() == "asc"
                        ? query.OrderBy(r => r.TotalPoint)
                        : query.OrderByDescending(r => r.TotalPoint);
                    break;
                case "badges":
                    orderedQuery = pageParameters.SortDirection?.ToLower() == "asc"
                        ? query.OrderBy(r => r.TotalBadgePassed)
                        : query.OrderByDescending(r => r.TotalBadgePassed);
                    break;
                case "rank":
                orderedQuery = pageParameters.SortDirection?.ToLower() == "asc"
                        ? query.OrderBy(r => r.TotalPoint).ThenBy(r => r.TotalBadgePassed)
                        : query.OrderByDescending(r => r.TotalPoint).ThenByDescending(r => r.TotalBadgePassed);
                    break;
                default:
                    // Default sort by points descending, then by badges descending
                    orderedQuery = query.OrderByDescending(r => r.TotalPoint)
                                       .ThenByDescending(r => r.TotalBadgePassed);
                    break;
            }

            // Apply pagination and assign ranks
            var items = await orderedQuery
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ToListAsync();

            // Assign the pre-calculated ranks to each item
            foreach (var item in items)
            {
                if (rankDict.TryGetValue(item.Id, out var currentRank))
                {
                    item.CurrentRank = currentRank;
                }
            }

            return new PagedResult<Rank>
            {
                Items = items,
                TotalItems = totalCount,
                CurrentPage = pageParameters.PageNumber,
                PageSize = pageParameters.PageSize
            };
        }
        
        public async Task<PagedResult<Rank>> GetPagedRankedAsync(
              Expression<Func<Rank, bool>> filter,
              Func<IQueryable<Rank>, IOrderedQueryable<Rank>> orderBy,
              int pageNumber,
              int pageSize)
        {
            IQueryable<Rank> query = _dbContext.Ranks
                .Include(r => r.UserProfile)
                    .ThenInclude(up => up.User)
                .AsQueryable();

            if (filter != null)
            {
                query = query.Where(filter);
            }

            int totalItems = await query.CountAsync();

            // Always calculate ranks based on TotalPoint (descending) - rank is independent of user sorting
            var rankCalculationQuery = query.OrderByDescending(r => r.TotalPoint)
                                           .ThenByDescending(r => r.TotalBadgePassed);
            
            // Calculate ranks for all items first
            var allRanks = await rankCalculationQuery
                .Select(r => new { r.Id, r.TotalPoint })
                .ToListAsync();

            var rankDict = allRanks
                .Select((r, index) => new { r.Id, Rank = index + 1 })
                .ToDictionary(x => x.Id, x => x.Rank);

            // Apply the requested ordering
            var orderedQuery = orderBy != null ? orderBy(query) : query.OrderByDescending(r => r.TotalPoint);

            // Apply pagination and assign ranks
            var items = await orderedQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Assign the pre-calculated ranks to each item
            foreach (var item in items)
            {
                if (rankDict.TryGetValue(item.Id, out var currentRank))
                {
                    item.CurrentRank = currentRank;
                }
            }

            return new PagedResult<Rank>
            {
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Items = items
            };
        }

      
    }
}
