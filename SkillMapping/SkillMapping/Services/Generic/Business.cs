using SkillMapping.Dal.Entities;
using SkillMapping.Helpers;
using SkillMapping.Repository.Generic;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Graph.Models;
using System.Linq.Expressions;

namespace SkillMapping.Services.Generic
{
    public abstract class Business<TEntity, TDTO> : BaseBusiness, IBusiness<TEntity, TDTO> 
        where TEntity : ModelBase, IDeletable, new() 
        where TDTO : class, new()
    {
        protected readonly IRepository<TEntity> _repository;
        protected readonly IEntityConverter<TDTO, TEntity> _entityConverter;
        protected readonly ISoftDeleteHelper<TEntity> _softDeleteHelper;
        public Business(
            IRepository<TEntity> repository,
            ICurrentUserBusiness currentUserBusiness,
            ILogger logger) : base(currentUserBusiness, logger)
        {
            _repository = repository;
            _softDeleteHelper = new SoftDeleteHelper<TEntity>(_currentUser);
            _entityConverter = new GenericEntityConverter<TDTO, TEntity>(_currentUser);
        }

        public virtual async Task<BaseResponse> GetAllAsync()
        {
            try
            {
                var entities = await _repository.GetAllAsync();
                return SuccessResponse(entities);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public virtual async Task<BaseResponse> GetByIdAsync(Guid id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null)
                {
                    return NotFoundResponse($"{id}{Constants.NOT_FOUND_DATA}");
                }
                return SuccessResponse(entity);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public virtual async Task<BaseResponse> CreateAsync(TDTO dto)
        {
            try
            {
                // Validation logic can be overridden in derived classes
                var validationResult = await ValidateForCreateAsync(dto);
                if (validationResult != null)
                    return validationResult;

                var entity = _entityConverter.ToEntity(dto);
                await _repository.AddAsync(entity);

                return SuccessResponse(Constants.SUCCESS_CREATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public virtual async Task<BaseResponse> UpdateAsync(TDTO dto)
        {
            try
            {
                // Get ID from DTO using reflection
                var idProperty = typeof(TDTO).GetProperty("Id");
                if (idProperty == null)
                    return BadRequestResponse("DTO must have an Id property");

                var id = (Guid)idProperty.GetValue(dto);
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                    return NotFoundResponse($"{typeof(TEntity).Name} with ID {id} not found.");

                // Validation logic can be overridden in derived classes
                var validationResult = await ValidateForUpdateAsync(dto, existing);
                if (validationResult != null)
                    return validationResult;

                existing = _entityConverter.ToEntity(dto, existing);
                await _repository.UpdateAsync(existing);

                return SuccessResponse(Constants.SUCCESS_UPDATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public virtual async Task<BaseResponse> DeleteAsync(Guid id)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                {
                    return NotFoundResponse(id.ToString()+ Constants.NOT_FOUND_DATA);
                }

                await _repository.DeleteAsync(existing);
                return SuccessResponse(Constants.SUCCESS_DELETE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }


        public virtual async Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters)
        {
            try
            {
                var result = await _repository.GetPagedAsync(
                    GetFilterExpression(pageParameters),
                    GetOrderByExpression(),
                    pageParameters.PageNumber,
                    pageParameters.PageSize
                );

                // Convert entities to DTOs using Helper.CopyProperties (now handles navigation properties)
                var dtos = result.Items.Select(entity => Helper.CopyProperties(entity, Activator.CreateInstance<TDTO>())).ToList();

                var pagedResult = new PagedResult<TDTO>
                {
                    Items = dtos,
                    TotalItems = result.TotalItems,
                    CurrentPage = result.CurrentPage,
                    PageSize = result.PageSize
                };

                return SuccessResponse(pagedResult);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        // Virtual methods that can be overridden in derived classes for custom logic
        protected virtual async Task<BaseResponse?> ValidateForCreateAsync(TDTO dto)
        {
            // Default implementation - no validation
            // Override in derived classes for specific validation logic
            await Task.CompletedTask;
            return null;
        }

        protected virtual async Task<BaseResponse?> ValidateForUpdateAsync(TDTO dto, TEntity existing)
        {
            // Default implementation - no validation
            // Override in derived classes for specific validation logic
            await Task.CompletedTask;
            return null;
        }

        protected virtual Expression<Func<TEntity, bool>>? GetFilterExpression(PageParameters pageParameters)
        {
            // Get base filter from derived classes
            var baseFilter = GetBaseFilterExpression(pageParameters);
            
            // Apply isDeleted filter
            if (pageParameters.IsDeleted.HasValue)
            {
                Expression<Func<TEntity, bool>> deletedFilter;
                
                if (pageParameters.IsDeleted.Value)
                {
                    // Show deleted items
                    deletedFilter = x => x.IsDeleted == true;
                }
                else
                {
                    // Show non-deleted items
                    deletedFilter = x => x.IsDeleted != true;
                }
                
                // Combine with base filter if exists
                if (baseFilter != null)
                {
                    var parameter = Expression.Parameter(typeof(TEntity), "x");
                    var baseBody = Expression.Invoke(baseFilter, parameter);
                    var deletedBody = Expression.Invoke(deletedFilter, parameter);
                    var combinedBody = Expression.AndAlso(baseBody, deletedBody);
                    return Expression.Lambda<Func<TEntity, bool>>(combinedBody, parameter);
                }
                else
                {
                    return deletedFilter;
                }
            }
            
            return baseFilter;
        }

        protected virtual Expression<Func<TEntity, bool>>? GetBaseFilterExpression(PageParameters pageParameters)
        {
            // Default implementation - no filtering
            // Override in derived classes for specific filtering logic
            return null;
        }

        protected virtual Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> GetOrderByExpression()
        {
            // Default implementation - order by CreatedDate descending
            return q => q.OrderByDescending(e => e.CreatedDate);
        }

        public async Task<BaseResponse> GetAllExceptIsDeletedAsync()
        {
            try
            {
                var entities = await _repository.GetAllAsync();   
                return SuccessResponse(entities.Where(e => e.IsDeleted != true));
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public virtual async Task<BaseResponse> RestoreAsync(Guid id)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null)
                    return NotFoundResponse($"{typeof(TEntity).Name} with ID {id} not found.");

                if (existing.IsDeleted == false)
                    return BadRequestResponse($"{typeof(TEntity).Name} with ID {id} is not deleted.");

                existing = _softDeleteHelper.Restore(existing);

                await _repository.UpdateAsync(existing);

                return SuccessResponse(Constants.SUCCESS_RESTORE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetByIdExceptIsDeletedAsync(Guid id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null || entity.IsDeleted == true)
                {
                    return NotFoundResponse($"{id}{Constants.NOT_FOUND_DATA}");
                }
                return SuccessResponse(entity);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> DeleteExceptIsDeletedAsync(Guid id)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(id);
                if (existing == null || existing.IsDeleted == true)
                {
                    return NotFoundResponse(id.ToString() + Constants.NOT_FOUND_DATA);
                }
                existing = _softDeleteHelper.SoftDelete(existing);

                await _repository.UpdateAsync(existing);
                //await _repository.DeleteAsync(existing);
                return SuccessResponse(Constants.SUCCESS_DELETE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetAllPagingExceptIsDeletedAsync(PageParameters pageParameters)
        {
            try
            {
                var originalFilter = GetFilterExpression(pageParameters);

                Expression<Func<TEntity, bool>> softDeleteFilter = x => x.IsDeleted != true;

                Expression<Func<TEntity, bool>> finalFilter;
                if (originalFilter != null)
                {
                    finalFilter = softDeleteFilter.And(originalFilter);
                }
                else
                {
                    finalFilter = softDeleteFilter;
                }

                var result = await _repository.GetPagedAsync(
                    finalFilter,
                    GetOrderByExpression(),
                    pageParameters.PageNumber,
                    pageParameters.PageSize
                );

                return SuccessResponse(result);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
    }
}
