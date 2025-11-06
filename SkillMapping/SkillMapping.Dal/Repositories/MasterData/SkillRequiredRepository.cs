using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class SkillRequiredRepository : Repository<SkillRequired>, ISkillRequiredRepository
    {
        public SkillRequiredRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<ProjectReadinessScoreDTO> GetPercentPassedByJobAsync(Guid jobOrProjectId)
        {
            var job = await _dbContext.Jobs
                     .AsNoTracking()
                     .FirstOrDefaultAsync(p => p.Id == jobOrProjectId);

            if (job == null)
                return null;

            int numberMatchedEmployee = 0;
            int numberAllEmployee = 0;

            if (job.IsProject == true)
            {
                // === Project ===
                var matchedEmployee = await GetMatchedUsersByJobAsync(jobOrProjectId);

                var allEmployeeByProject = await _dbContext.UserProjects
                    .Where(up => up.ProjectId == jobOrProjectId && up.IsDeleted != true)
                    .Include(up => up.UserProfile)
                    .ToListAsync();

                numberMatchedEmployee = matchedEmployee.Count();
                numberAllEmployee = allEmployeeByProject.Count;
            }
            else
            {
                // === Job ===
                var matchedEmployee = await GetMatchedUsersByJobAsync(jobOrProjectId);

                var allEmployeeByJob = await _dbContext.UserProfiles
                    .Where(x => x.JobId == jobOrProjectId)
                    .ToListAsync();

                numberMatchedEmployee = matchedEmployee.Count();
                numberAllEmployee = allEmployeeByJob.Count;
            }

            if (numberAllEmployee == 0)
                return null;

            int passedPercent = (int)Math.Round((double)numberMatchedEmployee / numberAllEmployee * 100);

            return new ProjectReadinessScoreDTO
            {
                JobId = jobOrProjectId,
                passedPercent = passedPercent,
                PassedEmployees = numberMatchedEmployee,
                TotalEmployees = numberAllEmployee
            };
       
        }
        //get all data grid - Match or not match 
        public async Task<List<The_User>> GetMatchedUsersByJobAsync(Guid jobId, bool notMatch = false)
        {
            try
            {
                var listSkillRequire = await _dbContext.SkillsRequired
                    .Where(sr => sr.JobId == jobId && !sr.IsHighestAchieved && sr.IsDeleted != true)
                    .Select(sr => new { sr.SkillId, RequiredLevel = sr.RequiredLevel.DisplayOrder })
                    .ToListAsync();

                if (!listSkillRequire.Any())
                    return new List<The_User>();

                // Job or Project
                var project = await _dbContext.Jobs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == jobId);

                // Case: Match requirement
                if (!notMatch)
                {
                    if (project != null && project.IsProject != true)
                    {
                        // Case 1: Regular Job - Filter in database
                        var baseQuery = BuildGetAllUserByJobQuery(jobId);

                        foreach (var req in listSkillRequire)
                        {
                            baseQuery = baseQuery.Where(u =>
                                u.UserProfile.UserSkills.Any(us =>
                                    us.SkillId == req.SkillId &&
                                    us.Status == RequestStatus.Approved &&
                                    us.SkillLevel.DisplayOrder >= req.RequiredLevel));
                        }

                        return await baseQuery.Distinct().ToListAsync();
                    }
                    else
                    {
                        // Case 2: Project - Filter in database using UserProject approach
                        var projectQuery = BuildGetAllProjectUsersQuery(jobId);

                        foreach (var req in listSkillRequire)
                        {
                            projectQuery = projectQuery.Where(up =>
                                up.UserProfile.UserSkills.Any(us =>
                                    us.SkillId == req.SkillId &&
                                    us.Status == RequestStatus.Approved &&
                                    us.SkillLevel.DisplayOrder >= req.RequiredLevel));
                        }

                        var userProjects = await projectQuery.ToListAsync();
                        return userProjects.Select(up => up.UserProfile.User).Distinct().ToList();
                    }
                   
                }
                // Case:Not Match requirement
                else
                {
                    if (project != null && project.IsProject != true)
                    {
                        // Case 3: Regular Job - Not matched (filter in memory)
                        var users = await BuildGetAllUserByJobQuery(jobId)
                            .Include(u => u.UserProfile.UserSkills)
                                .ThenInclude(us => us.SkillLevel)
                            .ToListAsync();

                        var notMatched = users
                            .Where(u => listSkillRequire.Any(req =>
                                !u.UserProfile.UserSkills.Any(us =>
                                    us.SkillId == req.SkillId &&
                                    us.Status == RequestStatus.Approved &&
                                    us.SkillLevel.DisplayOrder >= req.RequiredLevel)))
                            .ToList();

                        return notMatched;
                    }
                    else
                    {
                        // Case 4: Project - Not matched (filter in memory)
                        var userProjects = await BuildGetAllProjectUsersQuery(jobId)
                            .ToListAsync();

                        var users = userProjects.Select(up => up.UserProfile.User).ToList();

                        var notMatched = users
                            .Where(u => listSkillRequire.Any(req =>
                                !u.UserProfile.UserSkills.Any(us =>
                                    us.SkillId == req.SkillId &&
                                    us.Status == RequestStatus.Approved &&
                                    us.SkillLevel.DisplayOrder >= req.RequiredLevel)))
                            .Distinct()
                            .ToList();

                        return notMatched;
                    }
                }
            }catch(Exception ex)
            {
                throw;
            }
        }

        //get all data chart - Skill matrix 
        public async Task<List<The_User>> GetAllUsersByJobAsync(Guid jobId)
        {
            try
            {
                var project = await _dbContext.Jobs
                       .AsNoTracking()
                       .FirstOrDefaultAsync(p => p.Id == jobId);

                if (project != null && project.IsProject == true)
                {
                    var projectUsers = await BuildGetAllProjectUsersQuery(jobId).ToListAsync();
                    return projectUsers.Select(up => up.UserProfile.User).ToList();
                }
                else
                {
                    var baseQuery = BuildGetAllUserByJobQuery(jobId);
                    return await baseQuery
                        .Include(u => u.UserProfile.UserSkills)
                            .ThenInclude(us => us.SkillLevel)
                            .ToListAsync();
                }
            }
            catch (Exception ex) {
                throw;
            }
        }
        public IQueryable<The_User> BuildGetAllUserByJobQuery(Guid jobId)
        {

            var baseQuery = _dbContext.Users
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
                .Where(u => u.IsActive && u.UserProfile.JobId == jobId);
            return baseQuery;
        }
        private IQueryable<Entities.UserProject> BuildGetAllProjectUsersQuery(Guid projectId)
        {
            return _dbContext.UserProjects
                .Where(up => up.ProjectId == projectId && up.IsDeleted != true)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.User)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Job)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.Department)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.Status == RequestStatus.Approved))
                        .ThenInclude(us => us.Skill)
                .Include(up => up.UserProfile)
                    .ThenInclude(up => up.UserSkills.Where(us => us.Status == RequestStatus.Approved))
                        .ThenInclude(us => us.SkillLevel);
        }
    }
}
