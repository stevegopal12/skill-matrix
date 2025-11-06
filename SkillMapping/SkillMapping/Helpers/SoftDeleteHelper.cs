using SkillMapping.Services.CurrentUsers;

namespace SkillMapping.Helpers
{
    public interface ISoftDeleteHelper<TEntity> where TEntity : class
    {
        TEntity SoftDelete(TEntity entity);
        TEntity Restore(TEntity entity);
    }

    public class SoftDeleteHelper<TEntity> : ISoftDeleteHelper<TEntity>
        where TEntity : class
    {
        private readonly ICurrentUserBusiness _currentUserBusiness;

        public SoftDeleteHelper(ICurrentUserBusiness currentUserBusiness)
        {
            _currentUserBusiness = currentUserBusiness;
        }

        /// <summary>
        /// Set IsDeleted = true, DeletedBy = current user, DeletedDate = now
        /// Only updates soft delete fields, does not touch audit fields like Created/Modified.
        /// </summary>
        public TEntity SoftDelete(TEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            // Set DeletedBy
            var deletedByProperty = entity.GetType().GetProperty("DeletedBy");
            if (deletedByProperty != null && deletedByProperty.CanWrite)
            {
                var userId = _currentUserBusiness.GetCurrentUserId();
                deletedByProperty.SetValue(entity, userId ?? Guid.Empty.ToString());
            }

            // Set DeletedDate
            var deletedDateProperty = entity.GetType().GetProperty("DeletedDate");
            if (deletedDateProperty != null && deletedDateProperty.CanWrite)
            {
                deletedDateProperty.SetValue(entity, DateTimeOffset.UtcNow.UtcDateTime);
            }

            // Set IsDeleted
            var isDeletedProperty = entity.GetType().GetProperty("IsDeleted");
            if (isDeletedProperty != null && isDeletedProperty.CanWrite)
            {
                isDeletedProperty.SetValue(entity, true);
            }

            return entity;
        }
        /// <summary>
        /// Restore entity: set IsDeleted = false, clear DeletedBy/DeletedDate, update audit fields.
        /// </summary>
        public TEntity Restore(TEntity entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            // Reset IsDeleted
            var isDeletedProperty = entity.GetType().GetProperty("IsDeleted");
            if (isDeletedProperty != null && isDeletedProperty.CanWrite)
            {
                isDeletedProperty.SetValue(entity, false);
            }

            // Clear DeletedBy
            var deletedByProperty = entity.GetType().GetProperty("DeletedBy");
            if (deletedByProperty != null && deletedByProperty.CanWrite)
            {
                deletedByProperty.SetValue(entity, null);
            }

            // Clear DeletedDate
            var deletedDateProperty = entity.GetType().GetProperty("DeletedDate");
            if (deletedDateProperty != null && deletedDateProperty.CanWrite)
            {
                deletedDateProperty.SetValue(entity, null);
            }

            // Optionally update UpdatedBy, UpdatedDate
            var updatedByProperty = entity.GetType().GetProperty("UpdatedBy");
            if (updatedByProperty != null && updatedByProperty.CanWrite)
            {
                var userId = _currentUserBusiness.GetCurrentUserId();
                updatedByProperty.SetValue(entity, userId ?? Guid.Empty.ToString());
            }

            var updatedDateProperty = entity.GetType().GetProperty("UpdatedDate");
            if (updatedDateProperty != null && updatedDateProperty.CanWrite)
            {
                updatedDateProperty.SetValue(entity, DateTime.UtcNow);
            }

            return entity;
        }
    }
}
