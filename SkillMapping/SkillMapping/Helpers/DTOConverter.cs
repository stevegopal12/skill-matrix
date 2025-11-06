namespace SkillMapping.Helpers
{
    public interface IDTOConverter<TEntity, TDTO> where TDTO : class
    {
        TDTO ToDTO(TEntity entity, TDTO? dto = null);
    }

    public class GenericDTOConverter<TEntity, TDTO> : IDTOConverter<TEntity, TDTO> where TDTO : class, new()
    {
        public TDTO ToDTO(TEntity entity, TDTO? dto = null)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            dto ??= new TDTO();

            // Copy DTO properties to entity
            var entityProperties = entity.GetType().GetProperties();

            foreach (var property in entityProperties)
            {
                var dtoProperty = dto.GetType().GetProperty(property.Name);
                if (dtoProperty != null && dtoProperty.CanWrite)
                {
                    dtoProperty.SetValue(dto, property.GetValue(entity));
                }
            }

            return dto;
        }
    }
}
