using Framework.Core;

namespace Framework.Battle
{
    public class AbilityConfig : Config
    {
        public readonly string name;
        public readonly float castPoint;
        public readonly float cooldown;
        public readonly float[][] values;

        public AbilityConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out name);
            buffer.Read(out castPoint);
            buffer.Read(out cooldown);
            buffer.Read(out values);
        }
    }
}