namespace SkillMapping.Shared.DTOs.Users
{
    public class CurrentUserDTO
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }

        public List<string> Roles { get; set; }

    }
}
