using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace SkillMapping.Dal.Repositories.Employee
{
    public class EmployeeRepository : Repository<The_User>, IEmployeeRepository
    {
        public EmployeeRepository(ApplicationDbContext context) : base(context)
        {
        }

        /// <summary>
        /// Creates a base query with all necessary includes for user profiles
        /// </summary>
        private IQueryable<The_User> GetUsersWithProfilesQuery(bool includeDeleted = false)
        {
            var query = _dbContext.Users
                .Include(u => u.UserProfile)
                    .ThenInclude(up => up.Job)
                .Include(u => u.UserProfile)
                    .ThenInclude(up => up.Department)
                .Include(u => u.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.Status == RequestStatus.Approved))
                        .ThenInclude(us => us.Skill)
                .Include(u => u.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.Status == RequestStatus.Approved))
                        .ThenInclude(us => us.SkillLevel)
                .AsQueryable();

            if (!includeDeleted)
            {
                query = query.Where(u => u.IsActive);
            }

            return query;
        }

        public async Task<IEnumerable<The_User>> GetAllWithProfilesAsync()
        {
            return await GetUsersWithProfilesQuery().ToListAsync();
        }

        public async Task<The_User?> GetByIdWithProfileAsync(Guid id)
        {
            return await GetUsersWithProfilesQuery()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, bool? isDeleted = null)
        {
            // When isDeleted is null, include all (both deleted and non-deleted)
            // When isDeleted has value, include deleted items to apply filtering
            var query = GetUsersWithProfilesQuery(true)
                .Where(u => u.UserProfile != null);

            // Apply filters based on parameters
            if (isDeleted.HasValue)
            {
                query = isDeleted.Value 
                    ? query.Where(u => (u.DeletedDate.HasValue || u.IsActive == false))
                    : query.Where(u => u.IsActive == true && u.DeletedDate == null);
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new SkillMapping.Dal.Entities.Paging.PagedResult<The_User>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }


        public async Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, string? search)
        {
            var query = GetUsersWithProfilesQuery();

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.ToLower();
                query = query.Where(u => 
                    u.UserName.ToLower().Contains(searchTerm) ||
                    u.Email.ToLower().Contains(searchTerm) ||
                    (u.UserProfile != null && u.UserProfile.Job != null && u.UserProfile.Job.Name.ToLower().Contains(searchTerm)) ||
                    (u.UserProfile != null && u.UserProfile.Department != null && u.UserProfile.Department.DisplayValue.ToLower().Contains(searchTerm))
                );
            }

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new SkillMapping.Dal.Entities.Paging.PagedResult<The_User>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }



        public async Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> FilterEmployeesAsync(
            string? username = null, 
            Guid? departmentId = null, 
            Guid? skillId = null, 
            int pageNumber = 1, 
            int pageSize = 10)
        {
            var query = GetUsersWithProfilesQuery();

            // Apply filters
            if (!string.IsNullOrEmpty(username))
            {
                query = query.Where(u => u.UserName.Contains(username));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(u => u.UserProfile.DepartmentId == departmentId.Value);
            }

            if (skillId.HasValue)
            {
                query = query.Where(u => u.UserProfile.UserSkills.Any(us => us.Status == RequestStatus.Approved && 
                                                                           us.Skill.SkillId == skillId.Value));
            }

            // Get total count
            var totalItems = await query.CountAsync();

            // Apply paging
            var items = await query
                .OrderBy(u => u.UserName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new SkillMapping.Dal.Entities.Paging.PagedResult<The_User>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<The_User>> GetAllExceptDeletedAsync()
        {
            return await _dbContext.Users
                .Where(u => u.IsActive)
                .ToListAsync();
        }

        public async Task<The_User?> GetByIdExceptDeletedAsync(Guid id)
        {
            return await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == id && u.IsActive);
        }

        public async Task<bool> DeleteExceptDeletedAsync(Guid id)
        {
            var user = await GetByIdExceptDeletedAsync(id);
            if (user == null)
                return false;

            // Implement soft delete using IsActive and also set DeletedDate for tracking
            user.IsActive = false;
            user.DeletedDate = DateTime.UtcNow;
            // DeletedBy will be set by the business layer
            
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingExceptDeletedAsync(int pageNumber, int pageSize)
        {
            var query = _dbContext.Users
                .Where(u => u.IsActive);

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new SkillMapping.Dal.Entities.Paging.PagedResult<The_User>
            {
                Items = items,
                TotalItems = totalItems,
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var user = await GetByIdAsync(id);
            if (user == null)
                return false;

            // Implement soft delete using IsActive and also set DeletedDate for tracking
            user.IsActive = false;
            user.DeletedDate = DateTime.UtcNow;
            // DeletedBy will be set by the business layer
            
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingAsync(PageParameters pageParameters)
        {
            var query = _dbSet.AsQueryable();
            
            int totalItems = await query.CountAsync();
            
            var items = await query
                .Skip((pageParameters.PageNumber - 1) * pageParameters.PageSize)
                .Take(pageParameters.PageSize)
                .ToListAsync();

            return new SkillMapping.Dal.Entities.Paging.PagedResult<The_User>
            {
                TotalItems = totalItems,
                CurrentPage = pageParameters.PageNumber,
                PageSize = pageParameters.PageSize,
                Items = items
            };
        }

        // Add method to get all users including deleted ones
        public async Task<IEnumerable<The_User>> GetAllIncludingDeletedAsync()
        {
            return await GetUsersWithProfilesQuery(includeDeleted: true).ToListAsync();
        }

        // Add method to restore deleted user
        public async Task<bool> RestoreAsync(Guid id)
        {
            // Find the user by ID regardless of IsActive status
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == id);
            
            if (user == null)
                return false;

            // Check if user has DeletedDate (meaning it was soft deleted)
            if (user.DeletedDate == null)
                return false; // User was not soft deleted, nothing to restore

            // Restore the user
            user.IsActive = true;
            user.DeletedDate = null;
            user.DeletedBy = null;
            
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
