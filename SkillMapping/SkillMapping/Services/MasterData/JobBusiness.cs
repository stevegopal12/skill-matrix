using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using System.Linq.Expressions;

namespace SkillMapping.Services.MasterData
{
    public class JobBusiness : Business<Job, JobDTO>, IJobBusiness
    {
       
        private readonly IJobRepository _jobRepository;

     
        public JobBusiness(IJobRepository jobRepository,ICurrentUserBusiness currentUserBusiness, ILogger<JobBusiness> logger) 
            : base(jobRepository, currentUserBusiness, logger)
        {
            _jobRepository = jobRepository;
          

        }


        protected override Expression<Func<Job, bool>>? GetBaseFilterExpression(PageParameters pageParameters)
        {
            return x => (x.IsProject != true);
        }

        //public new async Task<BaseResponse> GetAllExceptIsDeletedAsync()
        //{
        //    try
        //    {
        //        var entities = await _repository.GetAllAsync();   
        //        var filteredEntities = entities.Where(e => e.IsDeleted != true);
        //        return SuccessResponse(filteredEntities);
        //    }
        //    catch (Exception ex)
        //    {
        //        return CatchErrorResponse(ex);
        //    }
        //}
        protected override async Task<BaseResponse?> ValidateForCreateAsync(JobDTO dto)
        {

            // Check 
            var exists = await _jobRepository
                                      .AnyAsync(j => j.Name.ToLower().Trim() == dto.Name.ToLower().Trim());

            if (exists)
            {
                return BadRequestResponse($"{dto.Name + Constants.DUPLICATE_DATA}");
            }
            return null; // valid

        }
        protected override async Task<BaseResponse?> ValidateForUpdateAsync(JobDTO dto, Job existing)
        {

 
            if (existing == null)
            {
                return NotFoundResponse(dto.Id.ToString() + Constants.NOT_FOUND_DATA);
            }
            var exists = await _jobRepository.AnyAsync(
                         j => j.Name.ToLower().Trim() == dto.Name.ToLower().Trim()
                              && j.Id != existing.Id
                     );
            if (exists)
            {
                return BadRequestResponse($"{existing.Name + Constants.DUPLICATE_DATA}");
            }
            return null; // valid
        }

      

    }
}
