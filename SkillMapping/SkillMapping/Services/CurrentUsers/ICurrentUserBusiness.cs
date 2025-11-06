namespace SkillMapping.Services.CurrentUsers
{
    public interface ICurrentUserBusiness
    {
        string GetCurrentUserId();
        string GetCurrentUserRole();
    }
}
