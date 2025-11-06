using SkillMapping.Dal;
using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Dal.Repositories.Employee;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using Microsoft.EntityFrameworkCore;
using SkillMapping.Helpers;
using SkillMapping.Services.MasterData;
using SkillMapping.Dal.Repositories.MasterData;

namespace SkillMapping.Services.Employee
{
    public class EmployeeBusiness : BaseBusiness, IEmployeeBusiness
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ISkillRequiredRepository _skillRequiredRepository;
        private readonly ILogger<EmployeeBusiness> _logger;
        private readonly IDTOConverter<The_User, EmployeeDTO> _dtoConverter;

        public EmployeeBusiness(
            ICurrentUserBusiness currentUserBusiness,
            IEmployeeRepository employeeRepository,
            ISkillRequiredRepository skillRequiredBusiness,
            ILogger<EmployeeBusiness> logger
        ) : base(currentUserBusiness, logger)
        {
            _employeeRepository = employeeRepository;
            _skillRequiredRepository = skillRequiredBusiness;
            _logger = logger;
            _dtoConverter = new GenericDTOConverter<The_User, EmployeeDTO>();
        }

        public async Task<BaseResponse> GetAllAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllAsync();
                return SuccessResponse(employees);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }
        //GetAllUsersByJobAsync
        public async Task<BaseResponse> GetAllUsersByJobAsync(Guid jobId)
        {
            try
            {
                List<The_User> result = await _skillRequiredRepository.GetAllUsersByJobAsync(jobId);
           

                if (result == null)
                {
                    return NotFoundResponse("SkillRequired" + Constants.DATA_NULL);
                }
                List<EmployeeDTO> response = new List<EmployeeDTO>();
                foreach (The_User user in result)
                {
                    var employeeDtoResult = MapToEmployeeDTO(user);
                    response.Add(employeeDtoResult);
                }

                return SuccessResponse(response);

            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public async Task<BaseResponse> GetUserMatchRequirementByJob(Guid jobId, bool notMatch = false)
        {
            try
            {
                List<The_User> result;
                if (notMatch == false)
                {
                    result = await _skillRequiredRepository.GetMatchedUsersByJobAsync(jobId);
                }
                else
                {
                    result = await _skillRequiredRepository.GetMatchedUsersByJobAsync(jobId, notMatch);
                }

                if (result == null)
                {
                    return NotFoundResponse("SkillRequired" + Constants.DATA_NULL);
                }
                List<EmployeeDTO> response = new List<EmployeeDTO>();
                foreach (The_User user in result)
                {
                    var employeeDtoResult = MapToEmployeeDTO(user);
                    response.Add(employeeDtoResult);
                }
               
                return SuccessResponse(response);

            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public async Task<BaseResponse> GetByIdAsync(Guid id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdAsync(id);
                if (employee == null)
                {
                    return NotFoundResponse($"{id}{Constants.NOT_FOUND_DATA}");
                }
                return SuccessResponse(employee);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> CreateAsync(EmployeeDTO employeeDto)
        {
            try
            {
                if (employeeDto == null)
                {
                    return DataNullResponse();
                }

                var existingUser = await _employeeRepository.FindAsync(x => x.Email == employeeDto.Email);
                if (existingUser.Any())
                {
                    return BadRequestResponse($"{employeeDto.Email}{Constants.DUPLICATE_DATA}");
                }

                var user = new The_User
                {
                    UserName = employeeDto.UserName ?? employeeDto.Email,
                    Email = employeeDto.Email,
                    IsActive = true
                };

                await _employeeRepository.AddAsync(user);

                // Create UserProfile for the new user
                var userProfile = new UserProfile
                {
                    UserId = user.Id,
                    JobId = employeeDto.JobId,
                    DepartmentId = employeeDto.DepartmentId
                };

                // Get the ApplicationDbContext from the repository to add UserProfile
                var context = _employeeRepository.GetType().GetField("_dbContext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_employeeRepository) as ApplicationDbContext;
                if (context != null)
                {
                    await context.UserProfiles.AddAsync(userProfile);
                    await context.SaveChangesAsync();
                }

                // Get the user with profile to return complete data
                var userWithProfile = await _employeeRepository.GetByIdWithProfileAsync(user.Id);
                var employeeDtoResult = MapToEmployeeDTO(userWithProfile);
                
                return SuccessResponse(employeeDtoResult, Constants.SUCCESS_CREATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> UpdateAsync(EmployeeDTO employeeDto)
        {
            try
            {
                if (employeeDto == null)
                {
                    return DataNullResponse();
                }

                var existingUser = await _employeeRepository.GetByIdWithProfileAsync(employeeDto.Id);
                if (existingUser == null)
                {
                    return NotFoundResponse($"{employeeDto.Id}{Constants.NOT_FOUND_DATA}");
                }

                // Update or create UserProfile first
                var context = _employeeRepository.GetType().GetField("_dbContext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_employeeRepository) as ApplicationDbContext;
                if (context != null)
                {
                    var userProfile = existingUser.UserProfile;
                    if (userProfile == null)
                    {
                        // Create new profile if doesn't exist
                        userProfile = new UserProfile
                        {
                            UserId = existingUser.Id,
                            JobId = employeeDto.JobId,
                            DepartmentId = employeeDto.DepartmentId
                        };
                        await context.UserProfiles.AddAsync(userProfile);
                    }
                    else
                    {
                        // Update existing profile
                        userProfile.JobId = employeeDto.JobId;
                        userProfile.DepartmentId = employeeDto.DepartmentId;
                        context.UserProfiles.Update(userProfile);
                    }
                    await context.SaveChangesAsync();
                }

                // Update user basic info after UserProfile
                existingUser.UserName = employeeDto.UserName ?? existingUser.UserName;
                existingUser.Email = employeeDto.Email;

                await _employeeRepository.UpdateAsync(existingUser);

                // Reload the user with updated profile to get fresh navigation properties
                var updatedUser = await _employeeRepository.GetByIdWithProfileAsync(employeeDto.Id);

                // Use the updated user with fresh navigation properties
                var employeeDtoResult = MapToEmployeeDTO(updatedUser);
                
                return SuccessResponse(employeeDtoResult, Constants.SUCCESS_UPDATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _employeeRepository.DeleteAsync(id);
                if (result)
                {
                    // Set DeletedBy with current user ID
                    var user = await _employeeRepository.GetByIdAsync(id);
                    if (user != null)
                    {
                        var currentUserId = _currentUser.GetCurrentUserId();
                        if (Guid.TryParse(currentUserId, out Guid userId))
                        {
                            user.DeletedBy = userId;
                            await _employeeRepository.UpdateAsync(user);
                        }
                    }
                    return SuccessResponse(Constants.SUCCESS_DELETE);
                }
                return BadRequestResponse($"{id}{Constants.NOT_FOUND_DATA}");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters)
        {
            try
            {
                var result = await _employeeRepository.GetAllPagingAsync(pageParameters);
                return SuccessResponse(result);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetAllWithProfilesAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllWithProfilesAsync();
                var employeeDtos = employees.Select(MapToEmployeeDTO).ToList();
                return SuccessResponse(employeeDtos);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetWithProfileByIdAsync(Guid id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdWithProfileAsync(id);
                if (employee == null)
                {
                    return NotFoundResponse($"{id}{Constants.NOT_FOUND_DATA}");
                }
                var employeeDto = MapToEmployeeDTO(employee);
                return SuccessResponse(employeeDto);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetAllPagingWithProfilesAsync(PageParameters pageParameters, bool? isDeleted = null)
        {
            try
            {
                var result = await _employeeRepository.GetAllPagingWithProfilesAsync(pageParameters.PageNumber, pageParameters.PageSize, isDeleted);
                var employeeDtos = result.Items.Select(MapToEmployeeDTO).ToList();
                
                var pagedResult = new SkillMapping.Shared.DTOs.Paging.PagedResult<EmployeeDTO>
                {
                    Items = employeeDtos,
                    TotalItems = result.TotalItems,
                    CurrentPage = result.CurrentPage,
                    PageSize = result.PageSize
                };
                
                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }




        public async Task<BaseResponse> FilterEmployeesAsync(EmployeeFilterDTO filter)
        {
            try
            {
                var result = await _employeeRepository.FilterEmployeesAsync(
                    filter.Username,
                    filter.DepartmentId,
                    filter.SkillId,
                    filter.PageNumber,
                    filter.PageSize);

                var employeeDtos = result.Items.Select(MapToEmployeeDTO).ToList();
                
                var pagedResult = new SkillMapping.Shared.DTOs.Paging.PagedResult<EmployeeDTO>
                {
                    Items = employeeDtos,
                    TotalItems = result.TotalItems,
                    CurrentPage = result.CurrentPage,
                    PageSize = result.PageSize
                };

                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }



        public async Task<BaseResponse> GetAllExceptDeletedAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllExceptDeletedAsync();
                return SuccessResponse(employees);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id)
        {
            try
            {
                var employee = await _employeeRepository.GetByIdExceptDeletedAsync(id);
                if (employee == null)
                {
                    return NotFoundResponse($"{id}{Constants.NOT_FOUND_DATA}");
                }
                return SuccessResponse(employee);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id)
        {
            try
            {
                var result = await _employeeRepository.DeleteExceptDeletedAsync(id);
                if (result)
                {
                    // Set DeletedBy with current user ID
                    var user = await _employeeRepository.GetByIdAsync(id);
                    if (user != null)
                    {
                        var currentUserId = _currentUser.GetCurrentUserId();
                        if (Guid.TryParse(currentUserId, out Guid userId))
                        {
                            user.DeletedBy = userId;
                            await _employeeRepository.UpdateAsync(user);
                        }
                    }
                    return SuccessResponse(Constants.SUCCESS_DELETE);
                }
                return BadRequestResponse($"{id}{Constants.NOT_FOUND_DATA}");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetAllPagingExceptDeletedAsync(PageParameters pageParameters)
        {
            try
            {
                var result = await _employeeRepository.GetAllPagingExceptDeletedAsync(pageParameters.PageNumber, pageParameters.PageSize);
                var employeeDtos = result.Items.Select(MapToEmployeeDTO).ToList();
                
                var pagedResult = new SkillMapping.Shared.DTOs.Paging.PagedResult<EmployeeDTO>
                {
                    Items = employeeDtos,
                    TotalItems = result.TotalItems,
                    CurrentPage = result.CurrentPage,
                    PageSize = result.PageSize
                };
                
                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetAllIncludingDeletedAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllIncludingDeletedAsync();
                var employeeDtos = employees.Select(MapToEmployeeDTO).ToList();
                return SuccessResponse(employeeDtos);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> RestoreAsync(Guid id)
        {
            try
            {
                var result = await _employeeRepository.RestoreAsync(id);
                if (result)
                {
                    return SuccessResponse(Constants.SUCCESS_RESTORE);
                }
                return BadRequestResponse($"Failed to restore employee with ID {id}. User may not exist or is already active.");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        private EmployeeDTO MapToEmployeeDTO(The_User user)
        {
            // Sử dụng GenericDTOConverter cho basic mapping
            var dto = _dtoConverter.ToDTO(user);
            
            // Manually set navigation property values
            dto.JobId = user.UserProfile?.JobId;
            dto.JobTitle = user.UserProfile?.Job?.Name;
            dto.DepartmentId = user.UserProfile?.DepartmentId;
            dto.DepartmentName = user.UserProfile?.Department?.DisplayValue;
            dto.UserProfileId = user.UserProfile?.Id;
            // Get only approved UserSkills and get the latest one for each skill
            dto.Skills = user.UserProfile?.UserSkills?
                .Where(us => us.Status == RequestStatus.Approved)
                .GroupBy(us => us.SkillId)
                .Select(g => g.OrderByDescending(us => us.CreatedDate).First())
                .Select(us => new EmployeeSkillDTO
                {
                    Id = us.Id,
                    SkillId = us.SkillId,
                    SkillName = us.Skill?.SkillName ?? string.Empty,
                    SkillLevelId = us.SkillLevelId,
                    SkillLevelName = us.SkillLevel?.DisplayValue
                }).ToList() ?? new List<EmployeeSkillDTO>();
            
            return dto;
        }

    }
}
