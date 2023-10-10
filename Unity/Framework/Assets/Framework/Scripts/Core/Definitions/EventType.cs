namespace Framework.Core
{
    public enum EventType
    {
        OnPanelOpened = 0,
        OnPanelClosed = 1,
        OnPanelHided = 2,
        OnPanelShowed = 3,
        OnEscape = 4,
        ScreenResolutionChanged = 5,
        
        OnNetConnect = 10,
        OnNetDisconnect = 11,
        OnNetCall = 12,
        OnNetResponse = 13,
    }
}