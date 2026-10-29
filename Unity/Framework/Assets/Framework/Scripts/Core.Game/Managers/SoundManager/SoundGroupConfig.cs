#pragma warning disable CS0649
namespace Framework.Core.Game
{
    public class SoundGroupConfig : Config
    {
        public readonly string Name;
        public readonly float Volume;
        public readonly bool Loop;
        public readonly int MaxAgentCount;
    }
}