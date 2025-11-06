using System;
using System.Collections.Generic;

namespace SkillMapping.Shared.DTOs.MasterData
{
    public class UserBadgeDTO
    {
        public Guid BadgeId { get; set; }
        public string BadgeName { get; set; }
        public string BadgeDescription { get; set; }
        public string? BadgeSubDescription { get; set; }
        public string BadgeImgPath { get; set; }
        public int BadgePoint { get; set; }
        public Guid UserProfileId { get; set; }
        public int TotalQuests { get; set; }
        public int PassedQuests { get; set; }
        public int CompletionPercentage { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? EnrolledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public List<UserQuestDTO> Quests { get; set; } = new List<UserQuestDTO>();
    }
}
