namespace Framework.Core
{
    public enum EventType
    {
        OnPanelOpened = 10,
        OnPanelClosed = 11,
        OnPanelHided = 12,
        OnPanelShowed = 13,
        OnEscape = 14,
        ScreenResolutionChanged = 15,
        ProcedureChange = 16,
        
        OnNetConnect = 20,
        OnNetDisconnect = 21,
        OnNetCall = 22,
        OnNetResponse = 23,
    }
}