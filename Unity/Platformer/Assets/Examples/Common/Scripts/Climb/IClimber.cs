namespace Platformer.Example
{
    public interface IClimber
    {
        bool IsClimbing();
        void StartClimb(Climbable climbable);
        void EndClimb();
    }
}