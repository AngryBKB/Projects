namespace Framework.Core
{
    public class SoundGroupConfig : Config
    {
        public readonly string Name;
        public readonly float Volume;
        public readonly bool Loop;
        public readonly int MaxAgentCount;


        public SoundGroupConfig(int id, BinaryBuffer buffer) : base(id)
        {
            Name = buffer.ReadString();
            Volume = buffer.ReadFloat();
            Loop = buffer.ReadBool();
            MaxAgentCount = buffer.ReadInt();
        }
    }
}