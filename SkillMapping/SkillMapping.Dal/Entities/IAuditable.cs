namespace SkillMapping.Dal.Entities
{
    public interface IAuditable
    {
        /// <summary>
        /// Username of the creator of this Object.
        /// </summary>
        Guid CreatedBy { get; set; }

        /// <summary>
        /// Created Timestamp for this Object.
        /// </summary>
        DateTime CreatedDate { get; set; }

        /// <summary>
        /// Username of the last user who modified this Object.
        /// </summary>
        Guid ModifiedBy { get; set; }

        /// <summary>
        /// Modified Timestamp for this Object.
        /// </summary>
        DateTime ModifiedDate { get; set; }
    }
}
