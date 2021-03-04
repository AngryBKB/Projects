namespace Framework.Core
{
    public enum WindowType
    {
        Full = 0,
        Popup = 1,
    }

    public enum EventType
    {
        OnPanelOpened = 0,
        OnPanelClosed = 1,
        OnPanelHided = 2,
        OnPanelShowed = 3,
        OnEscape = 4,
    }

    public enum Platform
    {
        None = 0,
        iOS = 1,
        Android = 2
    }
}