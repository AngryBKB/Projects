namespace Framework.Core.Game
{
    public interface ITimeProvider
    {
        double time { get; }
        float deltaTime { get; }
    }
}