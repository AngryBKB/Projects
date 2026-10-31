#pragma warning disable CS0649
namespace Framework.Core.Game
{
    public class SoundConfig : Config
    {
        public readonly int GroupId;
        public readonly string Asset;
        public readonly float Volume;
        public readonly bool Loop;
        public readonly int Priority;
        public readonly float SpatialBlend;
        public readonly bool Replay;

        public static SoundParams CreateSoundParams(SoundConfig config)
        {
            return new SoundParams(config.GroupId, config.Asset, config.Volume, config.Loop, config.Priority, config.SpatialBlend, config.Replay);
        }
        
        public SoundParams CreateSoundParams()
        {
            return CreateSoundParams(this);
        }
    }
}