namespace Framework.Core.Game
{
    public class SoundGroupConfig : Config
    {
        public readonly string Name;
        public readonly float Volume;
        public readonly bool Loop;
        public readonly bool PlayOnAwake;
        public readonly int MaxAgentCount;
        
        public SoundGroupConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out Name);
            buffer.Read(out Volume);
            buffer.Read(out Loop);
            buffer.Read(out PlayOnAwake);
            buffer.Read(out MaxAgentCount);
        }
    }
}