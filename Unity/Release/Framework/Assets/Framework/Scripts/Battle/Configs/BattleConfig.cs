using Framework.Core;

namespace Framework.Battle
{
    public class BattleConfig : Config
    {
        public readonly int[] units;
        
        public BattleConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out units);
        }
    }
}