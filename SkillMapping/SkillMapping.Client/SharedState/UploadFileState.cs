namespace SkillMapping.Client.SharedState
{
    public class UploadFileState
    {
        private int _currentValue;

        // StateChanged is an event handler other pages
        // can subscribe to 
        public event Action OnStateChanged;

        public int CurrentValue
        {
            get { return _currentValue; }
            set
            {
                _currentValue = value;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();

    }
}
