namespace Framework.Core {
    public enum WindowType {
        Full,
        Popup
    }

    public enum EventType {
        OnPanelOpened,
        OnPanelClosed,
        OnPanelHided,
        OnPanelShowed,
        OnEscape,
    }

    public enum Platform
    {
        None = 0,
        iOS = 1,
        Android = 2
    }
}