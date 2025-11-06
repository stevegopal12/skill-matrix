namespace SkillMapping.Services
{
    public class MessageService
    {
        public event Action<string> MessageReceived;
        public void SendMessage(string message) => MessageReceived?.Invoke(message);
    }
}
