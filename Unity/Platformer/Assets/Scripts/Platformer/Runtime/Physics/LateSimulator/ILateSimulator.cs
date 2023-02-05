namespace Platformer
{
    public interface ILateSimulator : IPriority
    {
        public bool enabled { get; }
        void LateSimulate(float deltaTime);
    }
}
