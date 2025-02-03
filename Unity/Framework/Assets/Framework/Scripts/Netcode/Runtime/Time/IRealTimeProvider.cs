namespace Framework.Netcode
{
    public interface IRealTimeProvider
    {
        float realTimeSinceStartup { get; }
        float unscaledTime { get; }
        float unscaledDeltaTime { get; }
        float deltaTime { get; }
    }
}