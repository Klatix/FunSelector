namespace FunSelector.Services;

public class AppState
{
    public const string DefaultAppName = "FunSelector";

    private string _appName = DefaultAppName;

    public string AppName => _appName;

    public event Action? Changed;

    public void SetAppName(string name)
    {
        _appName = name;
        Changed?.Invoke();
    }

    public void NotifyWheelsChanged() => Changed?.Invoke();
}
