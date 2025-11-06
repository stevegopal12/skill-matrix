using SkillMapping.Services.CurrentUsers;
using Microsoft.Graph.Models;

namespace SkillMapping.Helpers
{
    public interface IEntityConverter<TDTO, TEntity> where TEntity : class
    {
        TEntity ToEntity(TDTO dto, TEntity entity = null);
    }

    public class GenericEntityConverter<TDTO, TEntity> : IEntityConverter<TDTO, TEntity>
        where TEntity : class, new()
    {
        private readonly ICurrentUserBusiness _currentUserBusiness;

        public GenericEntityConverter(ICurrentUserBusiness currentUserBusiness)
        {
            _currentUserBusiness = currentUserBusiness;
        }

        /// <summary>
        /// Creates a new Entity from a DTO => Put only (TDTO dto).
        /// - If the entity is null, a new instance is created and the CreatedBy / CreatedDate fields are set.
        /// - Copies matching property values from the DTO to the Entity.
        /// - Sets ModifiedBy and ModifiedDate fields.
        /// Update a new Entity from a DTO => Put Dto and entity (TDTO dto, TEntity entity),
        /// - Put Entity find by Id into this function
        /// - Set all Feild changes and Sets ModifiedBy and ModifiedDate fields.
        /// </summary>
        public TEntity ToEntity(TDTO dto, TEntity entity = null)
        {
            if (entity == null)
            {
                entity = new TEntity();

                // Set CreatedBy and CreatedDate when the entity is new
                var createdByProperty = entity.GetType().GetProperty("CreatedBy");
                if (createdByProperty != null && createdByProperty.CanWrite)
                {
                    var userId =  _currentUserBusiness.GetCurrentUserId();
                    if (userId != null)
                    {
                        createdByProperty.SetValue(entity, Guid.Parse(userId));
                    }
                    else
                    {
                        createdByProperty.SetValue(entity, Guid.Empty);
                    }
                }

                var createdDateProperty = entity.GetType().GetProperty("CreatedDate");
                if (createdDateProperty != null && createdDateProperty.CanWrite)
                {
                    createdDateProperty.SetValue(entity, DateTimeOffset.Now.UtcDateTime);
                }
            }

            // Copy DTO properties to entity
            var dtoProperties = dto.GetType().GetProperties();

            foreach (var property in dtoProperties)
            {
                if (property.PropertyType.IsClass && property.PropertyType != typeof(string))
                    continue;
                var entityProperty = entity.GetType().GetProperty(property.Name);
                if (entityProperty != null && entityProperty.CanWrite)
                {
                    entityProperty.SetValue(entity, property.GetValue(dto));
                }
            }

            // Set ModifiedBy and ModifiedDate
            var currentUserId = _currentUserBusiness.GetCurrentUserId();

            var modifiedByProperty = entity.GetType().GetProperty("ModifiedBy");
            if (modifiedByProperty != null && modifiedByProperty.CanWrite)
            {
                if (currentUserId != null)
                {
                    modifiedByProperty.SetValue(entity, Guid.Parse(currentUserId));
                }
                else
                {
                    modifiedByProperty.SetValue(entity, Guid.Empty);
                }
            }

            var modifiedDateProperty = entity.GetType().GetProperty("ModifiedDate");
            if (modifiedDateProperty != null && modifiedDateProperty.CanWrite)
            {
                modifiedDateProperty.SetValue(entity, DateTimeOffset.Now.UtcDateTime);
            }

            return entity;
        }
    }
}
