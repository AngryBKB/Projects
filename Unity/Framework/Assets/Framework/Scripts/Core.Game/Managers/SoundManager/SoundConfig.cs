namespace Framework.Core.Game
{
    public class SoundConfig : Config
    {
        public readonly int GroupId;
        public readonly string Asset;
        public readonly float Volume;
        public readonly int Priority;
        public readonly float SpatialBlend;
        public readonly bool replay;

        public SoundConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out GroupId);
            buffer.Read(out Asset);
            buffer.Read(out Volume);
            buffer.Read(out Priority);
            buffer.Read(out SpatialBlend);
            buffer.Read(out replay);
        }
    }
}