#pragma warning disable CS0649
namespace Framework.Core.Game
{
    public class SoundConfig : Config
    {
        public readonly int GroupId;
        public readonly string Asset;
        public readonly float Volume;
        public readonly int Priority;
        public readonly float SpatialBlend;
        public readonly bool Replay;
    }
}