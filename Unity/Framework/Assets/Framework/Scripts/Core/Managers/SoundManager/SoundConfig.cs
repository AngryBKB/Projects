namespace Framework.Core
{
    public class SoundConfig : Config
    {
        public readonly int GroupId;
        public readonly string Asset;
        public readonly float Volume;
        public readonly int Priority;
        public readonly float SpatialBlend;

        public SoundConfig(int id, BinaryBuffer buffer) : base(id)
        {
            GroupId = buffer.ReadInt();
            Asset = buffer.ReadString();
            Volume = buffer.ReadFloat();
            Priority = buffer.ReadInt();
            SpatialBlend = buffer.ReadFloat();
        }
    }
}