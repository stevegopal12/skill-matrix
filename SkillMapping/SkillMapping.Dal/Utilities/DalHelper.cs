using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace SkillMapping.Dal.Utilities
{
    public class DalHelper
    {
        public static void DetachAllEntities(ApplicationDbContext context, ILogger logger)
        {
            if (context is null || context.ChangeTracker is null) return;

            try
            {
                var changedEntities = context.ChangeTracker.Entries().ToList();
                foreach (var entry in changedEntities)
                {
                    if (entry.State != EntityState.Detached)
                        entry.State = EntityState.Detached;
                }
            }
            catch (ObjectDisposedException ex)
            {
                logger.LogError($"Error DetachAllEntities: {ex.Message}");
                throw;
            }
        }

    }
}
