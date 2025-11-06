using SkillMapping.Shared.DTOs.FileManagers;

namespace SkillMapping.Client.SharedState
{
    public class UploadFileStateService
    {
        private FileDTO? _file;
        public event Action? OnStateChanged;

        public FileDTO? File
        {
            get => _file;
            set
            {
                _file = value;
                NotifyStateChanged();
            }
        }

        public void Clear()
        {
            _file = null;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
