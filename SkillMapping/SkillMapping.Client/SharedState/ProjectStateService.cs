
namespace SkillMapping.Client.SharedState
{
    public class ProjectStateService
    {
        private Guid _id;
        public event Action OnStateChanged;

        public Guid Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
