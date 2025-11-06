public class AppState
{
    private object _currentValue;

    // StateChanged is an event handler other pages
    // can subscribe to 
    public event Action OnStateChanged;

    public object CurrentValue
    {
        get { return _currentValue; }
        set {
            _currentValue = value;
            NotifyStateChanged();
        }
    }

    private void NotifyStateChanged() => OnStateChanged?.Invoke();

}
