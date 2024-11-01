namespace Framework.Core
{
    public enum EventType
    {
        OnUIOpened = 10,
        OnUIClosed = 11,
        OnUIHid = 12,
        OnUIShowed = 13,
        OnEscape = 14,
        ScreenResolutionChanged = 15,
        ProcedureChange = 16,
        
        OnNetConnect = 20,
        OnNetDisconnect = 21,
        OnNetCall = 22,
        OnNetResponse = 23,
        
        OnRoomPlayerEnter = 31,
        OnRoomPlayerLeave = 32,
    }
}