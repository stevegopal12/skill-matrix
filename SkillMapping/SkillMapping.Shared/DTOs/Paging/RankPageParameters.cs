using System;

namespace SkillMapping.Shared.DTOs.Paging
{
    public class RankPageParameters : PageParameters
    {
        public Guid? DepartmentId { get; set; }
        public Guid? JobId { get; set; }
        public string? SortBy { get; set; } // "points", "badges", "rank"
        public string? SortDirection { get; set; } // "asc", "desc"
    }
}
