namespace SkillMapping.Shared.DTOs
{
    public class BaseResponse
    {
        public int StatusCode { get; set; } = 200;
        public object Message { get; set; } = "";
        public object? Data { get; set; }
    }
}
