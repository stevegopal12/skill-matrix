namespace SkillMapping.Dal.Entities
{
    public class ModelBase : IAuditable, IDeletable
    {
        // Implement Interface IAuditable
        public Guid CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public Guid ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; }
        // Implement Interface IDeletable
        public string? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
