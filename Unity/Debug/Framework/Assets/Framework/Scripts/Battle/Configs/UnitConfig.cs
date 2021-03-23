using Framework.Core;

namespace Framework.Battle
{
    public class UnitConfig : Config
    {
        public readonly string type;
        public readonly string model;
        public readonly string name;
        public readonly int[] abilities;

        public UnitConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out type);
            buffer.Read(out model);
            buffer.Read(out name);
            buffer.Read(out abilities);
        }
    }
}