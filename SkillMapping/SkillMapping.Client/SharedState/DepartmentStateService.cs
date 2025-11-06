namespace SkillMapping.Client.SharedState
{
    public class DepartmentStateService
    {
        private Guid _id;
        public event Action OnStateChanged;

        public Guid Id
        {
            get => _id;
            set
            {
                if (value != _id)
                {
                    _id = value;
                    NotifyStateChanged();

                }

            }
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
