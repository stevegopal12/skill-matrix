
using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using System.Linq.Expressions;

namespace SkillMapping.Services.MasterData
{
    public class ProjectBusiness : Business<Job, JobDTO>, IProjectBusiness
    {
        private readonly IJobRepository _jobRepository;

        public ProjectBusiness(
            IJobRepository jobRepository,
            ICurrentUserBusiness currentUserBusiness,
            ILogger<ProjectBusiness> logger
        ) : base(jobRepository, currentUserBusiness, logger)
        {
            _jobRepository = jobRepository;
        }



        protected override Expression<Func<Job, bool>>? GetBaseFilterExpression(PageParameters pageParameters)
        {
            return x => x.IsProject == true;
        }

        protected override async Task<BaseResponse?> ValidateForCreateAsync(JobDTO dto)
        {
            // check duplicate name Projects
            var exists = await _jobRepository
                .AnyAsync(j => j.Name.ToLower().Trim() == dto.Name.ToLower().Trim());

            if (exists)
                return BadRequestResponse($"{dto.Name}{Constants.DUPLICATE_DATA}");

            return null;
        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(JobDTO dto, Job existing)
        {
            if (existing == null)
                return NotFoundResponse($"{dto.Id}{Constants.NOT_FOUND_DATA}");

            var exists = await _jobRepository
                .AnyAsync(j => j.Name.ToLower().Trim() == dto.Name.ToLower().Trim()
                               && j.Id != existing.Id);

            if (exists)
                return BadRequestResponse($"{dto.Name}{Constants.DUPLICATE_DATA}");

            return null;
        }
    }
}
