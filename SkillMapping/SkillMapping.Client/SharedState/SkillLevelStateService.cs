namespace SkillMapping.Client.SharedState
{
    public class SkillLevelStateService
    {
        private Guid _id;
        public event Action OnStateChanged;

        public Guid Id
        {
            get => _id;
            set
            {
                _id = value;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
